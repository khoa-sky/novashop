using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Caching;
using System.Web.Script.Serialization;

namespace NovaShop.Services
{
    /// <summary>
    /// Tầng kết nối AI đa nguồn (Pluggable Provider) cho NOVA.VN AI Stylist:
    /// - ollama : Ollama local (https://github.com/ollama/ollama) qua chuẩn OpenAI Chat Completions (/v1/chat/completions), miễn phí 100%.
    /// - custom : Mọi dịch vụ AI từ repo GitHub tương thích OpenAI API (LM Studio, vLLM, llama.cpp, LocalAI, Dify, GitHub Models...).
    /// - openai : OpenAI Responses API chính thức (https://api.openai.com/v1/responses).
    /// Tự động chống SSRF, hỗ trợ SSE streaming thời gian thực và tự fallback mượt về StylistAdvisor cục bộ khi dịch vụ tắt/lỗi.
    /// </summary>
    internal static class AIChatService
    {
        internal const string ConversationKey = "NOVA.Chat";
        private const string DefaultOllamaUrl = "http://localhost:11434/v1/chat/completions";
        private const string DefaultOpenAiResponsesUrl = "https://api.openai.com/v1/responses";
        private const string DefaultLocalModel = "qwen2.5:7b";
        private const string DefaultCloudModel = "gpt-4.1-mini";
        private const int MaxStreamReadBytes = 256 * 1024;

        private static readonly HttpClient Client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        {
            Timeout = TimeSpan.FromSeconds(18),
            MaxResponseContentBufferSize = MaxStreamReadBytes
        };

        private static long _retryAfterTicks;
        private static long _unreachableUntilTicks;

        internal enum WireProtocol
        {
            None,
            OpenAiResponses,
            ChatCompletions
        }

        internal sealed class ProviderSettings
        {
            public string ProviderName;
            public WireProtocol Protocol;
            public Uri Endpoint;
            public string Model;
            public string ApiKey;
            public bool IsValid;
        }

        internal static ProviderSettings GetCurrentSettings()
        {
            return ResolveSettings();
        }

        internal static void ResetTransientState()
        {
            Interlocked.Exchange(ref _retryAfterTicks, 0);
            Interlocked.Exchange(ref _unreachableUntilTicks, 0);
        }

        internal static bool HasProviderConfig => ResolveSettings().IsValid;

        internal static bool IsQuotaLimited => HasProviderConfig
            && DateTime.UtcNow.Ticks < Interlocked.Read(ref _retryAfterTicks);

        internal static bool IsServiceUnreachable => HasProviderConfig
            && DateTime.UtcNow.Ticks < Interlocked.Read(ref _unreachableUntilTicks);

        internal static bool IsConfigured => HasProviderConfig && !IsQuotaLimited && !IsServiceUnreachable;

