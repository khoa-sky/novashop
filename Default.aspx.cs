using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Models;
using NovaShop.Services;
using Tool = NovaShop.Services.AIChatService.Tool;

namespace NovaShop
{
    public partial class Default : Page
    {
        protected global::System.Web.UI.WebControls.Repeater rptHeroSlides;
        protected global::System.Web.UI.WebControls.Panel pnlHeroFallback;
        protected global::System.Web.UI.WebControls.Panel pnlCats;
        protected global::System.Web.UI.WebControls.Repeater rptCats;
        protected global::System.Web.UI.WebControls.Repeater rptFeatured;
        protected global::System.Web.UI.WebControls.Panel pnlNoFeatured;
        protected global::System.Web.UI.WebControls.Repeater rptLatest;
        protected global::System.Web.UI.WebControls.Panel pnlNoLatest;

        protected string BannerShirtUrl { get; private set; } = string.Empty;
        protected string BannerJeansUrl { get; private set; } = string.Empty;

        private bool _isChatApiRequest;
        private bool _isStreamRequest;
        private bool _streamedResponse;
        private bool _streamEmittedDelta;
        private string _chatApiJson;

        private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");
        private static readonly string[] SizeSortOrder = { "S", "M", "L", "XL", "XXL" };

        private sealed class ChatComboCartItemRequest
        {
            public int variantId { get; set; }
            public int quantity { get; set; }
        }

        private sealed class ChatRequestPayload
        {
            public string action { get; set; }
            public string message { get; set; }
            public string currentProduct { get; set; }
            public int variantId { get; set; }
            public int quantity { get; set; }
            public List<ChatComboCartItemRequest> items { get; set; }
        }

        private sealed class ChatTurn
        {
            public string message { get; set; }
            public ChatResponsePayload response { get; set; }
            public string intent { get; set; }
        }

        // The rolling summary survives eviction of older pairs, only within this login session.
        private sealed class Conversation
        {
            public int Owner;
            public readonly List<ChatTurn> Turns = new List<ChatTurn>();
            public int? Height;
            public int? Weight;
            public string BodyShape;
            public string FitPreference;
            public string SkinTone;
            public decimal? MinPrice;
            public decimal? MaxPrice;
            public string Color;
            public string Size;
            public string Style;
            public string StyleKey;
            public string Occasion;
            public string Category;
            public bool Sale;
            public string[] Keywords = new string[0];
            public int? SelectedId;
            public string PageProduct;
            public string SelectedName;
            public string LastInterest;
            public string PreferredColor;
            public string CustomerPronoun = "bạn";
            public string SelfPronoun = "mình";
            public bool HasGreeted;
            public string CustomerMood = "neutral";
            public List<int> Choices = new List<int>();

            public StylistAdvisor.StylistProfile ToStylistProfile()
            {
                return new StylistAdvisor.StylistProfile
                {
                    HeightCm = Height,
                    WeightKg = Weight,
                    BodyShape = BodyShape,
                    FitPreference = FitPreference,
                    StyleKey = StyleKey,
                    OccasionKey = Occasion,
                    PreferredColor = PreferredColor,
                    SkinTone = SkinTone,
                    MinPrice = MinPrice,
                    MaxPrice = MaxPrice,
                    Size = Size,
                    CustomerPronoun = CustomerPronoun,
                    SelfPronoun = SelfPronoun,
                    HasGreeted = HasGreeted,
                    TurnCount = Turns.Count,
                    CustomerMood = CustomerMood
                };
            }

            public void ApplyStylistProfile(StylistAdvisor.StylistProfile profile)
            {
                if (profile == null) return;
                Height = profile.HeightCm;
                Weight = profile.WeightKg;
                BodyShape = profile.BodyShape;
                FitPreference = profile.FitPreference;
                SkinTone = profile.SkinTone;
                StyleKey = profile.StyleKey;
                Style = StylistAdvisor.GetStyleDisplayName(profile.StyleKey);
                Occasion = profile.OccasionKey;
                CustomerPronoun = profile.CustomerPronoun;
                SelfPronoun = profile.SelfPronoun;
                CustomerMood = profile.CustomerMood;
            }
        }

        private Conversation _chat;
        private string _intent;

        private sealed class ChatProductVariantOption
        {
            public int variantId { get; set; }
            public string color { get; set; }
            public string size { get; set; }
            public int stock { get; set; }
        }

        private sealed class ChatProductCard
        {
            public int id { get; set; }
            public string name { get; set; }
            public string category { get; set; }
            public string role { get; set; }
            public string imageUrl { get; set; }
            public string priceText { get; set; }
            public string originalPriceText { get; set; }
            public int discountPercent { get; set; }
            public string availableSizes { get; set; }
            public string productUrl { get; set; }
            public List<ChatProductVariantOption> variants { get; set; }
        }

        private sealed class ChatComboSummary
        {
            public string title { get; set; }
            public int itemCount { get; set; }
            public string totalText { get; set; }
            public string budgetNote { get; set; }
            public bool includesAccessory { get; set; }
        }

        private sealed class ChatActionLink
        {
            public string label { get; set; }
            public string url { get; set; }
        }

        private sealed class ChatComparisonItem
        {
            public int id { get; set; }
            public string name { get; set; }
            public string priceText { get; set; }
            public string pros { get; set; }
            public string cons { get; set; }
            public string bestFor { get; set; }
            public string productUrl { get; set; }
        }

        private sealed class ChatResponsePayload
        {
            public string reply { get; set; }
            public List<ChatProductCard> products { get; set; }
            public ChatComboSummary combo { get; set; }
            public List<ChatComparisonItem> comparison { get; set; }
            public List<string> suggestions { get; set; }
            public ChatActionLink actionLink { get; set; }
            public bool apiQuotaLimited { get; set; }
            public bool aiServiceFallback { get; set; }
            public string aiProvider { get; set; }
            public string errorCode { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.Equals(Request.QueryString["nova_chat_api"], "1", StringComparison.Ordinal))
            {
                RegisterAsyncTask(new PageAsyncTask(HandleChatApiRequest));
                return;
            }

            var categories = CatalogService.GetActiveCategories();
            BannerShirtUrl = ResolveBannerCategoryUrl(
                categories,
                new[] { "ao-so-mi" },
                new[] { "Áo sơ mi" },
                "Áo sơ mi");
            BannerJeansUrl = ResolveBannerCategoryUrl(
                categories,
                new[] { "quan-jeans", "jeans" },
                new[] { "Quần Jeans", "Quần jean" },
                "Jeans");

            if (!IsPostBack)
            {
                BindRandomHeroSlides();

                pnlCats.Visible = categories != null && categories.Count > 0;
                rptCats.DataSource = categories;
                rptCats.DataBind();

                var allFeatured = CatalogService.GetFeaturedProducts(40);
                List<Product> featured;
                if (allFeatured != null && allFeatured.Count > 8)
                {
                    // Giữ 4 mẫu biểu tượng chủ lực ở hàng đầu và random 4 mẫu nổi bật/sale khác trong kho
                    var pinned = allFeatured.Take(4).ToList();
                    var randomRest = allFeatured.Skip(4).OrderBy(_ => Guid.NewGuid()).Take(4).ToList();
                    featured = pinned.Concat(randomRest).ToList();
                }
                else
                {
                    featured = allFeatured;
                }
                bool hasFeatured = featured != null && featured.Count > 0;
                pnlNoFeatured.Visible = !hasFeatured;
                rptFeatured.Visible = hasFeatured;
                rptFeatured.DataSource = featured;
                rptFeatured.DataBind();

                var latest = CatalogService.GetLatestProducts(8);
                bool hasLatest = latest != null && latest.Count > 0;
                pnlNoLatest.Visible = !hasLatest;
                rptLatest.Visible = hasLatest;
                rptLatest.DataSource = latest;
                rptLatest.DataBind();
            }
        }

        protected override void Render(HtmlTextWriter writer)
        {
            if (_streamedResponse)
            {
                return;
            }

            if (_isChatApiRequest)
            {
                Response.ClearContent();
                Response.ContentType = "application/json; charset=utf-8";
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                writer.Write(_chatApiJson ?? "{}");
                return;
            }

            base.Render(writer);
        }

        private void BeginSseStream()
        {
            if (_streamedResponse) return;
            _streamedResponse = true;
            Response.Clear();
            Response.BufferOutput = false;
            Response.ContentType = "text/event-stream; charset=utf-8";
            Response.ContentEncoding = Encoding.UTF8;
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Headers["X-Accel-Buffering"] = "no";
        }

        private void WriteSseEvent(string eventName, object data, JavaScriptSerializer serializer)
        {
            if (!_streamedResponse || !Response.IsClientConnected) return;
            try
            {
                string json = serializer.Serialize(data);
                Response.Write("event: " + eventName + "\ndata: " + json + "\n\n");
                Response.Flush();
            }
            catch
            {
                // Khách đã đóng kết nối hoặc nhấn dừng trả lời
            }
        }

        private async Task StreamFallbackTextAsync(string text, JavaScriptSerializer serializer, System.Threading.CancellationToken token)
        {
            if (string.IsNullOrEmpty(text) || !_streamedResponse) return;
            // Chia theo cụm từ tự nhiên để hiển thị mượt theo thời gian thực và tối ưu tốc độ phản hồi
            var tokens = Regex.Matches(text, @"\S+\s*|\n").Cast<Match>().Select(m => m.Value).ToList();
            const int chunkSize = 6;
            for (int i = 0; i < tokens.Count; i += chunkSize)
            {
                if (token.IsCancellationRequested || !Response.IsClientConnected) break;
                string chunk = string.Concat(tokens.Skip(i).Take(chunkSize));
                WriteSseEvent("delta", new { text = chunk }, serializer);
                if (i + chunkSize < tokens.Count)
                {
                    try { await Task.Delay(10, token); }
                    catch (OperationCanceledException) { break; }
                }
            }
        }

