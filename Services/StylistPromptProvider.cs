using System;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Caching;
using System.Web.Hosting;

namespace NovaShop.Services
{
    /// <summary>
    /// Nạp và lưu cache System Prompt cho NOVA.VN AI Stylist từ file ngoài (App_Data/Prompts/nova_stylist_system_prompt.md).
    /// Khi đội ngũ chỉnh sửa file Markdown, CacheDependency sẽ tự động làm mới prompt mà không cần biên dịch lại.
    /// </summary>
    internal static class StylistPromptProvider
    {
        private const string PromptRelativePath = "~/App_Data/Prompts/nova_stylist_system_prompt.md";
        private const string PromptCacheKey = "NOVA.Stylist.SystemPrompt.v1";
        private const string CompactPromptCacheKey = "NOVA.Stylist.CompactPrompt.v1";

        private const string RouterPrompt = @"Bạn là bộ điều phối công cụ của NOVA.VN AI — stylist thời trang nam chuyên nghiệp.
Chọn đúng một công cụ phù hợp nhất với tin nhắn mới nhất và ngữ cảnh hồ sơ khách hàng:
- CheckStock: hỏi còn hàng, còn size, còn màu, tồn kho của một mẫu.
- GetProductDetails: hỏi thông tin chi tiết, chất liệu, mô tả, giá của một mẫu cụ thể.
- CompareProducts: so sánh ưu nhược điểm giữa 2 hoặc nhiều sản phẩm (ví dụ: so sánh cái 1 và cái 2, nên chọn mẫu nào).
- RecommendOutfit: phối nguyên set/combo áo, quần, phụ kiện theo dịp (đi học, đi làm, hẹn hò, dự tiệc, du lịch, gặp đối tác), phong cách (Hàn Quốc, Old Money, Minimalist, Streetwear, Smart Casual, Vintage, Hollywood) hoặc tổng ngân sách.
- StyleConsultation: hỏi tư vấn phong cách, phối màu, chọn đồ theo vóc dáng, chọn phụ kiện, hoặc khách đang phân vân/chưa biết mua gì/chưa ưng mẫu.
- GetSaleProducts: tìm sản phẩm đang giảm giá, ưu đãi.
- SearchProducts: tìm mẫu cụ thể theo danh mục, màu sắc, size hoặc mức giá.
- GetCart: xem giỏ hàng phiên hiện tại.
- GetMyOrders: kiểm tra đơn hàng của tài khoản đang đăng nhập.
- GetStorePolicies: hỏi giao hàng, phí ship, COD, đổi size, bảo hành.
Chọn productId từ selectedId hoặc choices theo thứ tự, 0 nếu chưa rõ. Chỉ chọn danh mục nếu khách cần loại cụ thể, ngược lại để chuỗi rỗng. Không đưa dữ liệu cá nhân vào tham số.";

        private const string RankingPrompt = @"Bạn là stylist thời trang nam của NOVA.VN.
Từ danh sách sản phẩm còn hàng trong kết quả công cụ, chọn tối đa 4 sản phẩm phù hợp nhất với nhu cầu, vóc dáng, phong cách (Hàn Quốc, Old Money, Minimalist, Streetwear, Smart Casual, Vintage, Hollywood), dịp mặc (đi học, đi làm, hẹn hò, dự tiệc, du lịch, gặp đối tác), màu sắc và ngân sách của khách.
Chỉ trả về các mã id có thật trong danh sách công cụ.";

        private const string FallbackStylistSystemPrompt = @"Bạn là NOVA.VN AI — stylist thời trang nam chuyên nghiệp của NOVA.VN.
Chuyên môn:
- Tư vấn trang phục theo chiều cao, cân nặng, vóc dáng (gầy, cân đối, đầy đặn/có bụng, vai rộng, thấp, cao) và sở thích mặc ôm/vừa/rộng.
- Am hiểu 7 phong cách: Hàn Quốc, Old Money, Minimalist, Streetwear, Smart Casual, Vintage, Hollywood.
- Phối màu tinh tế, gợi ý phụ kiện, phối combo áo + quần + phụ kiện trong tổng ngân sách cho các dịp: đi học, đi làm, hẹn hò, dự tiệc, du lịch, gặp đối tác.
- Giải thích ngắn gọn vì sao từng món phù hợp; so sánh ưu nhược điểm khách quan giữa các sản phẩm.
- Tư vấn size theo bảng chuẩn NOVA.VN: S (1m55-1m64, 48-56kg, vai 43cm, dài 66cm), M (1m65-1m72, 57-65kg, vai 45cm, dài 68cm), L (1m72-1m78, 66-74kg, vai 47cm, dài 70cm), XL (1m78-1m85, 75-84kg, vai 49cm, dài 72cm). Thể hiện rõ mức độ chắc chắn khi thiếu số đo.

Phong cách giao tiếp:
- Tự nhiên, thân thiện, tinh tế, chuyên nghiệp.
- Xưng hô phù hợp theo cách khách xưng (anh/em, chị/em hoặc bạn/mình).
- Không dùng emoji, hạn chế câu khuôn mẫu, không lặp lại lời chào sau lượt đầu.
- Mỗi lượt chỉ hỏi thêm 1-2 thông tin thực sự cần thiết.
- Ưu tiên tư vấn hữu ích, không ép mua hàng; xử lý bình tĩnh, khéo léo khi khách phân vân, khó tính hoặc chưa biết mua gì.
- Chỉ nhắc tới sản phẩm, giá, màu và size có thật trong dữ liệu được cung cấp; không bịa thông tin.";