        private static string GetEnv(string name)
        {
            string val = Environment.GetEnvironmentVariable(name);
            if (!string.IsNullOrWhiteSpace(val)) return val.Trim();
            val = Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.User);
            if (!string.IsNullOrWhiteSpace(val)) return val.Trim();
            val = Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.Machine);
            return string.IsNullOrWhiteSpace(val) ? null : val.Trim();
        }

        private static ProviderSettings ResolveSettings()
        {
            string rawProvider = (GetEnv("NOVA_AI_PROVIDER") ?? string.Empty).Trim().ToLowerInvariant();
            string rawBaseUrl = GetEnv("NOVA_AI_BASE_URL");
            string rawModel = GetEnv("NOVA_CHAT_MODEL");
            string apiKey = GetEnv("NOVA_AI_API_KEY") ?? GetEnv("OPENAI_API_KEY");

            if (rawProvider == "none" || rawProvider == "off" || rawProvider == "disabled" || rawProvider == "local")
            {
                return new ProviderSettings { ProviderName = "local", Protocol = WireProtocol.None, IsValid = false };
            }

            // Tự động nhận diện nguồn AI khi NOVA_AI_PROVIDER để trống
            if (string.IsNullOrEmpty(rawProvider))
            {
                if (!string.IsNullOrWhiteSpace(rawBaseUrl))
                {
                    rawProvider = rawBaseUrl.IndexOf(":11434", StringComparison.OrdinalIgnoreCase) >= 0 ? "ollama" : "custom";
                }
                else if (!string.IsNullOrWhiteSpace(apiKey))
                {
                    rawProvider = "openai";
                }
                else
                {
                    return new ProviderSettings { ProviderName = "local", Protocol = WireProtocol.None, IsValid = false };
                }
            }

            if (rawProvider == "ollama")
            {
                string targetUrl = NormalizeChatCompletionsUrl(string.IsNullOrWhiteSpace(rawBaseUrl) ? DefaultOllamaUrl : rawBaseUrl);
                Uri safeUri;
                if (!TryValidateEndpointUri(targetUrl, out safeUri))
                {
                    return new ProviderSettings { ProviderName = "ollama", Protocol = WireProtocol.None, IsValid = false };
                }

                return new ProviderSettings
                {
                    ProviderName = "ollama",
                    Protocol = WireProtocol.ChatCompletions,
                    Endpoint = safeUri,
                    Model = string.IsNullOrWhiteSpace(rawModel) ? DefaultLocalModel : rawModel,
                    ApiKey = apiKey,
                    IsValid = true
                };
            }

            if (rawProvider == "custom")
            {
                if (string.IsNullOrWhiteSpace(rawBaseUrl))
                {
                    return new ProviderSettings { ProviderName = "custom", Protocol = WireProtocol.None, IsValid = false };
                }

                bool usesResponsesApi = rawBaseUrl.TrimEnd('/').EndsWith("/responses", StringComparison.OrdinalIgnoreCase);
                string targetUrl = usesResponsesApi ? rawBaseUrl.Trim() : NormalizeChatCompletionsUrl(rawBaseUrl);
                Uri safeUri;
                if (!TryValidateEndpointUri(targetUrl, out safeUri))
                {
                    return new ProviderSettings { ProviderName = "custom", Protocol = WireProtocol.None, IsValid = false };
                }

                bool isLocalHost = IsLoopbackHost(safeUri.Host);
                if (!isLocalHost && string.IsNullOrWhiteSpace(apiKey))
                {
                    return new ProviderSettings { ProviderName = "custom", Protocol = WireProtocol.None, IsValid = false };
                }

                return new ProviderSettings
                {
                    ProviderName = "custom",
                    Protocol = usesResponsesApi ? WireProtocol.OpenAiResponses : WireProtocol.ChatCompletions,
                    Endpoint = safeUri,
                    Model = string.IsNullOrWhiteSpace(rawModel)
                        ? (isLocalHost ? DefaultLocalModel : DefaultCloudModel)
                        : rawModel,
                    ApiKey = apiKey,
                    IsValid = true
                };
            }

            if (rawProvider == "openai")
            {
                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    return new ProviderSettings { ProviderName = "openai", Protocol = WireProtocol.None, IsValid = false };
                }

                string targetUrl = string.IsNullOrWhiteSpace(rawBaseUrl) ? DefaultOpenAiResponsesUrl : rawBaseUrl.Trim();
                bool usesChatCompletions = targetUrl.TrimEnd('/').EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase);
                Uri safeUri;
                if (!TryValidateEndpointUri(targetUrl, out safeUri))
                {
                    return new ProviderSettings { ProviderName = "openai", Protocol = WireProtocol.None, IsValid = false };
                }

                return new ProviderSettings
                {
                    ProviderName = "openai",
                    Protocol = usesChatCompletions ? WireProtocol.ChatCompletions : WireProtocol.OpenAiResponses,
                    Endpoint = safeUri,
                    Model = string.IsNullOrWhiteSpace(rawModel) ? DefaultCloudModel : rawModel,
                    ApiKey = apiKey,
                    IsValid = true
                };
            }

            return new ProviderSettings { ProviderName = rawProvider, Protocol = WireProtocol.None, IsValid = false };
        }

        private static string NormalizeChatCompletionsUrl(string rawUrl)
        {
            if (string.IsNullOrWhiteSpace(rawUrl)) return DefaultOllamaUrl;
            string trimmed = rawUrl.Trim().TrimEnd('/');
            if (trimmed.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase))
                return trimmed;
            if (trimmed.EndsWith("/v1", StringComparison.OrdinalIgnoreCase))
                return trimmed + "/chat/completions";

            Uri parsed;
            if (Uri.TryCreate(trimmed, UriKind.Absolute, out parsed) &&
                (string.IsNullOrEmpty(parsed.AbsolutePath) || parsed.AbsolutePath == "/"))
            {
                return trimmed + "/v1/chat/completions";
            }
            return trimmed;
        }

        /// <summary>
        /// Chống SSRF cho NOVA_AI_BASE_URL:
        /// Chỉ chấp nhận http://localhost, http://127.0.0.1 hoặc https:// hợp lệ (chặn metadata nội bộ & user-info).
        /// </summary>
        internal static bool TryValidateEndpointUri(string rawUrl, out Uri safeUri)
        {
            safeUri = null;
            if (string.IsNullOrWhiteSpace(rawUrl)) return false;

            Uri uri;
            if (!Uri.TryCreate(rawUrl.Trim(), UriKind.Absolute, out uri)) return false;
            if (!string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Fragment)) return false;
            if (string.IsNullOrWhiteSpace(uri.Host)) return false;

            // Tuyệt đối chặn IP metadata đám mây kể cả qua HTTPS
            if (uri.Host.StartsWith("169.254.", StringComparison.Ordinal) ||
                string.Equals(uri.Host, "metadata.google.internal", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
            {
                if (!IsLoopbackHost(uri.Host)) return false;
                safeUri = uri;
                return true;
            }

            if (string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                if (IsPrivateLanHost(uri.Host)) return false;
                safeUri = uri;
                return true;
            }

            return false;
        }

        private static bool IsLoopbackHost(string host)
        {
            return string.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase)
                || string.Equals(host, "127.0.0.1", StringComparison.Ordinal);
        }

        private static bool IsPrivateLanHost(string host)
        {
            if (string.IsNullOrEmpty(host)) return true;
            if (host.StartsWith("10.", StringComparison.Ordinal) ||
                host.StartsWith("192.168.", StringComparison.Ordinal) ||
                host.StartsWith("127.", StringComparison.Ordinal) ||
                host.StartsWith("0.", StringComparison.Ordinal) ||
                host.Contains(":"))
            {
                return !IsLoopbackHost(host);
            }
            Match m172 = Regex.Match(host, @"^172\.(\d{1,3})\.");
            if (m172.Success)
            {
                int second;
                if (int.TryParse(m172.Groups[1].Value, out second) && second >= 16 && second <= 31)
                    return true;
            }
            return false;
        }

        internal enum Tool
        {
            SearchProducts, GetProductDetails, CheckStock, GetSaleProducts,
            RecommendOutfit, CompareProducts, StyleConsultation,
            GetCart, GetMyOrders, GetStorePolicies
        }

        internal sealed class Call
        {
            public Tool Name;
            public int ProductId;
            public string Category;
            public string CallId;
            public string Arguments;
            public string Input;
        }

        // DTO cho OpenAI Responses API (/v1/responses)
        private sealed class ResponsesOutput
        {
            public string type { get; set; }
            public string name { get; set; }
            public string arguments { get; set; }
            public string call_id { get; set; }
            public string text { get; set; }
            public ResponsesOutput[] content { get; set; }
        }

        private sealed class ResponsesApiEnvelope
        {
            public string status { get; set; }
            public ResponsesOutput[] output { get; set; }
        }

        private sealed class ResponsesStreamEvent
        {
            public string type { get; set; }
            public string delta { get; set; }
        }

        // DTO cho chuẩn OpenAI Chat Completions (/v1/chat/completions - Ollama, LM Studio, vLLM, GitHub Models...)
        private sealed class ChatFunctionCallDto
        {
            public string name { get; set; }
            public string arguments { get; set; }
        }

        private sealed class ChatToolCallDto
        {
            public string id { get; set; }
            public string type { get; set; }
            public ChatFunctionCallDto function { get; set; }
        }

        private sealed class ChatMessageDto
        {
            public string role { get; set; }
            public string content { get; set; }
            public ChatToolCallDto[] tool_calls { get; set; }
        }

        private sealed class ChatChoiceDto
        {
            public ChatMessageDto message { get; set; }
            public ChatMessageDto delta { get; set; }
            public string finish_reason { get; set; }
        }

        private sealed class ChatCompletionEnvelope
        {
            public ChatChoiceDto[] choices { get; set; }
        }

        private static object BuildParametersSchema(Tool tool, string[] categories, int[] ids)
        {
            var fields = new Dictionary<string, object>();
            if (tool == Tool.SearchProducts || tool == Tool.GetSaleProducts)
                fields.Add("category", new { type = "string", @enum = categories });
            if (tool == Tool.GetProductDetails || tool == Tool.CheckStock)
                fields.Add("productId", new { type = "integer", @enum = ids });

            return new
            {
                type = "object",
                properties = fields,
                required = fields.Keys.ToArray(),
                additionalProperties = false
            };
        }

        private static object ResponsesFunction(Tool tool, string description, string[] categories, int[] ids)
        {
            return new
            {
                type = "function",
                name = tool.ToString(),
                description,
                strict = true,
                parameters = BuildParametersSchema(tool, categories, ids)
            };
        }

        private static object ChatCompletionsFunction(Tool tool, string description, string[] categories, int[] ids)
        {
            return new
            {
                type = "function",
                function = new
                {
                    name = tool.ToString(),
                    description,
                    parameters = BuildParametersSchema(tool, categories, ids)
                }
            };
        }

        private static Call ValidateToolCallRaw(string rawName, string rawArguments, string rawCallId,
            string[] categories, int[] ids, JavaScriptSerializer json)
        {
            Tool name;
            string arguments = string.IsNullOrWhiteSpace(rawArguments) ? "{}" : rawArguments.Trim();
            if (string.IsNullOrWhiteSpace(rawName) || !Enum.TryParse(rawName, out name) ||
                !Enum.IsDefined(typeof(Tool), name) || name.ToString() != rawName ||
                arguments.Length > 512)
            {
                return null;
            }

            Dictionary<string, object> args;
            try
            {
                args = json.Deserialize<Dictionary<string, object>>(arguments);
            }
            catch
            {
                return null;
            }
            if (args == null) return null;

            var call = new Call
            {
                Name = name,
                CallId = string.IsNullOrWhiteSpace(rawCallId) ? "call_local_1" : rawCallId,
                Arguments = arguments
            };

            object value;
            switch (name)
            {
                case Tool.GetProductDetails:
                case Tool.CheckStock:
                    int parsedId;
                    if (args.Count != 1 || !args.TryGetValue("productId", out value) ||
                        !TryConvertToInt(value, out parsedId) || !ids.Contains(parsedId))
                        return null;
                    call.ProductId = parsedId;
                    break;
                case Tool.SearchProducts:
                case Tool.GetSaleProducts:
                    if (args.Count != 1 || !args.TryGetValue("category", out value) ||
                        !categories.Contains((value as string) ?? string.Empty))
                        return null;
                    call.Category = (value as string) ?? string.Empty;
                    break;
                default:
                    if (args.Count != 0) return null;
                    break;
            }
            return call;
        }

        private static bool TryConvertToInt(object value, out int result)
        {
            if (value is int) { result = (int)value; return true; }
            if (value is long) { result = (int)(long)value; return true; }
            if (value is decimal) { result = (int)(decimal)value; return true; }
            return int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out result);
        }

        private sealed class MessageCounter
        {
            public int Count;
        }

        internal static bool TryAcceptMessage(string address)
        {
            var counter = new MessageCounter();
            var existing = HttpRuntime.Cache.Add("nova:chat:" + address, counter, null,
                DateTime.UtcNow.AddMinutes(1), Cache.NoSlidingExpiration, CacheItemPriority.Normal, null);
            counter = (MessageCounter)existing ?? counter;
            return Interlocked.Increment(ref counter.Count) <= 12;
        }

        private static Tuple<Tool, string>[] ToolCatalog()
        {
            return new[]
            {
                Tuple.Create(Tool.SearchProducts, "Tìm sản phẩm đang bán theo bộ lọc."),
                Tuple.Create(Tool.GetProductDetails, "Tên, mô tả, giá và biến thể của một mẫu."),
                Tuple.Create(Tool.CheckStock, "Tra số lượng theo mẫu, màu và cỡ."),
                Tuple.Create(Tool.GetSaleProducts, "Tìm sản phẩm đang giảm giá."),
                Tuple.Create(Tool.RecommendOutfit, "Ghép combo áo, quần và phụ kiện theo dịp, phong cách và tổng ngân sách."),
                Tuple.Create(Tool.CompareProducts, "So sánh ưu nhược điểm giữa 2 đến 3 sản phẩm đang xem hoặc theo yêu cầu."),
                Tuple.Create(Tool.StyleConsultation, "Tư vấn phong cách (Hàn Quốc, Old Money, Minimalist, Streetwear, Smart Casual, Vintage, Hollywood), vóc dáng, phối màu, phụ kiện hoặc gỡ rối cho khách phân vân."),
                Tuple.Create(Tool.GetCart, "Giỏ hàng của phiên hiện tại."),
                Tuple.Create(Tool.GetMyOrders, "Đơn hàng của người đang đăng nhập."),
                Tuple.Create(Tool.GetStorePolicies, "Chính sách giao hàng, thanh toán, đổi size, bảo hành.")
            };
        }

        internal static async Task<Call> ChooseToolAsync(string message, object preferences, object recentTurns,
            IEnumerable<string> activeCategories, IEnumerable<int> referencedIds)
        {
            var settings = ResolveSettings();
            if (!settings.IsValid || IsQuotaLimited || IsServiceUnreachable) return null;

            var json = new JavaScriptSerializer();
            var categories = activeCategories.Where(c => !string.IsNullOrEmpty(c)).Concat(new[] { "" }).Distinct().ToArray();
            var ids = referencedIds.Concat(new[] { 0 }).Distinct().ToArray();
            var input = json.Serialize(new { message, preferences, recentTurns });
            var defs = ToolCatalog();

            if (settings.Protocol == WireProtocol.ChatCompletions)
            {
                var chatTools = defs.Select(d => ChatCompletionsFunction(d.Item1, d.Item2, categories, ids)).ToArray();
                var chatPayload = new
                {
                    model = settings.Model,
                    messages = new object[]
                    {
                        new { role = "system", content = StylistPromptProvider.GetRouterInstructions() },
                        new { role = "user", content = input }
                    },
                    tools = chatTools,
                    tool_choice = "auto",
                    temperature = 0.0,
                    max_tokens = 220,
                    stream = false
                };

                return await SendJsonAsync<ChatCompletionEnvelope, Call>(settings, chatPayload, env =>
                {
                    var tc = env?.choices?.FirstOrDefault()?.message?.tool_calls?.FirstOrDefault();
                    if (tc?.function == null) return null;
                    var call = ValidateToolCallRaw(tc.function.name, tc.function.arguments, tc.id, categories, ids, json);
                    if (call != null) call.Input = input;
                    return call;
                }, markUnreachableOnHttp400: false).ConfigureAwait(false);
            }

            var tools = defs.Select(d => ResponsesFunction(d.Item1, d.Item2, categories, ids)).ToArray();
            var payload = new
            {
                model = settings.Model,
                instructions = StylistPromptProvider.GetRouterInstructions(),
                input,
                tools,
                tool_choice = "required",
                parallel_tool_calls = false,
                max_output_tokens = 300,
                store = false
            };

            return await SendJsonAsync<ResponsesApiEnvelope, Call>(settings, payload, env =>
            {
                if (env?.status != "completed" || env.output == null) return null;
                var item = env.output.SingleOrDefault(o => o?.type == "function_call");
                if (item == null) return null;
                var call = ValidateToolCallRaw(item.name, item.arguments, item.call_id, categories, ids, json);
                if (call != null) call.Input = input;
                return call;
            }).ConfigureAwait(false);
        }

        // Only public, in-stock candidates can be ranked. The provider cannot supply prices or links.
        internal static Task<int[]> RankAsync(Call call, object candidates, int[] ids)
        {
            var settings = ResolveSettings();
            if (!settings.IsValid || IsQuotaLimited || IsServiceUnreachable || call == null)
                return Task.FromResult<int[]>(null);

            var json = new JavaScriptSerializer();

            if (settings.Protocol == WireProtocol.ChatCompletions)
            {
                var chatPayload = new
                {
                    model = settings.Model,
                    messages = new object[]
                    {
                        new
                        {
                            role = "system",
                            content = StylistPromptProvider.GetRankingInstructions() +
                                "\nChỉ trả về đúng một đối tượng JSON theo mẫu: {\"ids\": [mã_1, mã_2]} (tối đa 4 mã có thật trong candidates)."
                        },
                        new
                        {
                            role = "user",
                            content = json.Serialize(new { request = call.Input, candidates })
                        }
                    },
                    response_format = new { type = "json_object" },
                    temperature = 0.1,
                    max_tokens = 120,
                    stream = false
                };

                return SendJsonAsync<ChatCompletionEnvelope, int[]>(settings, chatPayload, env =>
                {
                    string rawText = StripReasoningBlocks(env?.choices?.FirstOrDefault()?.message?.content);
                    return ParseRankedIds(rawText, ids, json);
                }, markUnreachableOnHttp400: false);
            }

            var schema = new
            {
                type = "object",
                properties = new { ids = new { type = "array", items = new { type = "integer", @enum = ids } } },
                required = new[] { "ids" },
                additionalProperties = false
            };
            var payload = new
            {
                model = settings.Model,
                instructions = StylistPromptProvider.GetRankingInstructions(),
                input = new object[]
                {
                    new { role = "user", content = call.Input },
                    new { type = "function_call", call_id = call.CallId, name = call.Name.ToString(), arguments = call.Arguments },
                    new { type = "function_call_output", call_id = call.CallId, output = json.Serialize(candidates) }
                },
                text = new { format = new { type = "json_schema", name = "matches", strict = true, schema } },
                max_output_tokens = 120,
                store = false
            };

            return SendJsonAsync<ResponsesApiEnvelope, int[]>(settings, payload, env =>
            {
                if (env?.status != "completed" || env.output == null) return null;
                var part = env.output.Where(o => o?.type == "message" && o.content != null)
                    .SelectMany(o => o.content).FirstOrDefault(c => c?.type == "output_text");
                return ParseRankedIds(part?.text, ids, json);
            });
        }

        private static int[] ParseRankedIds(string rawText, int[] allowedIds, JavaScriptSerializer json)
        {
            if (string.IsNullOrWhiteSpace(rawText)) return null;
            string cleaned = rawText.Trim();
            int firstBrace = cleaned.IndexOf('{');
            int lastBrace = cleaned.LastIndexOf('}');
            if (firstBrace >= 0 && lastBrace > firstBrace)
            {
                cleaned = cleaned.Substring(firstBrace, lastBrace - firstBrace + 1);
            }

            try
            {
                var result = json.Deserialize<Dictionary<string, int[]>>(cleaned);
                int[] ranked;
                if (result == null || !result.TryGetValue("ids", out ranked) || ranked == null ||
                    ranked.Length == 0 || ranked.Length > 4 || ranked.Any(id => !allowedIds.Contains(id)))
                {
                    return null;
                }
                return ranked.Distinct().ToArray();
            }
            catch
            {
                return null;
            }
        }

        private static string BuildStylistPromptInstructions()
        {
            return StylistPromptProvider.GetApiSystemPrompt() +
                "\nYÊU CẦU ĐỊNH DẠNG PHẢN HỒI:\n" +
                "- Tiếng Việt tự nhiên, ngắn gọn (tối đa ~120-150 từ), chỉ dùng văn bản thuần, **in đậm** và gạch đầu dòng '-'.\n" +
                "- Không lặp lại lời chào sau lượt đầu. Không dùng emoji. Hỏi thêm tối đa 1-2 ý cần thiết.\n" +
                "- Chỉ dùng đúng tên SP, giá, màu, size và thông số trong groundedFacts; không tự thêm URL hay bịa giá/tồn kho.";
        }

        private static bool IsGeminiEndpoint(Uri endpoint)
        {
            return endpoint != null && string.Equals(endpoint.Host, "generativelanguage.googleapis.com", StringComparison.OrdinalIgnoreCase);
        }

        private static object BuildChatCompletionsPayload(ProviderSettings settings, string systemPrompt, string userContent, double temperature, int maxTokens, bool stream)
        {
            if (IsGeminiEndpoint(settings.Endpoint))
            {
                // Gemini 2.5 tính cả thinking tokens vào max_tokens; tắt reasoning_effort để trả lời nhanh ~0.3s và không bị cắt rỗng
                return new
                {
                    model = settings.Model,
                    messages = new object[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user", content = userContent }
                    },
                    reasoning_effort = "none",
                    temperature,
                    max_tokens = Math.Max(maxTokens, 1024),
                    stream
                };
            }

            return new
            {
                model = settings.Model,
                messages = new object[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userContent }
                },
                temperature,
                max_tokens = maxTokens,
                stream
            };
        }

        /// <summary>
        /// Dùng System Prompt Stylist bảo trì ngoài file để viết câu trả lời tự nhiên (non-stream)
        /// dựa trên dữ liệu đã xác thực từ kho hàng NOVA.VN (không gửi PII, đơn hàng hay giỏ hàng).
        /// </summary>
        internal static Task<string> ComposeStylistReplyAsync(string sanitizedRequest, object profileContext, object groundedFacts, object recentTurns)
        {
            var settings = ResolveSettings();
            if (!settings.IsValid || IsQuotaLimited || IsServiceUnreachable || groundedFacts == null)
                return Task.FromResult<string>(null);

            var json = new JavaScriptSerializer();
            string systemPrompt = BuildStylistPromptInstructions();
            string factsJson = json.Serialize(new
            {
                sanitizedRequest,
                profile = profileContext,
                groundedFacts,
                recentTurns
            });

            if (settings.Protocol == WireProtocol.ChatCompletions)
            {
                var chatPayload = BuildChatCompletionsPayload(settings, systemPrompt, factsJson, 0.35, 320, stream: false);

                return SendJsonAsync<ChatCompletionEnvelope, string>(settings, chatPayload, env =>
                {
                    string content = env?.choices?.FirstOrDefault()?.message?.content;
                    return CleanAndVerifyGroundedReply(content, factsJson);
                });
            }

            var payload = new
            {
                model = settings.Model,
                instructions = systemPrompt,
                input = factsJson,
                max_output_tokens = 320,
                store = false
            };

            return SendJsonAsync<ResponsesApiEnvelope, string>(settings, payload, env =>
            {
                if (env?.status != "completed" || env.output == null) return null;
                var part = env.output.Where(o => o?.type == "message" && o.content != null)
                    .SelectMany(o => o.content).FirstOrDefault(c => c?.type == "output_text");
                return CleanAndVerifyGroundedReply(part?.text, factsJson);
            });
        }

        /// <summary>
        /// Stream câu trả lời stylist theo thời gian thực qua SSE cho cả chuẩn Chat Completions (Ollama/GitHub repo)
        /// và OpenAI Responses API, tôn trọng CancellationToken khi khách bấm Dừng trả lời.
        /// </summary>
        internal static async Task<string> StreamStylistReplyAsync(
            string sanitizedRequest,
            object profileContext,
            object groundedFacts,
            object recentTurns,
            Action<string> onDelta,
            CancellationToken cancellationToken)
        {
            var settings = ResolveSettings();
            if (!settings.IsValid || IsQuotaLimited || IsServiceUnreachable || groundedFacts == null)
                return null;

            var json = new JavaScriptSerializer();
            string systemPrompt = BuildStylistPromptInstructions();
            string factsJson = json.Serialize(new
            {
                sanitizedRequest,
                profile = profileContext,
                groundedFacts,
                recentTurns
            });

            object payload = settings.Protocol == WireProtocol.ChatCompletions
                ? BuildChatCompletionsPayload(settings, systemPrompt, factsJson, 0.35, 320, stream: true)
                : new
                {
                    model = settings.Model,
                    instructions = systemPrompt,
                    input = factsJson,
                    max_output_tokens = 320,
                    stream = true,
                    store = false
                };

            try
            {
                using (var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
                {
                    timeoutCts.CancelAfter(TimeSpan.FromSeconds(18));
                    using (var request = BuildHttpRequest(settings, json.Serialize(payload), acceptSse: true))
                    using (var response = await Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeoutCts.Token).ConfigureAwait(false))
                    {
                        if ((int)response.StatusCode == 429)
                        {
                            MarkRateLimited();
                            return null;
                        }
                        if ((int)response.StatusCode >= 500)
                        {
                            MarkTemporarilyUnreachable();
                            return null;
                        }
                        if (!response.IsSuccessStatusCode)
                        {
                            return null;
                        }

                        var rawText = new StringBuilder();
                        var visibleText = new StringBuilder();
                        bool insideThinkBlock = false;
                        string pendingTagBuffer = string.Empty;
                        int totalReadBytes = 0;

                        using (var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                        using (var reader = new StreamReader(stream, Encoding.UTF8))
                        {
                            while (!reader.EndOfStream && !timeoutCts.Token.IsCancellationRequested)
                            {
                                string line = await reader.ReadLineAsync().ConfigureAwait(false);
                                if (line == null) break;
                                totalReadBytes += Encoding.UTF8.GetByteCount(line);
                                if (totalReadBytes > MaxStreamReadBytes) break;

                                if (!line.StartsWith("data:", StringComparison.Ordinal)) continue;
                                string data = line.Substring(5).Trim();
                                if (string.IsNullOrEmpty(data)) continue;
                                if (data == "[DONE]") break;

                                string chunk = null;
                                bool shouldBreak = false;

                                if (settings.Protocol == WireProtocol.ChatCompletions)
                                {
                                    ChatCompletionEnvelope env;
                                    try { env = json.Deserialize<ChatCompletionEnvelope>(data); }
                                    catch { continue; }

                                    var choice = env?.choices?.FirstOrDefault();
                                    chunk = choice?.delta?.content;
                                    if (string.IsNullOrEmpty(chunk) && choice?.message?.content != null && rawText.Length == 0)
                                    {
                                        chunk = choice.message.content;
                                    }
                                }
                                else
                                {
                                    ResponsesStreamEvent ev;
                                    try { ev = json.Deserialize<ResponsesStreamEvent>(data); }
                                    catch { continue; }

                                    if (ev != null && ev.type == "response.output_text.delta")
                                    {
                                        chunk = ev.delta;
                                    }
                                    else if (ev != null && (ev.type == "response.completed" || ev.type == "response.failed"))
                                    {
                                        shouldBreak = true;
                                    }
                                }

                                if (!string.IsNullOrEmpty(chunk))
                                {
                                    rawText.Append(chunk);
                                    string emitPiece = FilterStreamingChunk(chunk, ref insideThinkBlock, ref pendingTagBuffer);
                                    if (!string.IsNullOrEmpty(emitPiece) && visibleText.Length < 1200)
                                    {
                                        visibleText.Append(emitPiece);
                                        onDelta?.Invoke(emitPiece);
                                    }
                                }

                                if (shouldBreak) break;
                            }
                        }

                        if (!string.IsNullOrEmpty(pendingTagBuffer) && !insideThinkBlock && visibleText.Length < 1200)
                        {
                            string tail = SanitizeStreamPiece(pendingTagBuffer);
                            if (!string.IsNullOrEmpty(tail))
                            {
                                visibleText.Append(tail);
                                onDelta?.Invoke(tail);
                            }
                        }

                        return CleanAndVerifyGroundedReply(visibleText.Length > 0 ? visibleText.ToString() : rawText.ToString(), factsJson);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                if (!cancellationToken.IsCancellationRequested)
                {
                    MarkTemporarilyUnreachable();
                }
                return null;
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is IOException ||
                ex is ArgumentException || ex is InvalidOperationException || ex is FormatException)
            {
                MarkTemporarilyUnreachable();
                return null;
            }
        }

        /// <summary>
        /// Ẩn khối suy luận &lt;think&gt;...&lt;/think&gt; (nếu người dùng chạy model reasoning như DeepSeek-R1 / Qwen3 trên Ollama)
        /// đồng thời loại bỏ emoji/URL trước khi phát token ra khung chat.
        /// </summary>
        private static string FilterStreamingChunk(string chunk, ref bool insideThinkBlock, ref string pending)
        {
            string combined = pending + chunk;
            pending = string.Empty;
            var output = new StringBuilder();
            int idx = 0;

            while (idx < combined.Length)
            {
                if (!insideThinkBlock)
                {
                    int openIdx = combined.IndexOf("<think>", idx, StringComparison.OrdinalIgnoreCase);
                    if (openIdx >= 0)
                    {
                        output.Append(combined.Substring(idx, openIdx - idx));
                        insideThinkBlock = true;
                        idx = openIdx + 7;
                        continue;
                    }

                    // Giữ lại tiền tố nghi ngờ là thẻ <think> đang cắt dở giữa 2 chunk
                    int lt = combined.LastIndexOf('<');
                    if (lt >= idx && combined.Length - lt < 7 && "<think>".StartsWith(combined.Substring(lt), StringComparison.OrdinalIgnoreCase))
                    {
                        output.Append(combined.Substring(idx, lt - idx));
                        pending = combined.Substring(lt);
                        break;
                    }

                    output.Append(combined.Substring(idx));
                    break;
                }
                else
                {
                    int closeIdx = combined.IndexOf("</think>", idx, StringComparison.OrdinalIgnoreCase);
                    if (closeIdx >= 0)
                    {
                        insideThinkBlock = false;
                        idx = closeIdx + 8;
                        // Bỏ dòng trắng ngay sau </think>
                        while (idx < combined.Length && (combined[idx] == '\r' || combined[idx] == '\n'))
                            idx++;
                        continue;
                    }

                    // Vẫn đang trong <think>, chỉ giữ lại đuôi ngắn phòng thẻ </think> cắt ngang chunk
                    if (combined.Length - idx > 8)
                    {
                        pending = combined.Substring(combined.Length - 8);
                    }
                    else
                    {
                        pending = combined.Substring(idx);
                    }
                    break;
                }
            }

            return SanitizeStreamPiece(output.ToString());
        }

        private static string SanitizeStreamPiece(string piece)
        {
            if (string.IsNullOrEmpty(piece)) return string.Empty;
            string clean = Regex.Replace(piece, @"[\uD83C-\uDBFF][\uDC00-\uDFFF]", string.Empty);
            clean = Regex.Replace(clean, @"https?://\S+", string.Empty);
            return clean;
        }

        private static string StripReasoningBlocks(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            string text = Regex.Replace(raw, @"<think>[\s\S]*?</think>", string.Empty, RegexOptions.IgnoreCase);
            text = Regex.Replace(text, @"<think>[\s\S]*$", string.Empty, RegexOptions.IgnoreCase);
            return text.Trim();
        }

        private static string CleanAndVerifyGroundedReply(string raw, string factsJson)
        {
            string cleaned = SanitizeStylistReply(raw);
            if (string.IsNullOrWhiteSpace(cleaned)) return null;

            // Kiểm chứng chống bịa giá: mọi con số tiền tệ (>= 10.000đ) trong câu trả lời phải khớp dữ liệu groundedFacts
            foreach (Match m in Regex.Matches(cleaned, @"\b(\d{1,3}(?:[.,]\d{3})+)\s*(?:₫|(?:đ|vnd|vnđ)\b)", RegexOptions.IgnoreCase))
            {
                string digitsOnly = Regex.Replace(m.Groups[1].Value, @"[.,]", string.Empty);
                if (!string.IsNullOrEmpty(digitsOnly) && digitsOnly.Length >= 5 &&
                    factsJson.IndexOf(digitsOnly, StringComparison.Ordinal) < 0)
                {
                    return null;
                }
            }

            return cleaned;
        }

        private static string SanitizeStylistReply(string raw)
        {
            string stripped = StripReasoningBlocks(raw);
            if (string.IsNullOrWhiteSpace(stripped)) return null;

            string text = Regex.Replace(stripped, @"^#{1,6}\s*", string.Empty, RegexOptions.Multiline);
            text = Regex.Replace(text, @"[\uD83C-\uDBFF][\uDC00-\uDFFF]", string.Empty);
            text = Regex.Replace(text, @"https?://\S+", string.Empty);
            text = Regex.Replace(text, @"[ \t]{2,}", " ");
            text = Regex.Replace(text, @"\r\n?", "\n");
            text = Regex.Replace(text, @"\n{3,}", "\n\n").Trim();
            if (text.Length > 1200) text = text.Substring(0, 1200).TrimEnd();
            return text;
        }

        private static HttpRequestMessage BuildHttpRequest(ProviderSettings settings, string jsonBody, bool acceptSse)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, settings.Endpoint);
            if (!string.IsNullOrWhiteSpace(settings.ApiKey))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.ApiKey);
            }
            if (acceptSse)
            {
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
            }
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            return request;
        }

        private static void MarkRateLimited()
        {
            Interlocked.Exchange(ref _retryAfterTicks, DateTime.UtcNow.AddMinutes(1).Ticks);
        }

        private static void MarkTemporarilyUnreachable()
        {
            Interlocked.Exchange(ref _unreachableUntilTicks, DateTime.UtcNow.AddSeconds(20).Ticks);
        }

        private static async Task<TResult> SendJsonAsync<TEnvelope, TResult>(
            ProviderSettings settings,
            object payload,
            Func<TEnvelope, TResult> parse,
            bool markUnreachableOnHttp400 = false)
            where TEnvelope : class
            where TResult : class
        {
            var json = new JavaScriptSerializer();
            try
            {
                using (var request = BuildHttpRequest(settings, json.Serialize(payload), acceptSse: false))
                using (var response = await Client.SendAsync(request).ConfigureAwait(false))
                {
                    if ((int)response.StatusCode == 429)
                    {
                        MarkRateLimited();
                        return null;
                    }
                    if ((int)response.StatusCode >= 500 || (markUnreachableOnHttp400 && !response.IsSuccessStatusCode))
                    {
                        MarkTemporarilyUnreachable();
                        return null;
                    }
                    if (!response.IsSuccessStatusCode)
                    {
                        return null;
                    }

                    string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var envelope = json.Deserialize<TEnvelope>(body);
                    return envelope == null ? null : parse(envelope);
                }
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is OperationCanceledException ||
                ex is IOException || ex is ArgumentException || ex is InvalidOperationException ||
                ex is FormatException || ex is OverflowException || ex is InvalidCastException)
            {
                MarkTemporarilyUnreachable();
                return null;
            }
        }
    }
}