        private async Task HandleChatApiRequest()
        {
            _isChatApiRequest = true;
            _isStreamRequest = Request.HttpMethod == "POST" && string.Equals(Request.QueryString["stream"], "1", StringComparison.Ordinal);
            _streamedResponse = false;
            _streamEmittedDelta = false;
            var serializer = new JavaScriptSerializer();

            try
            {
                Response.Cache.SetNoStore();
                int owner = AuthService.GetCurrentUser()?.UserID ?? 0;
                _chat = Session[AIChatService.ConversationKey] as Conversation;
                if (_chat == null || _chat.Owner != owner)
                {
                    _chat = new Conversation { Owner = owner };
                    Session[AIChatService.ConversationKey] = _chat;
                }

                string userMessage = string.Empty;
                string currentProduct = string.Empty;

                if (Request.ContentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase) &&
                    Request.InputStream != null && Request.InputStream.Length > 0)
                {
                    Request.InputStream.Position = 0;
                    using (var reader = new StreamReader(Request.InputStream, Encoding.UTF8, true, 1024, true))
                    {
                        string rawBody = reader.ReadToEnd();
                        if (!string.IsNullOrWhiteSpace(rawBody))
                        {
                            var payload = serializer.Deserialize<ChatRequestPayload>(rawBody);
                            if (payload != null)
                            {
                                if (Request.HttpMethod == "POST" && payload.action == "reset")
                                {
                                    Session.Remove(AIChatService.ConversationKey);
                                    _chatApiJson = "{}";
                                    return;
                                }
                                if (Request.HttpMethod == "POST" && payload.action == "history")
                                {
                                    _chatApiJson = serializer.Serialize(new { turns = _chat.Turns, cartCount = CartService.GetTotalQuantity() });
                                    return;
                                }
                                if (Request.HttpMethod == "POST" && payload.action == "add_to_cart")
                                {
                                    int qty = payload.quantity <= 0 ? 1 : Math.Min(payload.quantity, 20);
                                    string cartMsg = "Vui lòng chọn đầy đủ màu sắc và kích cỡ trước khi thêm vào giỏ.";
                                    bool ok = payload.variantId > 0 && CartService.AddToCart(payload.variantId, qty, out cartMsg);
                                    if (ok) HttpRuntime.Cache.Remove(CatalogSnapshotCacheKey);
                                    _chatApiJson = serializer.Serialize(new
                                    {
                                        ok,
                                        message = cartMsg,
                                        cartCount = CartService.GetTotalQuantity(),
                                        cartTotalText = FormatMoney(CartService.GetTotalAmount()),
                                        cartUrl = ResolveUrl("~/Cart.aspx")
                                    });
                                    return;
                                }
                                if (Request.HttpMethod == "POST" && payload.action == "add_combo_to_cart")
                                {
                                    _chatApiJson = serializer.Serialize(HandleAddComboToCart(payload.items));
                                    return;
                                }
                                userMessage = (payload.message ?? string.Empty).Trim();
                                currentProduct = (payload.currentProduct ?? string.Empty).Trim();
                            }
                        }
                    }
                }

                if (!AIChatService.TryAcceptMessage(Request.UserHostAddress))
                {
                    Response.StatusCode = 429;
                    Response.TrySkipIisCustomErrors = true;
                    Response.Headers["Retry-After"] = "60";
                    _chatApiJson = serializer.Serialize(new
                    {
                        reply = "Bạn đang gửi tin nhắn hơi nhanh. Vui lòng đợi khoảng 1 phút rồi thử lại.",
                        errorCode = "rate_limit",
                        retryAfterSeconds = 60
                    });
                    return;
                }

                if (string.IsNullOrEmpty(userMessage))
                {
                    userMessage = (Request.Form["message"] ?? Request.QueryString["q"] ?? string.Empty).Trim();
                }

                if (IsPrivateMessage(userMessage))
                {
                    _chatApiJson = serializer.Serialize(new { reply = "Bạn vui lòng bỏ thông tin cá nhân, mật khẩu hoặc thẻ thanh toán rồi gửi lại câu hỏi về trang phục nhé." });
                    return;
                }
                if (userMessage.Length > 400)
                {
                    userMessage = userMessage.Substring(0, 400);
                }

                if (currentProduct.Length > 200) currentProduct = currentProduct.Substring(0, 200);
                if (Request.HttpMethod != "POST") _chat = new Conversation();

                if (_isStreamRequest)
                {
                    BeginSseStream();
                    WriteSseEvent("status", new { text = "Đang phân tích nhu cầu & kiểm tra kho..." }, serializer);
                }

                var responsePayload = await BuildAssistantResponse(userMessage, currentProduct);
                responsePayload.apiQuotaLimited = AIChatService.IsQuotaLimited;
                responsePayload.aiServiceFallback = AIChatService.IsServiceUnreachable;
                responsePayload.aiProvider = AIChatService.IsConfigured
                    ? AIChatService.GetCurrentSettings().ProviderName
                    : "local-stylist";

                if (Request.HttpMethod == "POST" && userMessage.Length > 0 && (!_streamedResponse || Response.IsClientConnected))
                {
                    if (_intent != null && responsePayload.products?.Count > 0 && _intent != "selection")
                    {
                        _chat.Choices = responsePayload.products.Select(p => p.id).ToList();
                        _chat.SelectedId = _chat.Choices.Count == 1 ? (int?)_chat.Choices[0] : null;
                        _chat.SelectedName = _chat.SelectedId.HasValue ? responsePayload.products[0].name : null;
                    }
                    _chat.Turns.Add(new ChatTurn { message = userMessage, response = responsePayload, intent = _intent });
                    if (_chat.Turns.Count > 20) _chat.Turns.RemoveAt(0);
                }

                if (_streamedResponse)
                {
                    if (!_streamEmittedDelta && Response.IsClientConnected)
                    {
                        await StreamFallbackTextAsync(responsePayload.reply, serializer, Response.ClientDisconnectedToken);
                    }
                    if (Response.IsClientConnected)
                    {
                        WriteSseEvent("done", responsePayload, serializer);
                    }
                    return;
                }

                _chatApiJson = serializer.Serialize(responsePayload);
            }
            catch
            {
                var fallback = new ChatResponsePayload
                {
                    reply = "Hệ thống tư vấn vừa gặp gián đoạn nhỏ. Bạn thử gửi lại câu hỏi sau ít giây hoặc xem trực tiếp danh mục sản phẩm bên dưới nhé.",
                    errorCode = "server_error",
                    products = new List<ChatProductCard>(),
                    suggestions = DefaultSuggestions(),
                    actionLink = new ChatActionLink
                    {
                        label = "Xem tất cả sản phẩm",
                        url = ResolveUrl("~/Products.aspx")
                    }
                };
                if (_streamedResponse && Response.IsClientConnected)
                {
                    WriteSseEvent("error", fallback, serializer);
                    return;
                }
                _chatApiJson = serializer.Serialize(fallback);
            }
        }

        private static string NormalizeShorthand(string rawMessage)
        {
            string norm = NormalizeVietnamese(rawMessage);
            // Chuẩn hóa tiếng Việt không dấu, viết tắt và lỗi chính tả phổ biến
            norm = Regex.Replace(norm, @"\b(?:sz|size|szie|sze)\b", "size");
            norm = Regex.Replace(norm, @"\b(?:ao phong|aothun|ao thn|ao thun nam)\b", "ao thun");
            norm = Regex.Replace(norm, @"\b(?:somi|so mi nam|ao smi|aosomi)\b", "so mi");
            norm = Regex.Replace(norm, @"\b(?:ao khoc|aokhoac|ao khoat|khoac ngoai)\b", "ao khoac");
            norm = Regex.Replace(norm, @"\b(?:qtay|q tay|quantay)\b", "quan tay");
            norm = Regex.Replace(norm, @"\b(?:qjean|qjeans|q jean|quan jen|quanjean|quanjeans)\b", "quan jeans");
            norm = Regex.Replace(norm, @"\b(?:qdai|q dai|quandai)\b", "quan dai");
            norm = Regex.Replace(norm, @"\b(?:qshort|q short|quanshort)\b", "quan short");
            norm = Regex.Replace(norm, @"\b(?:pkien|phu ken|phukien)\b", "phu kien");
            norm = Regex.Replace(norm, @"\bss\b", "so sanh");
            norm = Regex.Replace(norm, @"\b(?:bnhiu|bnhieu|bn)\b", "bao nhieu");
            norm = Regex.Replace(norm, @"\btvan\b", "tu van");
            norm = Regex.Replace(norm, @"\b(?:ik|di)\s+(?:lam|lm)\b", "di lam");
            norm = Regex.Replace(norm, @"\bik\s+hoc\b", "di hoc");
            norm = Regex.Replace(norm, @"\boldmoney\b", "old money");
            norm = Regex.Replace(norm, @"\bhanquoc\b", "han quoc");
            norm = Regex.Replace(norm, @"\bsmartcasual\b", "smart casual");
            norm = Regex.Replace(norm, @"\b(?:holiwood|hollywod|hollwood)\b", "hollywood");
            norm = Regex.Replace(norm, @"\b(?:streetware|streatwear|streetwer)\b", "streetwear");
            norm = Regex.Replace(norm, @"\bminimalis\b", "minimalist");
            return norm;
        }

        private async Task<ChatResponsePayload> BuildAssistantResponse(string rawMessage, string currentProduct)
        {
            string norm = NormalizeShorthand(rawMessage);
            var response = new ChatResponsePayload
            {
                products = new List<ChatProductCard>(),
                suggestions = new List<string>()
            };

            var preProfile = _chat.ToStylistProfile();
            StylistAdvisor.UpdateProfileFromMessage(preProfile, norm);
            _chat.ApplyStylistProfile(preProfile);
            var addr = StylistAdvisor.GetAddressing(preProfile);

            if (string.IsNullOrWhiteSpace(norm))
            {
                response.reply = _chat.Turns.Count == 0 && !_chat.HasGreeted
                    ? string.Format("{0} đang tìm trang phục cho dịp nào, phong cách gì hay cần {1} chốt size theo chiều cao và cân nặng?", addr.CustomerCap, addr.Self)
                    : string.Format("{0} cần {1} hỗ trợ thêm về phối đồ, so sánh mẫu hay chọn size?", addr.CustomerCap, addr.Self);
                _chat.HasGreeted = true;
                response.suggestions = DefaultSuggestions();
                return response;
            }

            if (ContainsAny(norm, new[] { "ban nho gi", "con nho", "tom tat", "tieu chi cua", "so do cua" }))
                return SummarizePreferences();

            Tool fallback = DetectTool(norm, preProfile);
            bool personal = fallback == Tool.GetCart || fallback == Tool.GetMyOrders;
            if (!personal && fallback != Tool.GetStorePolicies)
            {
                var followUp = UpdatePreferences(norm, currentProduct);
                if (followUp != null) return followUp;
            }

            var profile = _chat.ToStylistProfile();
            addr = StylistAdvisor.GetAddressing(profile);

            // 4. Tư vấn chọn Size theo chiều cao / cân nặng / vóc dáng / sở thích mặc ôm-rộng
            int? heightCm;
            int? weightKg;
            ExtractBodyMetrics(norm, out heightCm, out weightKg);
            bool asksSize = heightCm.HasValue || weightKg.HasValue || norm == "size" ||
                            norm.Contains("size gi") || norm.Contains("size nao") ||
                            ContainsAny(norm, new[] { "chon size", "mac size", "tu van size", "bang size", "kich co", "co nao", "chieu cao", "can nang", "vua khong" });

            if (asksSize && (fallback == Tool.SearchProducts || fallback == Tool.StyleConsultation) &&
                !Regex.IsMatch(norm, @"\bsize\s+(xxl|xl|l|m|s)\b") &&
                !StylistAdvisor.IsComparisonRequest(norm) &&
                !Regex.IsMatch(norm, @"\b(phoi do|combo|outfit|set do|nguyen bo|tron bo)\b"))
            {
                _chat.HasGreeted = true;
                return await BuildSizeAdviceResponseAsync(norm);
            }

            // 5. Lời chào đơn thuần (chỉ chào ngắn gọn 1 lần, không lặp lại ở các lượt sau)
            if ((fallback == Tool.SearchProducts || fallback == Tool.StyleConsultation) && IsSimpleGreeting(norm))
            {
                if (_chat.Turns.Count == 0 && !_chat.HasGreeted)
                {
                    _chat.HasGreeted = true;
                    response.reply = string.Format("Chào {0}. {1} đang tìm đồ cho dịp nào (đi làm, đi học, hẹn hò, dự tiệc...) hay muốn thử một phong cách cụ thể nào?", addr.Customer, addr.CustomerCap);
                }
                else
                {
                    response.reply = string.Format("{0} vẫn đang nghe đây. {1} muốn xem thêm mẫu nào, so sánh sản phẩm hay đổi hướng phối đồ?", addr.SelfCap, addr.CustomerCap);
                }
                response.products = _chat.Turns.Count == 0 ? SuggestedCards(false) : new List<ChatProductCard>();
                response.suggestions = DefaultSuggestions();
                return response;
            }

            _chat.HasGreeted = true;

            if (fallback == Tool.SearchProducts && _chat.SelectedId.HasValue &&
                (norm.Contains("con mau") || (norm.Contains("size ") && _chat.Size != null)))
                fallback = Tool.CheckStock;

            if (_intent == "details") fallback = Tool.GetProductDetails;
            if (_intent == "stock") fallback = Tool.CheckStock;
            if (StylistAdvisor.IsComparisonRequest(norm)) fallback = Tool.CompareProducts;

            // 6. Hội thoại tự nhiên: hỏi danh tính AI (VD: "bạn có phải Gemini không"), phản hồi/góp ý ("chưa thành công", "cảm ơn"...)
            // hoặc câu nói chung không mang ý định lọc sản phẩm -> để Gemini Stylist trả lời trực tiếp, không ép tìm kho ngẫu nhiên.
            if (fallback == Tool.SearchProducts && !HasDirectShoppingIntent(norm))
            {
                return await BuildGeneralConversationResponseAsync(rawMessage, norm, profile);
            }

            // Tối ưu tốc độ & chi phí API: chỉ gọi LLM định tuyến tool khi câu thực sự có ý định mua sắm nhưng chưa rõ từ khóa/danh mục cụ thể
            bool needsLlmRouter = Request.HttpMethod == "POST" && AIChatService.IsConfigured &&
                                  fallback == Tool.SearchProducts &&
                                  DetectProductKeywords(norm).Count == 0 &&
                                  DetectCategorySlugs(norm).Count == 0;
            var call = needsLlmRouter ? await ChooseTool(norm) : null;
            // A malformed or unavailable model call can only fall back to a local read.
            if (call == null || (call.Name != fallback && (fallback != Tool.SearchProducts ||
                call.Name == Tool.GetCart || call.Name == Tool.GetMyOrders ||
                call.Name == Tool.CheckStock || call.Name == Tool.GetStorePolicies)))
                call = new AIChatService.Call { Name = fallback };

            if (_chat.SelectedId.HasValue && (call.Name == Tool.CheckStock || call.Name == Tool.GetProductDetails))
                call.ProductId = _chat.SelectedId.Value;
            return await ExecuteToolAsync(call, norm);
        }