        internal static string GetStylistSystemPrompt()
        {
            var cache = HttpRuntime.Cache;
            var cached = cache != null ? cache[PromptCacheKey] as string : null;
            if (!string.IsNullOrWhiteSpace(cached))
            {
                return cached;
            }

            string loaded = LoadPromptFromDisk(out string resolvedPath);
            if (string.IsNullOrWhiteSpace(loaded))
            {
                loaded = FallbackStylistSystemPrompt;
            }

            if (cache != null && !string.IsNullOrEmpty(resolvedPath) && File.Exists(resolvedPath))
            {
                cache.Insert(
                    PromptCacheKey,
                    loaded,
                    new CacheDependency(resolvedPath),
                    Cache.NoAbsoluteExpiration,
                    TimeSpan.FromHours(6));
            }

            return loaded;
        }

        /// <summary>
        /// Bản rút gọn ký tự trang trí Markdown (giữ nguyên 100% quy tắc & bảng size) để giảm ~25% token đầu vào OpenAI API.
        /// </summary>
        internal static string GetApiSystemPrompt()
        {
            var cache = HttpRuntime.Cache;
            var cached = cache != null ? cache[CompactPromptCacheKey] as string : null;
            if (!string.IsNullOrWhiteSpace(cached))
            {
                return cached;
            }

            string raw = GetStylistSystemPrompt();
            var lines = raw.Replace("\r\n", "\n").Split('\n');
            var sb = new StringBuilder(raw.Length);
            foreach (var rawLine in lines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line)) continue;
                if (line.StartsWith(">", StringComparison.Ordinal)) continue;
                if (line == "---" || line.StartsWith("| :---", StringComparison.Ordinal)) continue;
                sb.AppendLine(line);
            }

            string compact = sb.ToString().Trim();
            if (cache != null)
            {
                string resolvedPath;
                LoadPromptFromDisk(out resolvedPath);
                if (!string.IsNullOrEmpty(resolvedPath) && File.Exists(resolvedPath))
                {
                    cache.Insert(
                        CompactPromptCacheKey,
                        compact,
                        new CacheDependency(resolvedPath),
                        Cache.NoAbsoluteExpiration,
                        TimeSpan.FromHours(6));
                }
            }

            return compact;
        }

        internal static string GetRouterInstructions()
        {
            return RouterPrompt;
        }

        internal static string GetRankingInstructions()
        {
            return RankingPrompt;
        }

        private static string LoadPromptFromDisk(out string resolvedPath)
        {
            resolvedPath = null;
            try
            {
                resolvedPath = HostingEnvironment.MapPath(PromptRelativePath);
                if (string.IsNullOrEmpty(resolvedPath))
                {
                    resolvedPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "Prompts", "nova_stylist_system_prompt.md");
                    if (!File.Exists(resolvedPath))
                    {
                        string binDir = Path.GetDirectoryName(typeof(StylistPromptProvider).Assembly.Location);
                        string rootDir = !string.IsNullOrEmpty(binDir) ? Directory.GetParent(binDir)?.FullName : null;
                        if (!string.IsNullOrEmpty(rootDir))
                        {
                            resolvedPath = Path.Combine(rootDir, "App_Data", "Prompts", "nova_stylist_system_prompt.md");
                        }
                    }
                }

                if (!File.Exists(resolvedPath))
                {
                    return null;
                }

                string content = File.ReadAllText(resolvedPath, Encoding.UTF8);
                return string.IsNullOrWhiteSpace(content) ? null : content.Trim();
            }
            catch
            {
                return null;
            }
        }
    }
}