        private static bool IsIdentityOrMetaQuestion(string norm)
        {
            return Regex.IsMatch(norm, @"\b(gemini|chatgpt|openai|ollama|gpt|claude|llama|model|ai nao|ai gi|ban la ai|ban co phai|la bot|tro ly gi|ai tao ra|ban lam duoc gi|ban ho tro gi|hoat dong chua|ket noi chua)\b");
        }

        private static bool HasDirectShoppingIntent(string norm)
        {
            if (string.IsNullOrEmpty(norm) || IsIdentityOrMetaQuestion(norm)) return false;
            if (DetectCategorySlugs(norm).Count > 0) return true;
            if (DetectProductKeywords(norm).Count > 0) return true;
            if (!string.IsNullOrEmpty(DetectColorKeyword(norm))) return true;
            if (StylistAdvisor.DetectStyleKey(norm) != null || StylistAdvisor.DetectOccasionKey(norm) != null) return true;
            decimal? minP, maxP;
            bool cheap;
            ExtractPriceFilter(norm, out minP, out maxP, out cheap);
            if (minP.HasValue || maxP.HasValue || cheap) return true;
            if (Regex.IsMatch(norm, @"\b(tim|mua|xem|san pham|mau nao|mau khac|re hon|mem hon|thap hon|bot tien|size\s*(?:xxl|xl|l|m|s)|bo loc|bo gioi han|tat ca danh muc|co do|ban gi)\b"))
                return true;
            return false;
        }

        private static string SafeGeneralText(string rawMessage)
        {
            string cleaned = (rawMessage ?? string.Empty).Trim();
            cleaned = Regex.Replace(cleaned, @"\S+@\S+", "[email]");
            cleaned = Regex.Replace(cleaned, @"https?://\S+", string.Empty);
            cleaned = Regex.Replace(cleaned, @"\b\d{8,}\b", "[number]");
            cleaned = Regex.Replace(cleaned, @"\b(?:anh|chị|chi|ông|ong|bà|ba)\s+(?:[A-ZÀ-Ỵ][\p{L}\p{M}]+\s*){1,4}", " ");
            cleaned = Regex.Replace(cleaned, @"\s+", " ").Trim();
            return cleaned.Length > 240 ? cleaned.Substring(0, 240) : cleaned;
        }

        private async Task<ChatResponsePayload> BuildGeneralConversationResponseAsync(string rawMessage, string norm, StylistAdvisor.StylistProfile profile)
        {
            var addr = StylistAdvisor.GetAddressing(profile);
            var settings = AIChatService.GetCurrentSettings();
            bool aiActive = AIChatService.IsConfigured;
            bool isIdentity = IsIdentityOrMetaQuestion(norm);
            bool isNegativeFeedback = Regex.IsMatch(norm, @"\b(chua thanh cong|chua duoc|tra loi sai|sai roi|nham roi|khong dung|loi roi|khong hieu|te|chan|khong phai)\b");
            bool isThanks = Regex.IsMatch(norm, @"\b(cam on|thanks|thank you|tks|ok|oke|duoc roi|tot qua|hay qua|tuyet)\b");

            string fallbackReply;
            object facts;
            if (isIdentity)
            {
                string engineDesc = aiActive
                    ? string.Format("hiện đang kết nối trực tiếp với mô hình AI **{0}** kết hợp dữ liệu kho hàng thời gian thực của NOVA.VN", settings.Model)
                    : "hiện đang chạy bằng hệ thống tư vấn cục bộ gắn trực tiếp với kho hàng NOVA.VN";

                fallbackReply = string.Format(
                    "{0} là **NOVA.VN AI** — stylist thời trang nam của NOVA.VN, {1}. {0} có thể hỗ trợ {2} tư vấn chọn size theo số đo, phối đồ theo 7 phong cách & 6 dịp mặc, ghép combo theo ngân sách hoặc so sánh sản phẩm có sẵn trong kho. {3} muốn thử hỏi một yêu cầu phối đồ hoặc chọn size ngay không?",
                    addr.SelfCap, engineDesc, addr.Customer, addr.CustomerCap);

                facts = new
                {
                    mode = "identity_and_capabilities",
                    assistantName = "NOVA.VN AI — Stylist thời trang nam",
                    aiConnected = aiActive,
                    activeModel = aiActive ? settings.Model : "StylistAdvisor (local)",
                    activeProvider = aiActive ? settings.ProviderName : "local",
                    capabilities = new[]
                    {
                        "Tư vấn chọn size theo chiều cao, cân nặng, vóc dáng và sở thích mặc ôm/rộng",
                        "Phối đồ theo 7 phong cách (Hàn Quốc, Old Money, Minimalist, Streetwear, Smart Casual, Vintage, Hollywood) và 6 dịp mặc",
                        "Ghép combo Áo + Quần + Phụ kiện trong tổng ngân sách kèm giải thích từng món",
                        "So sánh ưu nhược điểm giữa các sản phẩm và kiểm tra tồn kho, giỏ hàng, đơn hàng thực tế"
                    }
                };
            }
            else if (isNegativeFeedback)
            {
                fallbackReply = string.Format(
                    "{0} xin lỗi vì câu trả lời trước chưa đúng ý {1}. {1} nhắn lại ngắn gọn điều {1} đang cần (ví dụ: tư vấn size, phối đồ theo dịp/ngân sách, hay hỏi thông tin một mẫu cụ thể) để {0} hỗ trợ chính xác hơn nhé.",
                    addr.SelfCap, addr.Customer);

                facts = new
                {
                    mode = "feedback_recovery",
                    customerMessage = SafeGeneralText(rawMessage),
                    instruction = "Xin lỗi ngắn gọn, điềm tĩnh, không đổ lỗi và không gợi ý sản phẩm ngẫu nhiên; hỏi lại tối đa 1 ý để hỗ trợ đúng nhu cầu của khách."
                };
            }
            else if (isThanks)
            {
                fallbackReply = string.Format(
                    "Rất vui được hỗ trợ {0}. Khi nào {0} cần phối thêm set đồ, so sánh mẫu hay chốt size cứ nhắn {1} nhé.",
                    addr.Customer, addr.Self);

                facts = new
                {
                    mode = "acknowledgement",
                    customerMessage = SafeGeneralText(rawMessage),
                    instruction = "Đáp lại lịch sự, ngắn gọn, tự nhiên, không ép mua hàng."
                };
            }
            else
            {
                fallbackReply = string.Format(
                    "{0} chưa rõ lắm ý của {1}. {1} đang cần {0} tư vấn chọn size theo số đo, phối đồ theo dịp/phong cách hay tìm sản phẩm trong một mức ngân sách cụ thể?",
                    addr.SelfCap, addr.Customer);

                facts = new
                {
                    mode = "general_conversation",
                    customerMessage = SafeGeneralText(rawMessage),
                    instruction = "Trả lời tự nhiên, ngắn gọn đúng ngữ cảnh câu hỏi của khách với vai trò Stylist NOVA.VN; không bịa sản phẩm hay chính sách; gợi mở nhẹ nhàng về trang phục nếu phù hợp."
                };
            }

            string reply = await TryPolishReplyAsync(SafeGeneralText(rawMessage), profile, facts, fallbackReply, useRawRequestText: true);
            return new ChatResponsePayload
            {
                reply = reply,
                products = new List<ChatProductCard>(),
                suggestions = DefaultSuggestions()
            };
        }

        private static Tool DetectTool(string norm, StylistAdvisor.StylistProfile profile)
        {
            if (ContainsAny(norm, new[] { "don hang", "kiem tra don", "don cua toi", "trang thai don", "lich su mua", "my order", "huy don", "don gan nhat", "don cua minh" }))
                return Tool.GetMyOrders;
            if (ContainsAny(norm, new[] { "gio hang", "trong gio", "cart", "thanh toan bao nhieu", "gio cua toi", "gio cua minh" }))
                return Tool.GetCart;
            if (ContainsAny(norm, new[] { "doi tra", "doi size", "phi ship", "giao hang", "van chuyen", "cod", "chinh sach", "bao hanh", "thanh toan", "ship", "ma giam", "voucher", "coupon", "hoan tien" }))
                return Tool.GetStorePolicies;
            if (Regex.IsMatch(norm, @"\b(ton kho|kiem kho|con hang|con size|con mau|con bao nhieu|con may|het hang|stock)\b"))
                return Tool.CheckStock;
            if (StylistAdvisor.IsComparisonRequest(norm))
                return Tool.CompareProducts;
            if (Regex.IsMatch(norm, @"\b(chi tiet|thong tin|mo ta|chat lieu|gia cua|gia bao nhieu|gia may|san pham so|ma sp|id)\b|#\d"))
                return Tool.GetProductDetails;
            if (Regex.IsMatch(norm, @"\b(phoi do|phoi voi|phoi quan|phoi ao|outfit|combo|nguyen bo|tron bo|full set|mac gi|ket hop|set do|ghep bo|ghep combo)\b")
                || (DetectCategorySlugs(norm).Count == 0 && StylistAdvisor.DetectOccasionKey(norm) != null))
                return Tool.RecommendOutfit;
            if (ContainsAny(norm, new[] { "sale", "giam gia", "khuyen mai", "uu dai" }))
                return Tool.GetSaleProducts;
            if (StylistAdvisor.IsStyleConsultationRequest(norm, profile) &&
                DetectProductKeywords(norm).Count == 0 &&
                (DetectCategorySlugs(norm).Count == 0 || StylistAdvisor.IsColorOrAccessoryQuestion(norm) || profile.CustomerMood != "neutral"))
                return Tool.StyleConsultation;
            return Tool.SearchProducts;
        }

        private async Task<ChatResponsePayload> ExecuteToolAsync(AIChatService.Call call, string norm)
        {
            var addr = StylistAdvisor.GetAddressing(_chat.ToStylistProfile());
            switch (call.Name)
            {
                case Tool.GetCart:
                    return BuildCartLookupResponse();
                case Tool.GetMyOrders:
                    return BuildOrderLookupResponse();
                case Tool.GetStorePolicies:
                    // Published in ProductDetail.aspx and Checkout.aspx.
                    return Answer("NOVA.VN giao hàng toàn quốc trong 2–5 ngày, miễn phí vận chuyển và hỗ trợ thanh toán khi nhận hàng (COD). Đổi size trong 7 ngày, bảo hành 365 ngày." +
                        (ContainsAny(norm, new[] { "ma giam", "voucher", "coupon", "hoan tien", "doi tra" })
                            ? string.Format(" Về phần ưu đãi mã giảm giá hay hoàn tiền cụ thể, {0} chưa có thông tin xác nhận thêm ngoài chính sách trên.", addr.Self) : ""));
                case Tool.GetProductDetails:
                case Tool.CheckStock:
                    return await ProductInformationAsync(call.ProductId, call.Name == Tool.CheckStock);
                case Tool.CompareProducts:
                    return await CompareProductsAsync(norm);
                case Tool.RecommendOutfit:
                    return await RecommendOutfitAsync(norm);
                case Tool.StyleConsultation:
                    return await StyleConsultationAsync(norm);
                case Tool.GetSaleProducts:
                case Tool.SearchProducts:
                    if (!string.IsNullOrEmpty(call.Category) && DetectCategorySlugs(norm).Count == 0)
                        _chat.Category = call.Category;
                    if (call.Name == Tool.GetSaleProducts) _chat.Sale = true;
                    return await SearchProductsAsync(ContainsAny(norm, new[] { "re hon", "mem hon", "thap hon", "bot tien" }), call, norm);
                default:
                    return Answer(string.Format("{0} đang tìm loại trang phục hay phong cách nào để {1} lọc giúp?", addr.CustomerCap, addr.Self));
            }
        }

        private static bool IsPrivateMessage(string message)
        {
            string text = NormalizeVietnamese(message);
            return Regex.IsMatch(text, @"@|https?://|(?:\d[\s./-]*){8}|sk-|[a-z]{1,8}[_-]?\d{5,}|\b(mat khau|matkhau|mk|pass(word)?|pwd|otp|pin|cvv|cvc|visa|mastercard|so the|the tin dung|ngan hang|chuyen khoan|stk|so tai khoan|dia chi|cccd|sdt|dien thoai|email|ho ten|ten (toi|minh|em) la|ngay sinh)\b");
        }

        private ChatResponsePayload SummarizePreferences()
        {
            var profile = _chat.ToStylistProfile();
            var addr = StylistAdvisor.GetAddressing(profile);
            var details = new List<string>();
            if (_chat.Height.HasValue) details.Add(_chat.Height + " cm");
            if (_chat.Weight.HasValue) details.Add(_chat.Weight + " kg");
            string body = StylistAdvisor.GetBodyShapeDisplayName(_chat.BodyShape);
            if (!string.IsNullOrEmpty(body)) details.Add(body);
            string fit = StylistAdvisor.GetFitDisplayName(_chat.FitPreference);
            if (!string.IsNullOrEmpty(fit)) details.Add(fit);
            if (_chat.MinPrice.HasValue) details.Add("từ " + FormatMoney(_chat.MinPrice.Value));
            if (_chat.MaxPrice.HasValue) details.Add("tối đa " + FormatMoney(_chat.MaxPrice.Value));
            if (_chat.PreferredColor != null) details.Add("màu " + _chat.PreferredColor);
            if (_chat.Style != null) details.Add("phong cách " + _chat.Style);
            string occ = StylistAdvisor.GetOccasionDisplayName(_chat.Occasion);
            if (!string.IsNullOrEmpty(occ)) details.Add("dịp " + occ);
            if (_chat.LastInterest != null) details.Add(_chat.LastInterest);
            return Answer(details.Count == 0
                ? string.Format("{0} chưa ghi nhận tiêu chí cụ thể nào. {1} đang cần tìm đồ cho dịp nào hoặc phong cách gì?", addr.SelfCap, addr.CustomerCap)
                : string.Format("{0} đang bám theo các thông tin này để tư vấn cho {1}: {2}.", addr.SelfCap, addr.Customer, string.Join(", ", details)));
        }

        // Only send vocabulary from the shopping domain. Measurements and prices use typed fields.
        private static readonly HashSet<string> ShoppingTerms = new HashSet<string>(
            ("don hang gio cart lich su mua toi gan nhat tra cuu gia chi tiet mo ta ton kho con het bao nhieu ship giao doi tra cod chinh sach bao hanh phi van chuyen voucher khuyen mai " +
             "xin chao hi hello ban minh toi em anh chi cho giup tu van muon thich can tim kiem mua co con khong ko k " +
             "ao quan vay phu kien thun phong polo so mi khoac gio jean jeans denim kaki tay dai short ngan dui " +
             "phoi do mac gi voi nao dep hop mau den trang xanh navy xam nau do hong vang kem be tim re hon gia " +
             "tam khoang duoi tren toi da ngan sach sale giam uu dai size sz form phom dang vua rong om thoai mai gon " +
             "cao nang gay manh map beo bung vai nguc chan nho lon to can doi thap lun da sang ngam mat mua he dong nong lanh chat lieu " +
             "di lam hoc choi tiec du dam cuoi hen ho du lich bien cong so van phong gap doi tac tap gym " +
             "han quoc toi gian lich su thanh nang dong ca tinh tre trung streetwear oversize old money quiet luxury " +
             "minimalist smart casual vintage hollywood dien anh tai tu khac doi sang dung bo loc them cai thu nhat hai ba tu " +
             "nay kia tren set bo combo outfit style nen nhu the nao vi sao giai thich so sanh uu nhuoc diem " +
             "phan van kho tinh dat mac chua biet chon mau " +
             "s m l xl xxl hoodie bomber oxford linen cargo flannel boxy slim slimfit fit tui mu non giay that lung kinh vi balo messenger tote bucket beanie khan tat vo blazer cardigan gurkha sidetab jorts suede biker waffle henley trench poplin selvedge parachute duffel weekender " +
             "chris hemsworth tom holland evans cha eun woo taylor swift cristiano ronaldo blackpink bts seoul " +
             "qua tang nam nu hang kho mua thu xuan hang ngay dau tien dep hon chut nhe a").Split(' '));

        private static string ShoppingText(string message)
        {
            // Loại bỏ chuỗi tên riêng kiểu "Nguyễn Văn A" trước khi lọc từ vựng thời trang
            string stripped = Regex.Replace(message ?? string.Empty, @"\b(?:anh|chị|chi|ông|ong|bà|ba)\s+(?:[A-ZÀ-Ỵ][\p{L}\p{M}]+\s*){1,4}", " ");
            return string.Join(" ", Regex.Matches(stripped, @"[\p{L}\p{M}]+").Cast<Match>()
                .Select(m => m.Value).Where(word => ShoppingTerms.Contains(NormalizeVietnamese(word))));
        }

        private ChatResponsePayload UpdatePreferences(string norm, string currentProduct)
        {
            int? height, weight;
            ExtractBodyMetrics(norm, out height, out weight);
            _chat.Height = height ?? _chat.Height;
            _chat.Weight = weight ?? _chat.Weight;
            decimal? min, max;
            bool cheap;
            ExtractPriceFilter(norm, out min, out max, out cheap);
            var amount = Regex.Match(norm, @"\b(\d{1,4}(?:[.,]\d+)?)\s*(k|tr|trieu|ngan|nghin)\b");
            if (amount.Success && norm.Contains("ngan sach") && !norm.Contains("tu "))
            {
                min = null;
                max = ParseVndNumber(amount.Groups[1].Value, amount.Groups[2].Value);
            }
            if (!min.HasValue && !max.HasValue && amount.Success)
                max = ParseVndNumber(amount.Groups[1].Value, amount.Groups[2].Value);
            if (min.HasValue || max.HasValue || norm.Contains("bo gioi han gia"))
            {
                _chat.MinPrice = min;
                _chat.MaxPrice = max;
            }

            // Cập nhật phong cách (7 styles gồm cả Hollywood), dịp mặc (6 occasions), vóc dáng, phom và xưng hô
            var profile = _chat.ToStylistProfile();
            StylistAdvisor.UpdateProfileFromMessage(profile, norm);
            _chat.ApplyStylistProfile(profile);

            string color = DetectColorKeyword(Regex.Replace(norm.Replace("thoi trang", "").Replace("phoi kem", ""), @"\d\s*k?\s+den\s+\d", " "));
            if (norm.Contains("mau nao cung") || norm.Contains("bo loc mau")) _chat.Color = _chat.PreferredColor = null;
            else if (!string.IsNullOrEmpty(color)) _chat.Color = _chat.PreferredColor = color;

            if (ContainsAny(norm, new[] { "sale", "giam gia", "khuyen mai", "uu dai", "deal" }))
                _chat.Sale = !norm.Contains("khong can") && !norm.Contains("bo loc");
            var category = DetectCategorySlugs(norm).FirstOrDefault();
            if (norm.Contains("tat ca danh muc") || norm.StartsWith("san pham dang sale") || norm == "sale")
            {
                _chat.Category = null;
                _chat.Keywords = new string[0];
                _chat.SelectedId = null;
                _chat.SelectedName = null;
            }
            if (category != null && !ContainsAny(norm, new[] { "sale", "giam gia", "khuyen mai", "uu dai", "deal" }))
                _chat.Sale = false;
            var keywords = DetectProductKeywords(norm);
            if (Regex.IsMatch(norm, @"\b(tim|chi tiet|ton kho|con hang|gia|thong tin)\b"))
            {
                var named = GetCatalogSnapshot()
                    .OrderByDescending(p => p.ProductName.Length)
                    .FirstOrDefault(p => norm.Contains(NormalizeVietnamese(p.ProductName)));
                if (named != null)
                {
                    _chat.SelectedId = named.ProductID;
                    _chat.SelectedName = _chat.LastInterest = named.ProductName;
                    category = _chat.Category = named.Category?.Slug;
                    keywords = new List<string> { NormalizeVietnamese(named.ProductName) };
                }
            }
            if (category != null || keywords.Count > 0) _chat.Keywords = keywords.ToArray();
            if (category == null && keywords.Count > 0 && !string.IsNullOrEmpty(_chat.Category))
            {
                // Nếu khách tìm theo từ khóa cụ thể mới (VD: Cha Eun Woo, BTS, Trench...) mà không chỉ định danh mục,
                // mở lại toàn bộ danh mục để không bị kẹt bộ lọc danh mục của lượt trước.
                _chat.Category = null;
                _chat.SelectedId = null;
                _chat.SelectedName = null;
            }
            if (category != null && category != _chat.Category)
            {
                _chat.Category = category;
                _chat.SelectedId = null;
                _chat.SelectedName = null;
            }
            if (!string.IsNullOrEmpty(currentProduct) && currentProduct != _chat.PageProduct)
            {
                using (var db = new ShopDbContext())
                {
                    var page = db.Products.FirstOrDefault(p => p.IsActive && p.ProductName == currentProduct);
                    if (page != null)
                    {
                        _chat.PageProduct = page.ProductName;
                        _chat.SelectedName = _chat.LastInterest = page.ProductName;
                        _chat.SelectedId = page.ProductID;
                        _chat.Category = page.Category.Slug;
                    }
                }
            }

            _intent = category ?? (!string.IsNullOrEmpty(_chat.Occasion) ? _chat.Occasion : !string.IsNullOrEmpty(_chat.StyleKey) ? _chat.StyleKey : "consultation");
            var size = Regex.Match(norm, @"\b(?:size|co)\s*(xxl|xl|l|m|s|one size)\b");
            if (size.Success) _chat.Size = size.Groups[1].Value.ToUpperInvariant();
            else if (Regex.IsMatch(norm, @"\bsize\s+(?:x{3,}l|\d{1,3})\b"))
                return Answer(string.Format("{0} kiểm tra lại cỡ giúp {1}. Hiện NOVA.VN dùng hệ size chuẩn S, M, L, XL (và One Size với một số phụ kiện).",
                    StylistAdvisor.GetAddressing(profile).CustomerCap, StylistAdvisor.GetAddressing(profile).Self));
            if (norm.Contains("bo loc size") || norm.Contains("size nao cung")) _chat.Size = null;
            var id = Regex.Match(norm, @"(?:#|\b(?:id|ma sp|san pham so|ma san pham)\s*[:#]?)\s*(\d+)\b");
            if (id.Success && !StylistAdvisor.IsComparisonRequest(norm))
            {
                int number;
                if (!int.TryParse(id.Groups[1].Value, out number) || number <= 0)
                    return Answer("Mã sản phẩm không hợp lệ.");
                _chat.SelectedId = number;
                _chat.SelectedName = null;
            }
            var ordinal = Regex.Match(norm, @"\b(?:cai|mau|sp|san pham|chiec|ao|quan|chon)\s+(?:(?:thu|so)\s+)?(dau tien|dau|nhat|mot|hai|ba|tu|bon|[1-4])\b");
            if (ordinal.Success && !StylistAdvisor.IsComparisonRequest(norm))
            {
                string number = ordinal.Groups[1].Value;
                int index = number == "hai" || number == "2" ? 1 : number == "ba" || number == "3" ? 2 :
                    number == "tu" || number == "bon" || number == "4" ? 3 : 0;
                if (_chat.Choices.Count <= index)
                    return Answer(string.Format("{0} muốn xem mẫu nào? Gửi {1} tên mẫu hoặc chọn trong danh sách vừa gợi ý nhé.",
                        StylistAdvisor.GetAddressing(profile).CustomerCap, StylistAdvisor.GetAddressing(profile).Self));
                _chat.SelectedId = _chat.Choices[index];
            }

            if ((ordinal.Success || id.Success || (!string.IsNullOrEmpty(color) && category == null && _chat.SelectedId.HasValue)) &&
                !StylistAdvisor.IsComparisonRequest(norm))
            {
                if (DetectTool(norm, profile) == Tool.SearchProducts)
                    _intent = !string.IsNullOrEmpty(color) || size.Success ? "stock" : "details";
            }
            return null;
        }

        private static int SizeRankForChat(string size)
        {
            int index = Array.IndexOf(SizeSortOrder, size);
            return index < 0 ? 99 : index;
        }

        private ChatResponsePayload Answer(string reply, IEnumerable<Product> products = null)
        {
            return new ChatResponsePayload
            {
                reply = reply,
                products = products == null ? new List<ChatProductCard>() : BuildProductCards(products),
                suggestions = DefaultSuggestions()
            };
        }

        private static bool MatchesVariant(ProductVariant variant, string color, string size)
        {
            if (!string.IsNullOrEmpty(size) && !string.Equals(variant.SizeName, size, StringComparison.OrdinalIgnoreCase))
                return false;
            if (string.IsNullOrEmpty(color)) return true;
            var available = " " + NormalizeVietnamese(variant.ColorName) + " ";
            return available.Contains(" " + NormalizeVietnamese(color) + " ");
        }

        private async Task<ChatResponsePayload> ProductInformationAsync(int requestedId, bool checkStock)
        {
            var addr = StylistAdvisor.GetAddressing(_chat.ToStylistProfile());
            int id = requestedId > 0 ? requestedId : _chat.SelectedId ?? 0;
            if (id == 0)
            {
                if (_chat.Choices.Count > 1 && _chat.Category == null)
                    return Answer(string.Format("{0} cần kiểm tra mẫu thứ mấy trong danh sách vừa rồi?", addr.CustomerCap));
                if (_chat.Category == null && _chat.Keywords.Length == 0)
                    return Answer(string.Format("{0} gửi {1} mã sản phẩm (ví dụ #12) hoặc chọn một mẫu trong danh sách gợi ý nhé.", addr.CustomerCap, addr.Self));
                var options = await SearchProductsAsync(false, null, string.Empty);
                if (options.products.Count > 1)
                    options.reply = string.Format("{0} muốn {1} kiểm tra mẫu nào dưới đây? {0} có thể gọi theo thứ tự như “mẫu thứ hai”.", addr.CustomerCap, addr.Self);
                if (options.products.Count != 1) return options;
                id = options.products[0].id;
            }

            var product = CatalogService.GetProductWithVariants(id);
            if (product == null || product.Category == null || !product.Category.IsActive)
                return Answer(string.Format("{0} chưa tìm thấy mẫu đang bán ứng với mã này. {1} kiểm tra lại giúp {0} nhé.", addr.SelfCap, addr.Customer));

            _intent = "selection";
            _chat.SelectedId = product.ProductID;
            _chat.Category = product.Category.Slug;
            _chat.SelectedName = _chat.LastInterest = product.ProductName;
            string reply = "**" + product.ProductName + "** · " + FormatMoney(product.EffectivePrice);
            if (checkStock)
            {
                var variants = product.Variants.Where(v => MatchesVariant(v, _chat.Color, _chat.Size))
                    .OrderBy(v => v.ColorName).ThenBy(v => SizeRankForChat(v.SizeName)).ToList();
                if (variants.Count == 0)
                    reply += "\nHiện chưa có biến thể khớp đúng màu và cỡ đã chọn.";
                else
                    reply += "\n" + string.Join("\n", variants.GroupBy(v => v.ColorName).Select(group =>
                        "- " + group.Key + ": " + string.Join(", ", group.Select(v =>
                            v.SizeName + " (" + (v.StockQuantity > 0 ? "còn " + v.StockQuantity : "hết hàng") + ")"))));
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(product.Description)) reply += "\n" + product.Description;
                var colors = product.Variants.Where(v => v.StockQuantity > 0).Select(v => v.ColorName).Distinct().ToList();
                reply += colors.Count == 0 ? "\nMẫu này tạm hết hàng." : "\nMàu đang còn: " + string.Join(", ", colors) + ".";
            }
            var response = Answer(reply, new[] { product });
            response.suggestions = new List<string>
            {
                "Phối đồ với mẫu này",
                "Tư vấn size cho mẫu này",
                "Tìm mẫu giá mềm hơn"
            };
            return response;
        }

        private const string CatalogSnapshotCacheKey = "NOVA.Chat.CatalogSnapshot.v1";

        private static List<Product> GetCatalogSnapshot()
        {
            var cache = HttpRuntime.Cache;
            var cached = cache != null ? cache[CatalogSnapshotCacheKey] as List<Product> : null;
            if (cached != null) return cached;

            using (var db = new ShopDbContext())
            {
                var snapshot = db.Products.AsNoTracking().Include(p => p.Category).Include(p => p.Variants)
                    .Where(p => p.IsActive && p.Category.IsActive && p.Variants.Any(v => v.StockQuantity > 0))
                    .ToList();
                if (cache != null)
                {
                    cache.Insert(CatalogSnapshotCacheKey, snapshot, null,
                        DateTime.UtcNow.AddSeconds(15), System.Web.Caching.Cache.NoSlidingExpiration);
                }
                return snapshot;
            }
        }

        private static List<Product> AvailableProducts(string category, bool onlySale, decimal? min, decimal? max)
        {
            IEnumerable<Product> query = GetCatalogSnapshot();
            if (!string.IsNullOrEmpty(category))
                query = query.Where(p => p.Category != null && string.Equals(p.Category.Slug, category, StringComparison.OrdinalIgnoreCase));
            if (onlySale)
                query = query.Where(p => p.SalePrice.HasValue && p.SalePrice.Value > 0 && p.SalePrice.Value < p.Price);
            return query.Where(p => (!min.HasValue || p.EffectivePrice >= min.Value)
                && (!max.HasValue || p.EffectivePrice <= max.Value)).ToList();
        }

        private async Task<ChatResponsePayload> SearchProductsAsync(bool cheaper, AIChatService.Call call, string norm)
        {
            var profile = _chat.ToStylistProfile();
            var addr = StylistAdvisor.GetAddressing(profile);
            Product reference = null;
            if (cheaper)
            {
                int id = _chat.SelectedId ?? _chat.Choices.FirstOrDefault();
                reference = CatalogService.GetProductWithVariants(id);
                if (reference != null && reference.Category.IsActive)
                {
                    _chat.MaxPrice = Math.Min(_chat.MaxPrice ?? decimal.MaxValue, reference.EffectivePrice - 1);
                    _chat.MinPrice = null;
                    _chat.Category = reference.Category.Slug;
                }
            }
            var matches = AvailableProducts(_chat.Category, _chat.Sale, _chat.MinPrice, _chat.MaxPrice)
                .Where(p => _chat.Keywords.All(k => NormalizeVietnamese(p.ProductName + " " + p.Description).Contains(k))
                    && p.Variants.Any(v => v.StockQuantity > 0 && MatchesVariant(v, _chat.Color, _chat.Size)));
            var candidates = (cheaper ? matches.OrderByDescending(p => p.EffectivePrice) :
                matches.OrderByDescending(p => _chat.Sale ? p.DiscountPercent : (p.IsFeatured ? 1 : 0))
                    .ThenByDescending(p => p.CreatedAt)).Take(24).ToList();
            var selected = candidates.Take(4).ToList();
            if (!cheaper && candidates.Count > 1 && !string.IsNullOrWhiteSpace(call?.CallId))
            {
                var byId = candidates.ToDictionary(p => p.ProductID);
                var ranked = await AIChatService.RankAsync(call, candidates.Select(p => new
                {
                    id = p.ProductID, name = p.ProductName, price = p.EffectivePrice, discount = p.DiscountPercent
                }), byId.Keys.ToArray());
                if (ranked != null) selected = ranked.Select(id => byId[id]).ToList();
            }
            if (selected.Count == 0)
                return Answer(string.Format("Kho hiện chưa có mẫu còn hàng khớp toàn bộ tiêu chí này. {0} muốn đổi màu, đổi phom hay nới nhẹ tầm giá để {1} lọc lại?", addr.CustomerCap, addr.Self));

            var sb = new StringBuilder();
            if (reference != null)
            {
                sb.AppendFormat("Các mẫu dưới đây có mức giá dễ tiếp cận hơn {0} ({1}):\n", reference.ProductName, FormatMoney(reference.EffectivePrice));
            }
            else
            {
                sb.AppendFormat("{0} chọn lọc {1} mẫu {2}còn hàng phù hợp tiêu chí của {3}:\n",
                    addr.SelfCap, selected.Count, _chat.Sale ? "đang giảm giá và " : "", addr.Customer);
            }
            foreach (var p in selected.Take(3))
            {
                sb.AppendFormat("- **{0}** ({1}): {2}\n", p.ProductName, FormatMoney(p.EffectivePrice), StylistAdvisor.ExplainItemChoice(p, profile, null, null));
            }
            if (selected.Count >= 2)
                sb.AppendFormat("{0} có thể hỏi so sánh 2 mẫu hoặc nhắn chiều cao và cân nặng để {1} chốt size nhé.", addr.CustomerCap, addr.Self);

            string finalReply = await TryPolishReplyAsync(norm, profile, new
            {
                mode = "product_search",
                cheaperThan = reference?.ProductName,
                saleOnly = _chat.Sale,
                products = selected.Select(p => new
                {
                    id = p.ProductID,
                    name = p.ProductName,
                    priceVnd = p.EffectivePrice,
                    discountPercent = p.DiscountPercent,
                    reason = StylistAdvisor.ExplainItemChoice(p, profile, null, null)
                }).ToList()
            }, sb.ToString().Trim());

            var res = Answer(finalReply, selected);
            if (selected.Count >= 2)
            {
                res.suggestions = new List<string>
                {
                    "So sánh mẫu 1 và mẫu 2",
                    "Phối đồ với mẫu đầu tiên",
                    "Tư vấn size 1m72 65kg"
                };
            }
            return res;
        }

        private async Task<ChatResponsePayload> RecommendOutfitAsync(string norm)
        {
            var profile = _chat.ToStylistProfile();
            var items = AvailableProducts(null, _chat.Sale, null, null);
            var anchor = items.FirstOrDefault(p => p.ProductID == _chat.SelectedId);
            if (anchor == null && _chat.Choices.Count > 0 &&
                ContainsAny(norm, new[] { "phoi voi", "mac voi", "ket hop voi", "mau nay", "ao nay", "quan nay" }))
            {
                anchor = items.FirstOrDefault(p => p.ProductID == _chat.Choices[0]);
            }

            var eval = StylistAdvisor.BuildOutfitRecommendation(profile, items, anchor, DetectCategorySlugs(norm), norm);
            string reply = eval.Reply;
            if (profile.HeightCm.HasValue || profile.WeightKg.HasValue)
            {
                var sizeEval = StylistAdvisor.EvaluateSizeAdvice(profile, eval.Products.FirstOrDefault(), norm);
                if (!string.IsNullOrEmpty(sizeEval.RecommendedSize))
                {
                    reply += string.Format("\nVề kích cỡ, với số đo hiện tại {0} hợp khoảng **Size {1}** ({2}).",
                        StylistAdvisor.GetAddressing(profile).Customer, sizeEval.RecommendedSize, sizeEval.ConfidenceLabel);
                }
            }

            reply = await TryPolishReplyAsync(norm, profile, eval.StructuredFacts, reply);
            var response = Answer(reply, eval.Products);
            if (eval.Products != null && eval.Products.Count >= 2 && eval.TotalAmount > 0)
            {
                for (int i = 0; i < response.products.Count && i < eval.Products.Count; i++)
                {
                    string slug = eval.Products[i].Category?.Slug ?? string.Empty;
                    response.products[i].role = slug.StartsWith("ao-") ? "Áo" : slug.StartsWith("quan-") ? "Quần" : "Phụ kiện";
                }

                var titleParts = new List<string>();
                string occLabel = StylistAdvisor.GetOccasionDisplayName(profile.OccasionKey);
                string styleLabel = StylistAdvisor.GetStyleDisplayName(profile.StyleKey);
                if (!string.IsNullOrEmpty(occLabel)) titleParts.Add("Dịp " + occLabel);
                if (!string.IsNullOrEmpty(styleLabel)) titleParts.Add(styleLabel);
                string comboTitle = titleParts.Count > 0 ? "Combo · " + string.Join(" · ", titleParts) : "Combo phối đồ NOVA.VN";

                string budgetNote = string.Empty;
                if (profile.MaxPrice.HasValue)
                {
                    decimal remain = profile.MaxPrice.Value - eval.TotalAmount;
                    budgetNote = remain >= 0
                        ? string.Format("Trong ngân sách {0} (dư {1})", FormatMoney(profile.MaxPrice.Value), FormatMoney(remain))
                        : string.Format("Ngân sách tham khảo {0}", FormatMoney(profile.MaxPrice.Value));
                }

                response.combo = new ChatComboSummary
                {
                    title = comboTitle,
                    itemCount = eval.Products.Count,
                    totalText = FormatMoney(eval.TotalAmount),
                    budgetNote = budgetNote,
                    includesAccessory = eval.IncludesAccessory
                };
            }
            if (eval.Suggestions != null && eval.Suggestions.Count > 0)
                response.suggestions = eval.Suggestions;
            return response;
        }

        private object HandleAddComboToCart(List<ChatComboCartItemRequest> rawItems)
        {
            var validItems = (rawItems ?? new List<ChatComboCartItemRequest>())
                .Where(i => i != null && i.variantId > 0)
                .Take(6)
                .ToList();

            if (validItems.Count == 0)
            {
                return new
                {
                    ok = false,
                    addedCount = 0,
                    failedCount = 0,
                    message = "Vui lòng chọn màu sắc và kích cỡ cho các món trong combo trước khi thêm vào giỏ.",
                    results = new List<object>(),
                    cartCount = CartService.GetTotalQuantity(),
                    cartTotalText = FormatMoney(CartService.GetTotalAmount()),
                    cartUrl = ResolveUrl("~/Cart.aspx")
                };
            }

            // Kiểm tra tồn kho thực tế từ NovaShopDB trước khi gọi CartService cho từng món
            var variantIds = validItems.Select(i => i.variantId).Distinct().ToList();
            Dictionary<int, ProductVariant> variantMap;
            using (var db = new ShopDbContext())
            {
                variantMap = db.ProductVariants
                    .AsNoTracking()
                    .Include(v => v.Product)
                    .Where(v => variantIds.Contains(v.VariantID))
                    .ToDictionary(v => v.VariantID);
            }

            var itemResults = new List<object>();
            int addedCount = 0;
            int failedCount = 0;

            foreach (var item in validItems)
            {
                int qty = item.quantity <= 0 ? 1 : Math.Min(item.quantity, 20);
                ProductVariant variant;
                if (!variantMap.TryGetValue(item.variantId, out variant) ||
                    variant.Product == null || !variant.Product.IsActive ||
                    variant.StockQuantity <= 0)
                {
                    failedCount++;
                    itemResults.Add(new
                    {
                        variantId = item.variantId,
                        productName = variant?.Product?.ProductName ?? "Sản phẩm",
                        ok = false,
                        message = "Biến thể đã chọn hiện tạm hết hàng hoặc ngừng kinh doanh."
                    });
                    continue;
                }

                string itemMsg;
                bool itemOk = CartService.AddToCart(item.variantId, qty, out itemMsg);
                if (itemOk)
                {
                    addedCount++;
                }
                else
                {
                    failedCount++;
                }

                itemResults.Add(new
                {
                    variantId = item.variantId,
                    productName = variant.Product.ProductName,
                    color = variant.ColorName,
                    size = variant.SizeName,
                    ok = itemOk,
                    message = itemMsg
                });
            }

            if (addedCount > 0)
            {
                HttpRuntime.Cache.Remove(CatalogSnapshotCacheKey);
            }

            string summaryMessage;
            if (addedCount > 0 && failedCount == 0)
            {
                summaryMessage = string.Format("Đã thêm trọn combo ({0} món) vào giỏ hàng thành công.", addedCount);
            }
            else if (addedCount > 0)
            {
                summaryMessage = string.Format("Đã thêm {0}/{1} món vào giỏ hàng ({2} món chưa đủ tồn kho).", addedCount, validItems.Count, failedCount);
            }
            else
            {
                summaryMessage = "Chưa thêm được món nào trong combo do tồn kho không đủ. Bạn vui lòng chọn màu/size khác nhé.";
            }

            return new
            {
                ok = addedCount > 0 && failedCount == 0,
                partial = addedCount > 0 && failedCount > 0,
                addedCount,
                failedCount,
                message = summaryMessage,
                results = itemResults,
                cartCount = CartService.GetTotalQuantity(),
                cartTotalText = FormatMoney(CartService.GetTotalAmount()),
                cartUrl = ResolveUrl("~/Cart.aspx")
            };
        }

        private async Task<ChatResponsePayload> CompareProductsAsync(string norm)
        {
            var profile = _chat.ToStylistProfile();
            var allInStock = AvailableProducts(null, false, null, null);
            var targets = ResolveProductsForComparison(norm, allInStock);
            var eval = StylistAdvisor.BuildComparison(profile, targets);
            string reply = await TryPolishReplyAsync(norm, profile, eval.StructuredFacts, eval.Reply);
            var response = Answer(reply, eval.Products);
            if (eval.Rows != null && eval.Rows.Count >= 2)
            {
                response.comparison = eval.Rows.Select(r => new ChatComparisonItem
                {
                    id = r.Id,
                    name = r.Name,
                    priceText = r.PriceText,
                    pros = r.Pros,
                    cons = r.Cons,
                    bestFor = r.BestFor,
                    productUrl = ResolveUrl("~/ProductDetail.aspx?id=" + r.Id)
                }).ToList();
            }
            if (eval.Suggestions != null && eval.Suggestions.Count > 0)
                response.suggestions = eval.Suggestions;
            return response;
        }

        private List<Product> ResolveProductsForComparison(string norm, List<Product> allInStock)
        {
            var result = new List<Product>();
            var byId = allInStock.ToDictionary(p => p.ProductID);

            // 1. Theo mã sản phẩm (#1, #2...)
            foreach (Match m in Regex.Matches(norm, @"(?:#|\b(?:id|ma sp|sp)\s*[:#]?)\s*(\d+)\b"))
            {
                int pid;
                if (int.TryParse(m.Groups[1].Value, out pid) && byId.ContainsKey(pid) && result.All(p => p.ProductID != pid))
                    result.Add(byId[pid]);
            }

            // 2. Theo thứ tự trong danh sách vừa gợi ý (mẫu 1 và mẫu 2...)
            foreach (Match m in Regex.Matches(norm, @"\b(?:cai|mau|sp|san pham|so|thu)?\s*(dau tien|nhat|mot|hai|ba|tu|bon|[1-4])\b"))
            {
                string tok = m.Groups[1].Value;
                int idx = tok == "hai" || tok == "2" ? 1 : tok == "ba" || tok == "3" ? 2 :
                    tok == "tu" || tok == "bon" || tok == "4" ? 3 : 0;
                if (_chat.Choices.Count > idx)
                {
                    int pid = _chat.Choices[idx];
                    if (byId.ContainsKey(pid) && result.All(p => p.ProductID != pid))
                        result.Add(byId[pid]);
                }
            }

            // 3. Theo từ khóa sản phẩm cụ thể xuất hiện trong câu (VD: "so sánh sơ mi oxford và sơ mi linen")
            if (result.Count < 2)
            {
                var slugs = DetectCategorySlugs(norm);
                var kwList = DetectProductKeywords(norm);
                var pool = slugs.Count > 0
                    ? allInStock.Where(p => slugs.Contains(p.Category.Slug)).ToList()
                    : allInStock;

                foreach (var kw in kwList)
                {
                    var match = pool.FirstOrDefault(p =>
                        NormalizeVietnamese(p.ProductName + " " + p.Description).Contains(kw) &&
                        result.All(x => x.ProductID != p.ProductID));
                    if (match != null) result.Add(match);
                    if (result.Count >= 3) break;
                }

                // Nếu chỉ nêu 1 danh mục (VD: "so sánh 2 mẫu quần tây")
                if (result.Count < 2 && slugs.Count > 0)
                {
                    foreach (var p in pool.OrderByDescending(x => x.IsFeatured ? 1 : 0).ThenBy(x => x.EffectivePrice))
                    {
                        if (result.All(x => x.ProductID != p.ProductID))
                            result.Add(p);
                        if (result.Count >= 2) break;
                    }
                }
            }

            // 4. Fallback: lấy 2-3 mẫu trong danh sách gần nhất
            if (result.Count < 2 && _chat.Choices.Count >= 2)
            {
                foreach (int pid in _chat.Choices.Take(3))
                {
                    if (byId.ContainsKey(pid) && result.All(p => p.ProductID != pid))
                        result.Add(byId[pid]);
                }
            }

            return result.Take(3).ToList();
        }

        private async Task<ChatResponsePayload> StyleConsultationAsync(string norm)
        {
            var profile = _chat.ToStylistProfile();
            var items = AvailableProducts(null, _chat.Sale, null, null);
            var eval = StylistAdvisor.BuildConsultation(profile, items, norm);
            string reply = await TryPolishReplyAsync(norm, profile, eval.StructuredFacts, eval.Reply);
            var response = Answer(reply, eval.Products);
            if (eval.Suggestions != null && eval.Suggestions.Count > 0)
                response.suggestions = eval.Suggestions;
            return response;
        }

        private async Task<string> TryPolishReplyAsync(string norm, StylistAdvisor.StylistProfile profile, object groundedFacts, string fallbackReply, bool useRawRequestText = false)
        {
            if (Request.HttpMethod != "POST" || !AIChatService.IsConfigured || groundedFacts == null)
                return fallbackReply;

            var profileContext = new
            {
                customerPronoun = profile.CustomerPronoun,
                selfPronoun = profile.SelfPronoun,
                hasGreeted = profile.HasGreeted,
                turnCount = profile.TurnCount,
                mood = profile.CustomerMood,
                heightCm = profile.HeightCm,
                weightKg = profile.WeightKg,
                bodyShape = StylistAdvisor.GetBodyShapeDisplayName(profile.BodyShape),
                fitPreference = StylistAdvisor.GetFitDisplayName(profile.FitPreference),
                style = StylistAdvisor.GetStyleDisplayName(profile.StyleKey),
                occasion = StylistAdvisor.GetOccasionDisplayName(profile.OccasionKey),
                preferredColor = profile.PreferredColor,
                skinTone = profile.SkinTone,
                minVnd = profile.MinPrice,
                maxVnd = profile.MaxPrice
            };

            var recentTurns = _chat.Turns.Where(t => t.intent != null).Skip(Math.Max(0, _chat.Turns.Count - 3)).Select(t => new
            {
                t.intent,
                request = ShoppingText(t.message)
            }).ToList();

            string requestPayloadText = useRawRequestText ? SafeGeneralText(norm) : ShoppingText(norm);

            if (_isStreamRequest && _streamedResponse)
            {
                var serializer = new JavaScriptSerializer();
                WriteSseEvent("status", new { text = "Stylist đang hoàn thiện gợi ý..." }, serializer);
                string streamed = await AIChatService.StreamStylistReplyAsync(
                    requestPayloadText,
                    profileContext,
                    groundedFacts,
                    recentTurns,
                    delta =>
                    {
                        _streamEmittedDelta = true;
                        WriteSseEvent("delta", new { text = delta }, serializer);
                    },
                    Response.ClientDisconnectedToken);
                return string.IsNullOrWhiteSpace(streamed) ? fallbackReply : streamed;
            }

            string polished = await AIChatService.ComposeStylistReplyAsync(requestPayloadText, profileContext, groundedFacts, recentTurns);
            return string.IsNullOrWhiteSpace(polished) ? fallbackReply : polished;
        }

        private async Task<AIChatService.Call> ChooseTool(string message)
        {
            var preferences = new
            {
                heightCm = _chat.Height, weightKg = _chat.Weight, bodyShape = _chat.BodyShape, fitPreference = _chat.FitPreference,
                minVnd = _chat.MinPrice, maxVnd = _chat.MaxPrice,
                size = _chat.Size, color = _chat.Color, preferredColor = _chat.PreferredColor, lastInterest = _chat.LastInterest,
                style = _chat.Style, occasion = _chat.Occasion, mood = _chat.CustomerMood,
                category = _chat.Category, sale = _chat.Sale, keywords = _chat.Keywords, selectedId = _chat.SelectedId, choices = _chat.Choices
            };
            // Never replay raw transcripts, account details or order/cart answers to the provider.
            var turns = _chat.Turns.Where(t => t.intent != null).Select(t => new
            {
                t.intent, request = ShoppingText(t.message), products = t.response.products?.Select(p => p.id)
            });
            var ids = _chat.Choices.ToList();
            if (_chat.SelectedId.HasValue) ids.Add(_chat.SelectedId.Value);
            return await AIChatService.ChooseToolAsync(ShoppingText(message), preferences, turns,
                CatalogService.GetActiveCategories().Select(c => c.Slug), ids);
        }

        private ChatResponsePayload BuildOrderLookupResponse()
        {
            var addr = StylistAdvisor.GetAddressing(_chat.ToStylistProfile());
            var user = AuthService.GetCurrentUser();
            if (user == null)
            {
                return new ChatResponsePayload
                {
                    reply = string.Format("{0} chưa đăng nhập tài khoản NOVA.VN. Sau khi đăng nhập, {1} có thể tra ngay trạng thái đơn hàng gần nhất cho {2}.", addr.CustomerCap, addr.Self, addr.Customer),
                    products = new List<ChatProductCard>(),
                    actionLink = new ChatActionLink
                    {
                        label = "Đăng nhập kiểm tra đơn hàng",
                        url = ResolveUrl("~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode("~/MyOrders.aspx"))
                    },
                    suggestions = DefaultSuggestions()
                };
            }

            var orders = OrderService.GetOrdersByUser(user.UserID) ?? new List<Order>();
            if (orders.Count == 0)
            {
                return new ChatResponsePayload
                {
                    reply = string.Format("Tài khoản {0} hiện chưa có đơn hàng nào. Nếu {1} đang cần gợi ý phối đồ hoặc xem các mẫu bán chạy, {2} có thể lọc nhanh giúp {1}.", user.FullName, addr.Customer, addr.Self),
                    products = SuggestedCards(true),
                    actionLink = new ChatActionLink
                    {
                        label = "Mở trang Tài khoản",
                        url = ResolveUrl("~/MyOrders.aspx")
                    },
                    suggestions = DefaultSuggestions()
                };
            }

            var latest = orders[0];
            string reply = string.Format(
                VietnameseCulture,
                "Tài khoản {0} hiện có {1:N0} đơn hàng. Đơn gần nhất là #{2} đặt ngày {3} — trạng thái: {4}, tổng thanh toán {5}. {6} có thể mở trang Đơn hàng bên dưới để xem chi tiết hoặc hủy đơn nếu đang chờ xử lý.",
                user.FullName,
                orders.Count,
                latest.OrderID,
                latest.OrderDate.ToString("dd/MM/yyyy HH:mm", VietnameseCulture),
                latest.StatusVietnamese,
                FormatMoney(latest.TotalAmount),
                addr.CustomerCap);

            return new ChatResponsePayload
            {
                reply = reply,
                products = new List<ChatProductCard>(),
                actionLink = new ChatActionLink
                {
                    label = "Xem chi tiết đơn hàng của tôi",
                    url = ResolveUrl("~/MyOrders.aspx")
                },
                suggestions = new List<string>
                {
                    "Giỏ hàng của tôi đang có gì?",
                    "Phối đồ đi làm phong cách Smart Casual",
                    "Chính sách đổi size & giao hàng"
                }
            };
        }

        private ChatResponsePayload BuildCartLookupResponse()
        {
            var addr = StylistAdvisor.GetAddressing(_chat.ToStylistProfile());
            var cart = CartService.GetCart();
            int totalQty = CartService.GetTotalQuantity();

            if (cart == null || cart.Count == 0 || totalQty <= 0)
            {
                return new ChatResponsePayload
                {
                    reply = string.Format("Giỏ hàng của {0} hiện đang trống. {1} muốn {2} gợi ý set đồ theo dịp hay chọn vài mẫu cơ bản dễ mặc để tham khảo trước?", addr.Customer, addr.CustomerCap, addr.Self),
                    products = SuggestedCards(true),
                    actionLink = new ChatActionLink
                    {
                        label = "Khám phá sản phẩm",
                        url = ResolveUrl("~/Products.aspx")
                    },
                    suggestions = DefaultSuggestions()
                };
            }

            var ids = cart.Select(i => i.ProductID).Distinct().ToList();
            List<Product> products;
            using (var db = new ShopDbContext())
            {
                products = db.Products.AsNoTracking().Include(p => p.Category).Include(p => p.Variants)
                    .Where(p => ids.Contains(p.ProductID) && p.IsActive && p.Category.IsActive).ToList();
            }
            var byId = products.ToDictionary(p => p.ProductID);
            var items = cart.Where(i => byId.ContainsKey(i.ProductID)).ToList();
            decimal totalAmount = items.Sum(i => i.Quantity * byId[i.ProductID].EffectivePrice);
            string reply = string.Format(
                VietnameseCulture,
                "Giỏ hàng của {0} hiện có {1:N0} sản phẩm ({2:N0} dòng hàng), tổng tạm tính {3}.",
                addr.Customer,
                totalQty,
                cart.Count,
                FormatMoney(totalAmount));
            if (items.Count != cart.Count)
                reply = string.Format("Một số mẫu trong giỏ hiện đã ngừng bán. {0} nên mở giỏ hàng để rà lại trước khi xác nhận đơn.", addr.CustomerCap);
            reply += "\n" + string.Join("\n", items.Select(i => "- " + byId[i.ProductID].ProductName + " · " + i.ColorName + " / " + i.SizeName + " × " + i.Quantity));

            return new ChatResponsePayload
            {
                reply = reply,
                products = BuildProductCards(products.Take(4)),
                actionLink = new ChatActionLink
                {
                    label = "Mở giỏ hàng",
                    url = ResolveUrl("~/Cart.aspx")
                },
                suggestions = new List<string>
                {
                    "Gợi ý phụ kiện phối kèm",
                    "Tư vấn chọn size 1m72 65kg",
                    "Chính sách giao hàng & đổi size"
                }
            };
        }

        private async Task<ChatResponsePayload> BuildSizeAdviceResponseAsync(string norm)
        {
            var profile = _chat.ToStylistProfile();
            Product selectedProduct = _chat.SelectedId.HasValue
                ? CatalogService.GetProductWithVariants(_chat.SelectedId.Value)
                : null;

            var eval = StylistAdvisor.EvaluateSizeAdvice(profile, selectedProduct, norm);
            string reply = await TryPolishReplyAsync(norm, profile, eval.StructuredFacts, eval.Reply);

            var cards = !string.IsNullOrEmpty(eval.RecommendedSize)
                ? SuggestedCards(_chat.Sale, _chat.Category, eval.RecommendedSize)
                : new List<ChatProductCard>();

            if (selectedProduct != null && cards.All(c => c.id != selectedProduct.ProductID))
            {
                cards.InsertRange(0, BuildProductCards(new[] { selectedProduct }));
                cards = cards.Take(4).ToList();
            }

            return new ChatResponsePayload
            {
                reply = reply,
                products = cards,
                actionLink = cards.Count > 0 ? new ChatActionLink
                {
                    label = "Xem thêm sản phẩm NOVA.VN",
                    url = ResolveUrl("~/Products.aspx")
                } : null,
                suggestions = eval.Suggestions ?? DefaultSuggestions()
            };
        }

        private List<ChatProductCard> SuggestedCards(bool sale, string category = null, string size = null)
        {
            var products = AvailableProducts(category, sale, size == null ? null : _chat.MinPrice,
                size == null ? null : _chat.MaxPrice)
                .Where(p => size == null || p.Variants.Any(v => v.StockQuantity > 0 && MatchesVariant(v, _chat.Color, size)))
                .OrderByDescending(p => sale ? p.DiscountPercent : (p.IsFeatured ? 1 : 0))
                .ThenByDescending(p => p.CreatedAt).Take(size == null ? 3 : 4);
            return BuildProductCards(products);
        }

        private List<ChatProductCard> BuildProductCards(IEnumerable<Product> matched)
        {
            var cards = new List<ChatProductCard>();
            foreach (var p in matched)
            {
                var allVariants = (p.Variants ?? new List<ProductVariant>())
                    .Where(v => !string.IsNullOrWhiteSpace(v.ColorName) && !string.IsNullOrWhiteSpace(v.SizeName))
                    .OrderBy(v => v.ColorName)
                    .ThenBy(v => SizeRankForChat(v.SizeName.Trim().ToUpperInvariant()))
                    .Select(v => new ChatProductVariantOption
                    {
                        variantId = v.VariantID,
                        color = v.ColorName.Trim(),
                        size = v.SizeName.Trim().ToUpperInvariant(),
                        stock = v.StockQuantity
                    })
                    .ToList();

                var sizesInStock = allVariants
                    .Where(v => v.stock > 0)
                    .Select(v => v.size)
                    .Distinct()
                    .OrderBy(SizeRankForChat)
                    .ToList();

                cards.Add(new ChatProductCard
                {
                    id = p.ProductID,
                    name = p.ProductName ?? "Sản phẩm NOVA.VN",
                    category = p.Category != null ? (p.Category.CategoryName ?? string.Empty) : string.Empty,
                    imageUrl = CatalogService.ResolveImageUrl(p.Thumbnail, ResolveUrl),
                    priceText = FormatMoney(p.EffectivePrice),
                    originalPriceText = p.HasSale ? FormatMoney(p.Price) : string.Empty,
                    discountPercent = p.HasSale ? p.DiscountPercent : 0,
                    availableSizes = sizesInStock.Count > 0 ? string.Join(", ", sizesInStock) : "Tạm hết hàng",
                    productUrl = ResolveUrl("~/ProductDetail.aspx?id=" + p.ProductID),
                    variants = allVariants
                });
            }

            return cards;
        }

        private static void ExtractBodyMetrics(string norm, out int? heightCm, out int? weightKg)
        {
            heightCm = null;
            weightKg = null;

            // VD: 1m72, 1m7, 1.72m
            var mHeight = Regex.Match(norm, @"\b1\s*(?:m|[.,])\s*(\d{1,2})\s*(?:m)?\b");
            if (mHeight.Success)
            {
                string decimals = mHeight.Groups[1].Value;
                if (decimals.Length == 1) decimals += "0";
                int cmPart;
                if (int.TryParse(decimals, out cmPart) && cmPart >= 30 && cmPart <= 99)
                {
                    heightCm = 100 + cmPart;
                }
            }
            else
            {
                var cmMatch = Regex.Match(norm, @"\b(1[4-9]\d|20\d)\s*cm\b");
                if (cmMatch.Success)
                {
                    int cmVal;
                    if (int.TryParse(cmMatch.Groups[1].Value, out cmVal))
                    {
                        heightCm = cmVal;
                    }
                }
            }

            var wMatch = Regex.Match(norm, @"\b(\d{2,3})\s*(?:kg|ky|ki|can)\b");
            if (wMatch.Success)
            {
                int kgVal;
                if (int.TryParse(wMatch.Groups[1].Value, out kgVal) && kgVal >= 35 && kgVal <= 150)
                {
                    weightKg = kgVal;
                }
            }
        }

        private static void ExtractPriceFilter(string norm, out decimal? minPrice, out decimal? maxPrice, out bool sortCheap)
        {
            minPrice = null;
            maxPrice = null;
            sortCheap = ContainsAny(norm, new[] { "gia re", "re nhat", "tiet kiem", "binh dan", "gia thap" });

            var rangeMatch = Regex.Match(norm, @"\b(\d+(?:[.,]\d+)?)\s*(k|nghin|ngan|tr|trieu)?\s*(?:-|den|toi)\s*(\d+(?:[.,]\d+)?)\s*(k|nghin|ngan|tr|trieu)\b");
            if (rangeMatch.Success)
            {
                string unit2 = rangeMatch.Groups[4].Value;
                string unit1 = string.IsNullOrEmpty(rangeMatch.Groups[2].Value) ? unit2 : rangeMatch.Groups[2].Value;
                decimal v1 = ParseVndNumber(rangeMatch.Groups[1].Value, unit1);
                decimal v2 = ParseVndNumber(rangeMatch.Groups[3].Value, unit2);
                if (v1 > 0 && v2 > 0)
                {
                    minPrice = Math.Min(v1, v2);
                    maxPrice = Math.Max(v1, v2);
                    return;
                }
            }

            var maxMatch = Regex.Match(norm, @"\b(?:duoi|toi da|khong qua|nho hon|it hon|<=|<)\s*(\d+(?:[.,]\d+)?)\s*(k|nghin|ngan|tr|trieu|d|vnd)?\b");
            if (maxMatch.Success)
            {
                decimal val = ParseVndNumber(maxMatch.Groups[1].Value, maxMatch.Groups[2].Value);
                if (val >= 10000m)
                {
                    maxPrice = val;
                }
            }

            var minMatch = Regex.Match(norm, @"\b(?:tren|tu|lon hon|>=|>)\s*(\d+(?:[.,]\d+)?)\s*(k|nghin|ngan|tr|trieu|d|vnd)?\b");
            if (minMatch.Success)
            {
                decimal val = ParseVndNumber(minMatch.Groups[1].Value, minMatch.Groups[2].Value);
                if (val >= 10000m)
                {
                    minPrice = val;
                }
            }

            if (!minPrice.HasValue && !maxPrice.HasValue)
            {
                var aroundMatch = Regex.Match(norm, @"\b(?:tam|khoang|ngan sach)\s*(\d+(?:[.,]\d+)?)\s*(k|nghin|ngan|tr|trieu)\b");
                if (aroundMatch.Success)
                {
                    decimal center = ParseVndNumber(aroundMatch.Groups[1].Value, aroundMatch.Groups[2].Value);
                    if (center >= 50000m)
                    {
                        minPrice = Math.Max(0m, center * 0.75m);
                        maxPrice = center * 1.25m;
                    }
                }
            }
        }

        private static decimal ParseVndNumber(string rawNum, string unit)
        {
            decimal num;
            if (!decimal.TryParse((rawNum ?? string.Empty).Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out num) || num <= 0)
            {
                return 0m;
            }

            string u = (unit ?? string.Empty).Trim().ToLowerInvariant();
            if (u == "k" || u == "nghin" || u == "ngan") return num * 1000m;
            if (u == "tr" || u == "trieu") return num * 1000000m;
            if (num < 1000m) return num * 1000m;
            return num;
        }

        private static List<string> DetectCategorySlugs(string norm)
        {
            var slugs = new List<string>();
            if (ContainsAny(norm, new[] { "ao thun", "tshirt", "t-shirt", "polo", "co tron", "boxy", "jersey", "raglan", "henley", "waffle" })) slugs.Add("ao-thun");
            if (ContainsAny(norm, new[] { "so mi", "oxford", "flannel", "cuban", "linen", "bamboo", "seersucker", "chambray", "overshirt", "poplin" })) slugs.Add("ao-so-mi");
            if (ContainsAny(norm, new[] { "ao khoac", "khoac", "hoodie", "bomber", "parka", "ao gio", "varsity", "blazer", "cardigan", "biker", "harrington", "trucker", "trench" })) slugs.Add("ao-khoac");
            if (ContainsAny(norm, new[] { "quan jean", "jeans", "jean", "denim", "selvedge" })) slugs.Add("quan-jeans");
            if (ContainsAny(norm, new[] { "quan dai", "cargo", "jogger", "tui hop", "parachute" })) slugs.Add("quan-dai");
            if (ContainsAny(norm, new[] { "quan tay", "quan au", "sidetab", "gurkha" })) slugs.Add("quan-tay");
            if (ContainsAny(norm, new[] { "quan short", "short", "sooc", "quan dui", "jorts" })) slugs.Add("quan-short");
            if (Regex.IsMatch(norm, @"\b(phu kien|non|mu|bucket|beanie|tui(?! hop)|balo|vi|that lung|kinh|khan|tat|vo|duffel|weekender)\b")) slugs.Add("phu-kien");
            return slugs.Distinct().ToList();
        }

        private static List<string> DetectProductKeywords(string norm)
        {
            var terms = new List<string>();
            string[] specificTokens =
            {
                "polo", "cooltouch", "oversize", "boxy", "oxford", "flannel", "caro", "linen", "cuban", "bamboo", "seersucker", "chambray", "overshirt", "henley", "waffle", "poplin",
                "hoodie", "bomber", "parka", "blazer", "cardigan", "harrington", "biker", "suede", "trucker", "trench", "gile", "slimfit", "ong suong", "straight", "baggy", "selvedge", "cargo", "parachute", "jogger",
                "sidetab", "gurkha", "smart", "kaki", "airflow", "jorts", "bucket", "beanie", "canvas", "tui deo", "messenger", "tote", "balo", "that lung", "vi da", "kinh", "khan", "jersey", "raglan", "varsity", "graphic", "duffel", "weekender",
                "hemsworth", "holland", "evans", "eun woo", "taylor swift", "ronaldo", "blackpink", "bts"
            };

            foreach (var token in specificTokens)
            {
                if (norm.Contains(token))
                {
                    terms.Add(token);
                }
            }

            return terms;
        }

        private static string DetectColorKeyword(string norm)
        {
            if (Regex.IsMatch(norm, @"\b(mau\s+)?den\b")) return "Đen";
            if (Regex.IsMatch(norm, @"\b(mau\s+)?trang\b")) return "Trắng";
            if (Regex.IsMatch(norm, @"\b(mau\s+)?kem\b")) return "Kem";
            if (Regex.IsMatch(norm, @"\b(mau\s+)?be\b") || norm.Contains("be cat")) return "Be";
            if (norm.Contains("mau tim")) return "tím";
            if (norm.Contains("mau do")) return "đỏ";
            var other = Regex.Match(norm, @"\b(xanh navy|navy|xanh|xam|nau|hong|vang)\b");
            if (other.Success) return other.Value;
            return string.Empty;
        }

        private static bool IsSimpleGreeting(string norm)
        {
            string[] greetings = { "xin chao", "chao", "hello", "hi", "alo", "hey", "chao shop", "chao ban" };
            return greetings.Any(g => norm == g || norm.StartsWith(g + " ") && norm.Length <= 18);
        }

        private static bool ContainsAny(string source, string[] phrases)
        {
            if (string.IsNullOrEmpty(source) || phrases == null) return false;
            foreach (var phrase in phrases)
            {
                if (source.Contains(phrase)) return true;
            }
            return false;
        }

        private static string NormalizeVietnamese(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            string decomposed = input.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(decomposed.Length);
            foreach (char ch in decomposed)
            {
                if (ch == 'đ')
                {
                    sb.Append('d');
                    continue;
                }
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(ch);
                }
            }

            return Regex.Replace(sb.ToString().Normalize(NormalizationForm.FormC), @"\s+", " ").Trim();
        }

        private static List<string> DefaultSuggestions()
        {
            return new List<string>
            {
                "Phối đồ đi làm phong cách Old Money",
                "Tư vấn size 1m72 65kg mặc hơi rộng",
                "Combo hẹn hò dưới 1 triệu",
                "Gợi ý phong cách Hollywood"
            };
        }

        private static string FormatMoney(decimal amount)
        {
            return amount.ToString("N0", VietnameseCulture) + "₫";
        }

        private void BindRandomHeroSlides()
        {
            List<Product> heroProducts = new List<Product>();
            try
            {
                using (var db = new ShopDbContext())
                {
                    var candidates = db.Products
                                       .Include(p => p.Category)
                                       .Where(p => p.IsActive && p.Thumbnail != null && p.Thumbnail != "")
                                       .ToList();

                    heroProducts = candidates
                        .OrderBy(p => Guid.NewGuid())
                        .Take(8)
                        .ToList();
                }
            }
            catch
            {
                heroProducts = new List<Product>();
            }

            bool hasSlides = heroProducts.Count > 0;
            pnlHeroFallback.Visible = !hasSlides;
            rptHeroSlides.Visible = hasSlides;
            if (hasSlides)
            {
                rptHeroSlides.DataSource = heroProducts;
                rptHeroSlides.DataBind();
            }
        }

        private string ResolveBannerCategoryUrl(List<Category> categories, string[] targetSlugs, string[] targetNames, string fallbackKeyword)
        {
            if (categories != null && categories.Count > 0)
            {
                var matched = categories.FirstOrDefault(c =>
                    (!string.IsNullOrWhiteSpace(c.Slug) && targetSlugs.Any(s => string.Equals(c.Slug.Trim(), s, StringComparison.OrdinalIgnoreCase))) ||
                    (!string.IsNullOrWhiteSpace(c.CategoryName) && targetNames.Any(n => string.Equals(c.CategoryName.Trim(), n, StringComparison.OrdinalIgnoreCase))));

                if (matched != null)
                {
                    return ResolveUrl("~/Products.aspx?cat=" + matched.CategoryID);
                }
            }

            return ResolveUrl("~/Products.aspx?kw=" + HttpUtility.UrlEncode(fallbackKeyword));
        }

        protected string ResolveProductImage(object rawUrl)
        {
            return CatalogService.ResolveImageUrl(Convert.ToString(rawUrl), ResolveUrl);
        }
    }
}
