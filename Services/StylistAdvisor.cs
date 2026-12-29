using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NovaShop.Models;

namespace NovaShop.Services
{
    /// <summary>
    /// Tầng chuyên môn Stylist thời trang nam cho NOVA.VN AI:
    /// - Chuẩn hóa hồ sơ khách hàng (chiều cao, cân nặng, vóc dáng, phom ưa thích, xưng hô, tâm trạng).
    /// - 7 phong cách (Hàn Quốc, Old Money, Minimalist, Streetwear, Smart Casual, Vintage, Hollywood).
    /// - 6 dịp mặc (đi học, đi làm, hẹn hò, dự tiệc, du lịch, gặp đối tác).
    /// - Bảng size thực tế NOVA.VN (đồng bộ với ProductDetail.aspx) kèm mức độ chắc chắn.
    /// - Dựng combo Áo + Quần + Phụ kiện trong tổng ngân sách kèm lý do chọn từng món.
    /// - So sánh ưu nhược điểm giữa các sản phẩm thực tế trong kho.
    /// </summary>
    internal static class StylistAdvisor
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");
        private static readonly string[] SizeOrder = { "S", "M", "L", "XL", "XXL" };

        internal sealed class AddressingPair
        {
            public string Customer { get; set; }
            public string Self { get; set; }
            public string CustomerCap => Capitalize(Customer);
            public string SelfCap => Capitalize(Self);
        }

        internal sealed class StylistProfile
        {
            public int? HeightCm;
            public int? WeightKg;
            public string BodyShape;      // gay | can-doi | day-dan | vai-rong | thap | cao
            public string FitPreference;  // om | vua | rong
            public string StyleKey;       // han-quoc | old-money | minimalist | streetwear | smart-casual | vintage | hollywood
            public string OccasionKey;    // di-hoc | di-lam | hen-ho | du-tiec | du-lich | gap-doi-tac | di-choi | troi-lanh
            public string PreferredColor;
            public string SkinTone;       // ngam | sang
            public decimal? MinPrice;
            public decimal? MaxPrice;
            public string Size;
            public string CustomerPronoun = "bạn";
            public string SelfPronoun = "mình";
            public bool HasGreeted;
            public int TurnCount;
            public string CustomerMood = "neutral"; // neutral | undecided | hesitant | difficult | price-sensitive
        }

        internal sealed class SizeRow
        {
            public string Size { get; set; }
            public int MinHeight { get; set; }
            public int MaxHeight { get; set; }
            public int MinWeight { get; set; }
            public int MaxWeight { get; set; }
            public int ShoulderCm { get; set; }
            public int LengthCm { get; set; }
        }

        // Bảng size thực tế đồng bộ 100% với ProductDetail.aspx (modal Hướng dẫn chọn size)
        internal static readonly SizeRow[] RealSizeChart =
        {
            new SizeRow { Size = "S",  MinHeight = 155, MaxHeight = 164, MinWeight = 48, MaxWeight = 56, ShoulderCm = 43, LengthCm = 66 },
            new SizeRow { Size = "M",  MinHeight = 165, MaxHeight = 172, MinWeight = 57, MaxWeight = 65, ShoulderCm = 45, LengthCm = 68 },
            new SizeRow { Size = "L",  MinHeight = 172, MaxHeight = 178, MinWeight = 66, MaxWeight = 74, ShoulderCm = 47, LengthCm = 70 },
            new SizeRow { Size = "XL", MinHeight = 178, MaxHeight = 185, MinWeight = 75, MaxWeight = 84, ShoulderCm = 49, LengthCm = 72 }
        };

        internal sealed class StyleBlueprint
        {
            public string Key { get; set; }
            public string DisplayName { get; set; }
            public string Summary { get; set; }
            public string Palette { get; set; }
            public string AccessoryTip { get; set; }
            public string[] PreferredTopSlugs { get; set; }
            public string[] PreferredBottomSlugs { get; set; }
            public string[] ProductTokens { get; set; }
            public string[] AccessoryTokens { get; set; }
        }

        internal sealed class OccasionBlueprint
        {
            public string Key { get; set; }
            public string DisplayName { get; set; }
            public string Summary { get; set; }
            public string[] TopSlugs { get; set; }
            public string[] BottomSlugs { get; set; }
            public string[] ProductTokens { get; set; }
            public string[] AccessoryTokens { get; set; }
            public string StylingTip { get; set; }
        }

        internal sealed class SizeEvaluation
        {
            public string RecommendedSize { get; set; }
            public string AlternativeSize { get; set; }
            public string ConfidenceLevel { get; set; } // cao | trung-binh-kha | thap | chua-du
            public string ConfidenceLabel { get; set; }
            public string Reply { get; set; }
            public List<string> Suggestions { get; set; }
            public object StructuredFacts { get; set; }
        }

        internal sealed class OutfitEvaluation
        {
            public List<Product> Products { get; set; }
            public decimal TotalAmount { get; set; }
            public bool IncludesAccessory { get; set; }
            public string Reply { get; set; }
            public List<string> Suggestions { get; set; }
            public object StructuredFacts { get; set; }
        }

        internal sealed class ComparisonItemSummary
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string PriceText { get; set; }
            public string Pros { get; set; }
            public string Cons { get; set; }
            public string BestFor { get; set; }
        }

        internal sealed class ComparisonEvaluation
        {
            public List<Product> Products { get; set; }
            public List<ComparisonItemSummary> Rows { get; set; }
            public string Reply { get; set; }
            public List<string> Suggestions { get; set; }
            public object StructuredFacts { get; set; }
        }

        internal sealed class ConsultationEvaluation
        {
            public List<Product> Products { get; set; }
            public string Reply { get; set; }
            public List<string> Suggestions { get; set; }
            public object StructuredFacts { get; set; }
        }

        private static readonly Dictionary<string, StyleBlueprint> Styles = new Dictionary<string, StyleBlueprint>(StringComparer.OrdinalIgnoreCase)
        {
            ["han-quoc"] = new StyleBlueprint
            {
                Key = "han-quoc",
                DisplayName = "Hàn Quốc",
                Summary = "phom rộng vừa đến rộng, đường cắt gọn mắt, dễ layering nhẹ và tạo tỷ lệ chân dài",
                Palette = "trắng kem, be cát, xám khói, xanh nhạt và đen",
                AccessoryTip = "túi đeo vai tối giản hoặc kính gọng mảnh",
                PreferredTopSlugs = new[] { "ao-so-mi", "ao-thun", "ao-khoac" },
                PreferredBottomSlugs = new[] { "quan-tay", "quan-jeans", "quan-dai" },
                ProductTokens = new[] { "han quoc", "boxy", "blazer", "wide-leg", "xep ly", "straight fit", "ke soc", "oversize", "drop-shoulder", "crescent", "tokyo" },
                AccessoryTokens = new[] { "crescent", "tote", "kinh", "tui deo" }
            },
            ["old-money"] = new StyleBlueprint
            {
                Key = "old-money",
                DisplayName = "Old Money",
                Summary = "sang trọng kín đáo, ít họa tiết, ưu tiên chất vải đứng phom và chi tiết cổ điển như cạp cao, sidetab, dệt kim",
                Palette = "trắng kem, be cát, xanh navy, nâu đất, xám charcoal và đen",
                AccessoryTip = "thắt lưng da bò bản gọn, ví da hoặc kính râm gọng vuông cổ điển",
                PreferredTopSlugs = new[] { "ao-thun", "ao-so-mi", "ao-khoac" },
                PreferredBottomSlugs = new[] { "quan-tay", "quan-short", "quan-dai" },
                ProductTokens = new[] { "old money", "polo", "det kim", "quiet luxury", "cardigan", "oxford", "linen", "gurkha", "sidetab", "xep ly", "wool", "charcoal", "riviera" },
                AccessoryTokens = new[] { "that lung", "vi da", "kinh", "khan choang" }
            },
            ["minimalist"] = new StyleBlueprint
            {
                Key = "minimalist",
                DisplayName = "Minimalist",
                Summary = "tối giản chi tiết thừa, tập trung vào đường cắt sạch, chất liệu bền dáng và phối màu đơn sắc tinh tế",
                Palette = "đen, trắng kem, xám khói, be cát",
                AccessoryTip = "túi đeo chéo canvas trơn, ví cardholder mỏng hoặc kính râm tối giản",
                PreferredTopSlugs = new[] { "ao-thun", "ao-so-mi", "ao-khoac" },
                PreferredBottomSlugs = new[] { "quan-tay", "quan-jeans", "quan-dai" },
                ProductTokens = new[] { "minimal", "toi gian", "cooltouch", "henley", "waffle", "oxford", "mandarin", "tailored", "basic", "raw indigo", "tek black" },
                AccessoryTokens = new[] { "minimal", "cardholder", "tui deo cheo", "that lung", "kinh" }
            },
            ["streetwear"] = new StyleBlueprint
            {
                Key = "streetwear",
                DisplayName = "Streetwear",
                Summary = "năng động, cá tính với phom oversize/boxy, chất cotton dày dặn hoặc nỉ heavyweight và quần ống rộng thoải mái",
                Palette = "đen, xám khói wash, trắng kem, xanh rêu hoặc phối tương phản",
                AccessoryTip = "nón lưỡi trai/beanie, túi đeo chéo hoặc balo năng động",
                PreferredTopSlugs = new[] { "ao-thun", "ao-khoac" },
                PreferredBottomSlugs = new[] { "quan-jeans", "quan-dai", "quan-short" },
                ProductTokens = new[] { "streetwear", "oversize", "boxy", "graphic", "raglan", "jersey", "hoodie", "varsity", "baggy", "cargo", "tui hop", "jorts", "carpenter", "barrel" },
                AccessoryTokens = new[] { "beanie", "luoi trai", "balo", "tui deo cheo", "tat vo co cao" }
            },
            ["smart-casual"] = new StyleBlueprint
            {
                Key = "smart-casual",
                DisplayName = "Smart Casual",
                Summary = "cân bằng giữa vẻ chỉn chu và sự thoải mái, mặc linh hoạt từ công sở đến gặp gỡ buổi tối",
                Palette = "xanh navy, trắng kem, xám, be cát và đen",
                AccessoryTip = "thắt lưng da khóa gọn hoặc túi messenger thanh lịch",
                PreferredTopSlugs = new[] { "ao-so-mi", "ao-thun", "ao-khoac" },
                PreferredBottomSlugs = new[] { "quan-tay", "quan-jeans", "quan-dai" },
                ProductTokens = new[] { "smart", "polo", "oxford", "bamboo", "blazer", "bomber", "da lon", "suede", "slimfit", "straight", "travel", "cropped", "sidetab" },
                AccessoryTokens = new[] { "that lung", "messenger", "vi da", "kinh" }
            },
            ["vintage"] = new StyleBlueprint
            {
                Key = "vintage",
                DisplayName = "Vintage",
                Summary = "hoài cổ có chiều sâu bề mặt vải (wash nhẹ, flannel, denim cổ điển, workwear) và phom suông thoải mái",
                Palette = "nâu đất, xanh rêu, xám wash, kem, xanh denim cổ điển",
                AccessoryTip = "nón lưỡi trai kaki, túi tote canvas phối da hoặc kính gọng cổ điển",
                PreferredTopSlugs = new[] { "ao-so-mi", "ao-thun", "ao-khoac" },
                PreferredBottomSlugs = new[] { "quan-jeans", "quan-dai" },
                ProductTokens = new[] { "vintage", "retro", "washed", "acid", "flannel", "chambray", "trucker", "harrington", "workwear", "stonewash", "co dien", "waffle", "vai gan", "cuban" },
                AccessoryTokens = new[] { "luoi trai", "tote", "kinh", "khan choang" }
            },
            ["hollywood"] = new StyleBlueprint
            {
                Key = "hollywood",
                DisplayName = "Hollywood",
                Summary = "khí chất điện ảnh, nam tính và sắc nét: áo khoác da/bomber da lộn hoặc sơ mi mở nhẹ cổ phối áo thun trơn gọn và quần tối màu dáng chuẩn",
                Palette = "đen tuyền, trắng, xám charcoal, đỏ rượu, xanh indigo đậm và nâu da",
                AccessoryTip = "kính mát gọng đen/vuông và thắt lưng da bò tạo điểm nhấn dứt khoát",
                PreferredTopSlugs = new[] { "ao-khoac", "ao-so-mi", "ao-thun" },
                PreferredBottomSlugs = new[] { "quan-jeans", "quan-tay" },
                ProductTokens = new[] { "da biker", "biker", "da den", "midtown", "bomber", "da lon", "suede", "do ruou", "riviera", "henley", "cooltouch", "tek black", "raw indigo", "charcoal", "tailored", "slimfit" },
                AccessoryTokens = new[] { "kinh mat", "kinh ram", "that lung", "vi da" }
            }
        };

        private static readonly Dictionary<string, OccasionBlueprint> Occasions = new Dictionary<string, OccasionBlueprint>(StringComparer.OrdinalIgnoreCase)
        {
            ["di-hoc"] = new OccasionBlueprint
            {
                Key = "di-hoc",
                DisplayName = "đi học",
                Summary = "thoải mái cả ngày, trẻ trung, gọn gàng và dễ vận động",
                TopSlugs = new[] { "ao-thun", "ao-so-mi", "ao-khoac" },
                BottomSlugs = new[] { "quan-jeans", "quan-dai", "quan-tay" },
                ProductTokens = new[] { "cooltouch", "boxy", "oversize", "oxford", "flannel", "polo", "hoodie", "slimfit", "ong suong", "cargo", "straight" },
                AccessoryTokens = new[] { "balo", "messenger", "tote", "luoi trai", "tat vo" },
                StylingTip = "Phối thêm sneaker trắng hoặc đen tối giản sẽ gọn mắt và tiện di chuyển cả ngày."
            },
            ["di-lam"] = new OccasionBlueprint
            {
                Key = "di-lam",
                DisplayName = "đi làm",
                Summary = "chỉn chu, ít nhăn, thoáng khí và giữ phom tốt suốt giờ làm việc",
                TopSlugs = new[] { "ao-so-mi", "ao-thun", "ao-khoac" },
                BottomSlugs = new[] { "quan-tay", "quan-dai", "quan-jeans" },
                ProductTokens = new[] { "oxford", "bamboo", "khong nhan", "khang khuan", "polo", "smart", "sidetab", "chong tuot", "charcoal", "travel", "office", "blazer", "city" },
                AccessoryTokens = new[] { "that lung", "messenger", "balo laptop", "vi da", "tat vo tang hinh" },
                StylingTip = "Sơ vin gọn kết hợp giày loafer hoặc sneaker da tối màu giúp tổng thể lịch sự mà không cứng nhắc."
            },
            ["hen-ho"] = new OccasionBlueprint
            {
                Key = "hen-ho",
                DisplayName = "hẹn hò",
                Summary = "gọn gàng, tinh tế, có điểm nhấn tự nhiên và dễ tạo thiện cảm",
                TopSlugs = new[] { "ao-so-mi", "ao-thun", "ao-khoac" },
                BottomSlugs = new[] { "quan-tay", "quan-jeans", "quan-dai" },
                ProductTokens = new[] { "polo", "henley", "cuban", "linen", "det kim", "da lon", "suede", "blazer", "cardigan", "riviera", "do ruou", "straight", "slimfit", "xep ly", "cropped" },
                AccessoryTokens = new[] { "kinh", "crescent", "tui deo", "that lung", "vi da" },
                StylingTip = "Giữ bảng màu tối đa 2–3 tông hài hòa (như kem – đen hoặc navy – trắng) và chọn giày sạch dáng gọn là đủ ghi điểm."
            },
            ["du-tiec"] = new OccasionBlueprint
            {
                Key = "du-tiec",
                DisplayName = "dự tiệc",
                Summary = "lịch lãm, đứng phom, nổi bật nhờ chất liệu và tỷ lệ trang phục",
                TopSlugs = new[] { "ao-so-mi", "ao-khoac", "ao-thun" },
                BottomSlugs = new[] { "quan-tay", "quan-jeans" },
                ProductTokens = new[] { "blazer", "oxford", "bamboo", "cardigan", "da den", "da biker", "da lon", "do ruou", "gurkha", "sidetab", "charcoal", "suit", "tailored", "polo zip" },
                AccessoryTokens = new[] { "that lung", "vi da", "cardholder", "kinh" },
                StylingTip = "Đi cùng giày tây da hoặc loafer cùng tông với thắt lưng để tổng thể liền mạch và sang hơn."
            },
            ["du-lich"] = new OccasionBlueprint
            {
                Key = "du-lich",
                DisplayName = "du lịch",
                Summary = "nhẹ, thoáng mát, ít nhăn và dễ đổi phối nhiều ngày mà không cồng kềnh",
                TopSlugs = new[] { "ao-so-mi", "ao-thun", "ao-khoac" },
                BottomSlugs = new[] { "quan-short", "quan-dai", "quan-jeans" },
                ProductTokens = new[] { "linen", "cuban", "cooltouch", "riviera", "seersucker", "short", "travel", "airflow", "parka", "gorpcore", "chong uv", "nhanh kho", "relaxed" },
                AccessoryTokens = new[] { "bucket", "kinh", "tui deo cheo", "balo", "luoi trai" },
                StylingTip = "Chọn tông sáng trung tính (trắng kem, be cát, xanh nhạt) để lên ảnh tự nhiên và dễ phối chéo giữa áo với quần."
            },
            ["gap-doi-tac"] = new OccasionBlueprint
            {
                Key = "gap-doi-tac",
                DisplayName = "gặp đối tác",
                Summary = "đĩnh đạc, chỉn chu và tạo cảm giác tin cậy ngay từ ánh nhìn đầu tiên",
                TopSlugs = new[] { "ao-so-mi", "ao-khoac", "ao-thun" },
                BottomSlugs = new[] { "quan-tay" },
                ProductTokens = new[] { "oxford", "bamboo", "blazer", "charcoal", "wool", "sidetab", "gurkha", "suit", "office", "tailored", "city", "polo zip", "cardigan" },
                AccessoryTokens = new[] { "that lung", "vi da", "messenger", "balo laptop" },
                StylingTip = "Ưu tiên sơ mi phẳng phiu, sơ vin gọn với thắt lưng da đồng màu giày tây để giữ hình ảnh chuyên nghiệp."
            },
            ["di-choi"] = new OccasionBlueprint
            {
                Key = "di-choi",
                DisplayName = "đi chơi cuối tuần",
                Summary = "thoải mái, tự nhiên nhưng vẫn có gu và gọn dáng",
                TopSlugs = new[] { "ao-thun", "ao-so-mi", "ao-khoac" },
                BottomSlugs = new[] { "quan-jeans", "quan-short", "quan-dai" },
                ProductTokens = new[] { "boxy", "oversize", "polo", "cuban", "flannel", "straight", "baggy", "kaki", "cargo", "waffle" },
                AccessoryTokens = new[] { "tui deo cheo", "luoi trai", "kinh", "tote" },
                StylingTip = "Thêm một đôi sneaker tối giản cùng màu áo hoặc quần là có ngay set đồ gọn gàng."
            },
            ["troi-lanh"] = new OccasionBlueprint
            {
                Key = "troi-lanh",
                DisplayName = "trời se lạnh",
                Summary = "giữ ấm vừa đủ, dễ layering nhiều lớp mà không bị nặng nề",
                TopSlugs = new[] { "ao-khoac", "ao-so-mi", "ao-thun" },
                BottomSlugs = new[] { "quan-jeans", "quan-tay", "quan-dai" },
                ProductTokens = new[] { "khoac", "hoodie", "bomber", "cardigan", "gile", "parka", "blazer", "da", "flannel", "overshirt", "heavyweight", "det kim" },
                AccessoryTokens = new[] { "khan choang", "beanie", "that lung", "tui deo" },
                StylingTip = "Mặc áo thun trơn bên trong áo khoác mở khóa giúp thân trên thoáng và có chiều sâu hơn."
            }
        };

        internal static AddressingPair GetAddressing(StylistProfile profile)
        {
            return new AddressingPair
            {
                Customer = string.IsNullOrEmpty(profile?.CustomerPronoun) ? "bạn" : profile.CustomerPronoun,
                Self = string.IsNullOrEmpty(profile?.SelfPronoun) ? "mình" : profile.SelfPronoun
            };
        }

        internal static void UpdateProfileFromMessage(StylistProfile profile, string norm)
        {
            if (profile == null || string.IsNullOrWhiteSpace(norm)) return;

            // 1. Xưng hô phù hợp theo cách khách tự xưng
            if (Regex.IsMatch(norm, @"\b(cho anh|cua anh|anh cao|anh nang|anh muon|anh thich|anh can|anh dang|anh mac|anh tim|anh dinh|anh di|giup anh|tu van anh|anh hoi|anh co|anh bi)\b"))
            {
                profile.CustomerPronoun = "anh";
                profile.SelfPronoun = "em";
            }
            else if (Regex.IsMatch(norm, @"\b(cho chi|cua chi|chi cao|chi nang|chi muon|chi thich|chi can|chi tim|chi mua|giup chi|tu van chi)\b"))
            {
                profile.CustomerPronoun = "chị";
                profile.SelfPronoun = "em";
            }
            else if (Regex.IsMatch(norm, @"\b(minh |toi |cho minh|cho toi|cua minh|cua toi|cho em|cua em|em cao|em nang|em muon|em thich)\b"))
            {
                if (profile.CustomerPronoun != "anh" && profile.CustomerPronoun != "chị")
                {
                    profile.CustomerPronoun = "bạn";
                    profile.SelfPronoun = "mình";
                }
            }

            // 2. Vóc dáng
            if (Regex.IsMatch(norm, @"\b(gay|manh|om|thieu can|khong co da thit|nguoi nho)\b"))
                profile.BodyShape = "gay";
            else if (Regex.IsMatch(norm, @"\b(day dan|map|beo|co bung|bung bia|bung to|tron nguoi|hoi to)\b"))
                profile.BodyShape = "day-dan";
            else if (Regex.IsMatch(norm, @"\b(vai rong|tap gym|do con|co bap|nguc rong|to con)\b"))
                profile.BodyShape = "vai-rong";
            else if (Regex.IsMatch(norm, @"\b(can doi|binh thuong|vua nguoi)\b"))
                profile.BodyShape = "can-doi";
            else if (Regex.IsMatch(norm, @"\b(thap|lun|khong cao|khiem ton)\b"))
                profile.BodyShape = "thap";

            if (string.IsNullOrEmpty(profile.BodyShape) && profile.HeightCm.HasValue)
            {
                if (profile.HeightCm.Value <= 165) profile.BodyShape = "thap";
                else if (profile.HeightCm.Value >= 180) profile.BodyShape = "cao";
            }

            // 3. Sở thích phom mặc (ôm / vừa / rộng)
            if (Regex.IsMatch(norm, @"\b(mac om|form om|phom om|slim|slimfit|gon gang|om vua|bo sat|mac gon)\b"))
                profile.FitPreference = "om";
            else if (Regex.IsMatch(norm, @"\b(mac rong|hoi rong|form rong|phom rong|oversize|thoai mai|rong rai|thung|boxy|relaxed)\b"))
                profile.FitPreference = "rong";
            else if (Regex.IsMatch(norm, @"\b(mac vua|vua van|vua nguoi|regular|chuan form|khong qua rong)\b"))
                profile.FitPreference = "vua";

            // 4. Tông da (hỗ trợ phối màu)
            if (Regex.IsMatch(norm, @"\b(da ngam|da toi|da den|da nau)\b"))
                profile.SkinTone = "ngam";
            else if (Regex.IsMatch(norm, @"\b(da sang|da trang)\b"))
                profile.SkinTone = "sang";

            // 5. Phong cách (7 phong cách cốt lõi)
            string detectedStyle = DetectStyleKey(norm);
            if (!string.IsNullOrEmpty(detectedStyle))
                profile.StyleKey = detectedStyle;

            // 6. Dịp mặc (6 dịp chính + mở rộng)
            string detectedOccasion = DetectOccasionKey(norm);
            if (!string.IsNullOrEmpty(detectedOccasion))
                profile.OccasionKey = detectedOccasion;

            // 7. Trạng thái cảm xúc / tâm lý khách hàng
            profile.CustomerMood = DetectCustomerMood(norm);
        }

        internal static string DetectStyleKey(string norm)
        {
            if (string.IsNullOrEmpty(norm)) return null;
            if (Regex.IsMatch(norm, @"\b(hol+y?i?wood|dien anh|tai tu|classic hollywood)\b")) return "hollywood";
            if (Regex.IsMatch(norm, @"\b(old\s*money|quiet luxury|quy toc|thuong luu|co dien sang)\b")) return "old-money";
            if (Regex.IsMatch(norm, @"\b(han\s*quoc|korean|seoul|oppa|k-style|kstyle)\b")) return "han-quoc";
            if (Regex.IsMatch(norm, @"\b(smart\s*casual|smart-casual|lich su thoai mai|ban cong so)\b")) return "smart-casual";
            if (Regex.IsMatch(norm, @"\b(street\s*(?:wear|ware|wer)|streatwear|street style|duong pho|hiphop|hip hop|blockcore|gorpcore)\b")) return "streetwear";
            if (Regex.IsMatch(norm, @"\b(vintage|retro|hoai co|workwear|co dien)\b")) return "vintage";
            if (Regex.IsMatch(norm, @"\b(minimalis[tm]?|minimal|toi gian|don gian|basic)\b")) return "minimalist";
            return null;
        }

        internal static string DetectOccasionKey(string norm)
        {
            if (string.IsNullOrEmpty(norm)) return null;
            if (Regex.IsMatch(norm, @"\b(gap doi tac|doi tac|ky hop dong|thuyet trinh|gap khach hang|hop quan trong)\b")) return "gap-doi-tac";
            if (Regex.IsMatch(norm, @"\b(du tiec|di tiec|tiec cuoi|dam cuoi|su kien|tiec toi|gala|party)\b")) return "du-tiec";
            if (Regex.IsMatch(norm, @"\b(hen ho|di date|date|gap nguoi yeu|gap crush|cafe voi ban gai)\b")) return "hen-ho";
            if (Regex.IsMatch(norm, @"\b(du lich|di bien|di phuot|nghi duong|resort|dao bien|di choi xa)\b")) return "du-lich";
            if (Regex.IsMatch(norm, @"\b(di hoc|sinh vien|len giang duong|den truong|hoc dai hoc)\b")) return "di-hoc";
            if (Regex.IsMatch(norm, @"\b(di lam|cong so|van phong|di hop|moi truong cong so)\b")) return "di-lam";
            if (Regex.IsMatch(norm, @"\b(troi lanh|mua dong|se lanh|giu am|da lat|sapa)\b")) return "troi-lanh";
            if (Regex.IsMatch(norm, @"\b(di choi|dao pho|cuoi tuan|ca phe|cafe|hang ngay)\b")) return "di-choi";
            return null;
        }

        internal static string DetectCustomerMood(string norm)
        {
            if (string.IsNullOrEmpty(norm)) return "neutral";
            if (Regex.IsMatch(norm, @"\b(dat qua|mac qua|gia cao|chat qua|hoi dat|khong dang|phi tien)\b"))
                return "price-sensitive";
            if (Regex.IsMatch(norm, @"\b(khong thich|khong ung|xau|chan|kho tinh|khong hop dau|toan mau cu|khong dep|te qua|khong on)\b"))
                return "difficult";
            if (Regex.IsMatch(norm, @"\b(chua biet mua gi|khong biet mua gi|khong biet mac gi|chua nghi ra|mua gi bay gio|khong ranh|moi bat dau|goi y dai|tu van giup)\b"))
                return "undecided";
            if (Regex.IsMatch(norm, @"\b(phan van|dang can nhac|khong biet chon|nen chon|so khong hop|ngai|ban khoan|do du)\b"))
                return "hesitant";
            return "neutral";
        }

        internal static bool IsComparisonRequest(string norm)
        {
            if (string.IsNullOrEmpty(norm)) return false;
            return Regex.IsMatch(norm, @"\b(so sanh|khac nhau|uu nhuoc diem|uu diem|nhuoc diem|chon cai nao|chon mau nao|nen lay cai nao|cai nao hon|mau nao hon|cai nao dep hon|mau nao tot hon)\b")
                || Regex.IsMatch(norm, @"\b(cai|mau|sp)\s*(1|2|3|4|mot|hai|ba|tu)\s*(hay|voi|va|so voi)\s*(cai|mau|sp)?\s*(1|2|3|4|mot|hai|ba|tu)\b");
        }

        internal static bool IsColorOrAccessoryQuestion(string norm)
        {
            if (string.IsNullOrEmpty(norm)) return false;
            return Regex.IsMatch(norm, @"\b(phoi mau|mau gi hop|hop mau gi|mau nao dep|da ngam|da sang|phu kien gi|chon phu kien|phoi phu kien|di voi giay|phoi giay)\b");
        }

        internal static bool IsStyleConsultationRequest(string norm, StylistProfile profile)
        {
            if (string.IsNullOrEmpty(norm)) return false;
            if (profile.CustomerMood != "neutral") return true;
            if (IsColorOrAccessoryQuestion(norm)) return true;
            if (Regex.IsMatch(norm, @"\b(phong cach|style|tu van phoi|mac sao cho|ton dang|che khuyet diem|voc dang|dang nguoi|hop dang|nguoi gay|nguoi map|co bung|nguoi thap|vai rong|tu van trang phuc|stylist)\b"))
                return true;
            if (DetectStyleKey(norm) != null && !Regex.IsMatch(norm, @"\b(tim|mua|gia|sale|giam gia|ton kho|con hang)\b"))
                return true;
            return false;
        }

        internal static string GetStyleDisplayName(string styleKey)
        {
            if (!string.IsNullOrEmpty(styleKey) && Styles.TryGetValue(styleKey, out var bp))
                return bp.DisplayName;
            return styleKey;
        }

        internal static string GetOccasionDisplayName(string occasionKey)
        {
            if (!string.IsNullOrEmpty(occasionKey) && Occasions.TryGetValue(occasionKey, out var bp))
                return bp.DisplayName;
            return occasionKey;
        }

        internal static string GetBodyShapeDisplayName(string bodyShape)
        {
            switch (bodyShape)
            {
                case "gay": return "dáng mảnh / gầy";
                case "day-dan": return "dáng đầy đặn / có bụng";
                case "vai-rong": return "vai rộng / vạm vỡ";
                case "thap": return "chiều cao khiêm tốn";
                case "cao": return "dáng cao";
                case "can-doi": return "dáng cân đối";
                default: return null;
            }
        }

        internal static string GetFitDisplayName(string fit)
        {
            switch (fit)
            {
                case "om": return "mặc ôm gọn";
                case "rong": return "mặc rộng thoải mái";
                case "vua": return "mặc vừa vặn";
                default: return null;
            }
        }

        internal static SizeEvaluation EvaluateSizeAdvice(StylistProfile profile, Product selectedProduct, string norm)
        {
            var addr = GetAddressing(profile);
            int? h = profile.HeightCm;
            int? w = profile.WeightKg;

            // Trường hợp chưa có cả chiều cao lẫn cân nặng
            if (!h.HasValue && !w.HasValue)
            {
                string prodContext = selectedProduct != null
                    ? " cho mẫu **" + selectedProduct.ProductName + "**"
                    : string.Empty;

                var sbEmpty = new StringBuilder();
                sbEmpty.AppendFormat("Chưa có chiều cao và cân nặng nên {0} chưa thể chốt cứng một size{1} (độ chắc chắn hiện ở mức tham khảo). ", addr.Self, prodContext);
                sbEmpty.AppendLine("Khung size thực tế tại NOVA.VN (sai số ±1–2 cm):");
                foreach (var row in RealSizeChart)
                {
                    sbEmpty.AppendFormat("- **Size {0}**: {1} – {2} | {3}–{4} kg (vai {5} cm, dài áo {6} cm)\n",
                        row.Size, FormatHeight(row.MinHeight), FormatHeight(row.MaxHeight),
                        row.MinWeight, row.MaxWeight, row.ShoulderCm, row.LengthCm);
                }
                sbEmpty.AppendFormat("{0} cho {1} biết chiều cao, cân nặng và gu mặc ôm gọn hay rộng thoải mái để {1} chốt size chuẩn nhất nhé.", addr.CustomerCap, addr.Self);

                return new SizeEvaluation
                {
                    ConfidenceLevel = "chua-du",
                    ConfidenceLabel = "Chưa đủ số đo để chốt size",
                    Reply = sbEmpty.ToString().Trim(),
                    Suggestions = new List<string>
                    {
                        "Mình cao 1m70 nặng 62kg, thích mặc vừa",
                        "Mình cao 1m75 nặng 70kg, thích mặc hơi rộng",
                        "Mình cao 1m68 nặng 55kg, dáng hơi gầy"
                    },
                    StructuredFacts = new
                    {
                        mode = "size_chart_overview",
                        confidence = "chua-du",
                        selectedProduct = selectedProduct?.ProductName,
                        chart = RealSizeChart
                    }
                };
            }

            // Tính rank theo bảng size thực tế ProductDetail.aspx
            int? hRank = h.HasValue ? (int?)RankByHeight(h.Value) : null;
            int? wRank = w.HasValue ? (int?)RankByWeight(w.Value) : null;

            bool onlyOneMetric = !h.HasValue || !w.HasValue;
            bool outOfRangeHigh = (h.HasValue && h.Value > 185) || (w.HasValue && w.Value > 84);
            bool outOfRangeLow = (h.HasValue && h.Value < 155) || (w.HasValue && w.Value < 48);
            bool borderlineHeight = h.HasValue && (h.Value == 164 || h.Value == 165 || h.Value == 172 || h.Value == 178);
            bool borderlineWeight = w.HasValue && (w.Value == 56 || w.Value == 57 || w.Value == 65 || w.Value == 66 || w.Value == 74 || w.Value == 75);
            int rankGap = (hRank.HasValue && wRank.HasValue) ? Math.Abs(hRank.Value - wRank.Value) : 0;

            int baseRank;
            if (hRank.HasValue && wRank.HasValue)
            {
                // Khi gầy cao (chiều cao > cân nặng >= 2 bậc): ưu tiên trung gian để không quá rộng vai hay quá ngắn áo
                if (hRank.Value - wRank.Value >= 2)
                    baseRank = wRank.Value + 1;
                else if (wRank.Value - hRank.Value >= 1)
                    baseRank = wRank.Value; // Cân nặng quyết định độ thoải mái vòng ngực/bụng
                else
                    baseRank = Math.Max(hRank.Value, wRank.Value);
            }
            else
            {
                baseRank = hRank ?? wRank ?? 2;
            }

            // Điều chỉnh theo sở thích phom mặc và vóc dáng
            int adjustedRank = baseRank;
            if (profile.FitPreference == "rong" && adjustedRank < 4)
            {
                adjustedRank++;
            }
            else if (profile.FitPreference == "om" && (borderlineHeight || borderlineWeight || rankGap >= 1) && adjustedRank > 1)
            {
                adjustedRank = Math.Max(1, Math.Min(adjustedRank, wRank ?? adjustedRank));
            }
            else if ((profile.BodyShape == "vai-rong" || profile.BodyShape == "day-dan") && (borderlineWeight || borderlineHeight) && adjustedRank < 4)
            {
                adjustedRank++;
            }

            string recSize = RankToSize(adjustedRank);
            var recRow = RealSizeChart[Math.Max(0, Math.Min(RealSizeChart.Length - 1, adjustedRank - 1))];
            string altSize = null;
            if (adjustedRank < 4 && (profile.FitPreference != "rong" && (borderlineWeight || borderlineHeight || rankGap >= 1 || onlyOneMetric)))
                altSize = RankToSize(adjustedRank + 1);
            else if (adjustedRank > 1 && (borderlineWeight || borderlineHeight || rankGap >= 1))
                altSize = RankToSize(adjustedRank - 1);

            // Xác định mức độ chắc chắn rõ ràng
            string confLevel;
            string confLabel;
            if (onlyOneMetric)
            {
                confLevel = "thap";
                confLabel = "ước lượng sơ bộ (độ chắc chắn thấp, khoảng 50%)";
            }
            else if (outOfRangeHigh || outOfRangeLow || rankGap >= 2)
            {
                confLevel = "trung-binh";
                confLabel = "độ chắc chắn trung bình (do tỷ lệ nằm ngoài khung chuẩn hoặc lệch bậc chiều cao/cân nặng)";
            }
            else if (borderlineHeight || borderlineWeight || string.IsNullOrEmpty(profile.FitPreference))
            {
                confLevel = "trung-binh-kha";
                confLabel = "độ chắc chắn khá cao (khoảng 75–80%)";
            }
            else
            {
                confLevel = "cao";
                confLabel = "độ chắc chắn cao (khoảng 90%)";
            }

            var sb = new StringBuilder();
            var metricList = new List<string>();
            if (h.HasValue) metricList.Add(FormatHeight(h.Value));
            if (w.HasValue) metricList.Add(w.Value + " kg");
            string metricsText = string.Join(", ", metricList);

            sb.AppendFormat("Với thông số **{0}**", metricsText);
            if (!string.IsNullOrEmpty(profile.FitPreference))
                sb.AppendFormat(" và gu {0}", GetFitDisplayName(profile.FitPreference));
            sb.AppendFormat(", {0} gợi ý **Size {1}** (rộng vai khoảng {2} cm, dài áo {3} cm) — {4}.",
                addr.Self, recSize, recRow.ShoulderCm, recRow.LengthCm, confLabel);

            if (onlyOneMetric)
            {
                string missing = h.HasValue ? "cân nặng" : "chiều cao";
                sb.AppendFormat("\nHiện mới có một chỉ số nên chưa đủ cơ sở chốt tuyệt đối. {0} bổ sung thêm **{1}** và cho {2} biết thích mặc ôm gọn hay rộng thoải mái để chốt sát hơn nhé.",
                    addr.CustomerCap, missing, addr.Self);
            }
            else
            {
                if (outOfRangeHigh)
                {
                    sb.AppendFormat("\nDo thông số vượt nhẹ ngưỡng bảng size XL (tối đa 1m85 / 84 kg), {0} nên ưu tiên các mẫu form rộng/oversize hoặc chất vải co giãn ở Size XL để cử động thoải mái.", addr.Customer);
                }
                else if (outOfRangeLow)
                {
                    sb.AppendFormat("\nThông số hơi gọn hơn khung Size S, nên chọn Size S phom gọn hoặc boxy để áo không bị dài phủ hông.");
                }
                else if (rankGap >= 2 && hRank > wRank)
                {
                    sb.AppendFormat("\n{0} có dáng cao và thanh mảnh: Size {1} sẽ cân bằng tốt giữa độ dài áo và độ rộng vai, không bị thùng thình.", addr.CustomerCap, recSize);
                }
                else if (!string.IsNullOrEmpty(altSize) && altSize != recSize)
                {
                    bool altLarger = SizeRank(altSize) > SizeRank(recSize);
                    sb.AppendFormat("\nNếu {0} muốn mặc {1}, có thể cân nhắc chuyển sang **Size {2}**.",
                        addr.Customer, altLarger ? "rộng rãi thoải mái hơn" : "gọn sát người hơn", altSize);
                }

                if (profile.BodyShape == "vai-rong")
                    sb.Append(" Với dáng vai rộng, nên ưu tiên độ rộng vai thoải mái và vải co giãn nhẹ.");
                else if (profile.BodyShape == "day-dan")
                    sb.Append(" Với dáng đầy đặn, ưu tiên phom suông vừa để che vòng bụng tự nhiên.");
            }

            if (selectedProduct != null)
            {
                var matchingVariants = (selectedProduct.Variants ?? new List<ProductVariant>())
                    .Where(v => v.StockQuantity > 0 && string.Equals(v.SizeName, recSize, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (matchingVariants.Count > 0)
                {
                    var colors = matchingVariants.Select(v => v.ColorName).Distinct().ToList();
                    sb.AppendFormat("\nMẫu **{0}** hiện còn sẵn Size {1} ở màu: {2}.",
                        selectedProduct.ProductName, recSize, string.Join(", ", colors));
                }
                else
                {
                    var availSizes = (selectedProduct.Variants ?? new List<ProductVariant>())
                        .Where(v => v.StockQuantity > 0)
                        .Select(v => v.SizeName)
                        .Distinct()
                        .OrderBy(SizeRank)
                        .ToList();
                    if (availSizes.Count > 0)
                        sb.AppendFormat("\nMẫu **{0}** hiện tạm hết Size {1} (còn các size: {2}).",
                            selectedProduct.ProductName, recSize, string.Join(", ", availSizes));
                }
            }

            if (!onlyOneMetric && string.IsNullOrEmpty(profile.FitPreference))
            {
                sb.AppendFormat("\n{0} thường thích mặc ôm gọn hay rộng thoải mái, và đang tìm áo hay quần để {1} lọc mẫu vừa vặn luôn?", addr.CustomerCap, addr.Self);
            }
            else if (!onlyOneMetric)
            {
                sb.Append(" NOVA.VN có hỗ trợ đổi size trong 7 ngày nếu mặc thử chưa ưng phom.");
            }

            return new SizeEvaluation
            {
                RecommendedSize = recSize,
                AlternativeSize = altSize,
                ConfidenceLevel = confLevel,
                ConfidenceLabel = confLabel,
                Reply = sb.ToString().Trim(),
                Suggestions = new List<string>
                {
                    "Phối đồ đi làm vừa Size " + recSize,
                    "Gợi ý combo hẹn hò dưới 1 triệu",
                    "Áo sơ mi còn Size " + recSize
                },
                StructuredFacts = new
                {
                    mode = "size_advice",
                    heightCm = h,
                    weightKg = w,
                    bodyShape = GetBodyShapeDisplayName(profile.BodyShape),
                    fitPreference = GetFitDisplayName(profile.FitPreference),
                    recommendedSize = recSize,
                    alternativeSize = altSize,
                    shoulderCm = recRow.ShoulderCm,
                    lengthCm = recRow.LengthCm,
                    confidenceLevel = confLevel,
                    confidenceLabel = confLabel,
                    missingMetric = onlyOneMetric ? (h.HasValue ? "cân nặng" : "chiều cao") : null,
                    selectedProduct = selectedProduct?.ProductName,
                    exchangePolicy = "Đổi size trong 7 ngày, sai số ±1-2cm tùy chất liệu"
                }
            };
        }

        internal static OutfitEvaluation BuildOutfitRecommendation(
            StylistProfile profile,
            List<Product> inStockProducts,
            Product anchorProduct,
            List<string> explicitSlugs,
            string norm)
        {
            var addr = GetAddressing(profile);
            StyleBlueprint styleBp = !string.IsNullOrEmpty(profile.StyleKey) && Styles.ContainsKey(profile.StyleKey)
                ? Styles[profile.StyleKey] : null;
            OccasionBlueprint occBp = !string.IsNullOrEmpty(profile.OccasionKey) && Occasions.ContainsKey(profile.OccasionKey)
                ? Occasions[profile.OccasionKey] : null;

            bool wantsAccessory = Regex.IsMatch(norm, @"\b(phu kien|combo|nguyen bo|tron bo|full set|set do|ngan sach|that lung|kinh|tui|non|mu|balo|vi)\b")
                || profile.MaxPrice.HasValue
                || styleBp != null
                || occBp != null;

            var topSlugs = DetermineSlugs(explicitSlugs, "ao-", occBp?.TopSlugs, styleBp?.PreferredTopSlugs, new[] { "ao-so-mi", "ao-thun", "ao-khoac" });
            var bottomSlugs = DetermineSlugs(explicitSlugs, "quan-", occBp?.BottomSlugs, styleBp?.PreferredBottomSlugs, new[] { "quan-tay", "quan-jeans", "quan-dai", "quan-short" });

            var sizeFiltered = inStockProducts
                .Where(p => string.IsNullOrEmpty(profile.Size) ||
                            p.Category.Slug == "phu-kien" ||
                            HasVariant(p, null, profile.Size))
                .ToList();

            var tops = sizeFiltered
                .Where(p => topSlugs.Contains(p.Category.Slug))
                .OrderByDescending(p => ScoreProductForStylist(p, profile, styleBp, occBp))
                .ThenBy(p => p.EffectivePrice)
                .Take(16)
                .ToList();

            var bottoms = sizeFiltered
                .Where(p => bottomSlugs.Contains(p.Category.Slug))
                .OrderByDescending(p => ScoreProductForStylist(p, profile, styleBp, occBp))
                .ThenBy(p => p.EffectivePrice)
                .Take(16)
                .ToList();

            var accessories = sizeFiltered
                .Where(p => p.Category.Slug == "phu-kien")
                .OrderByDescending(p => ScoreAccessoryForStylist(p, profile, styleBp, occBp))
                .ThenBy(p => p.EffectivePrice)
                .Take(12)
                .ToList();

            bool pairingAnchor = anchorProduct != null &&
                Regex.IsMatch(norm, @"\b(phoi voi|mac voi|ket hop voi|mau nay|ao nay|quan nay|chiec nay)\b");

            if (pairingAnchor)
            {
                if (anchorProduct.Category.Slug.StartsWith("ao-"))
                    tops = new List<Product> { anchorProduct };
                else if (anchorProduct.Category.Slug.StartsWith("quan-"))
                    bottoms = new List<Product> { anchorProduct };
                else if (anchorProduct.Category.Slug == "phu-kien")
                    accessories = new List<Product> { anchorProduct };
            }

            // Chọn combo tối ưu (ưu tiên Áo + Quần + Phụ kiện trong tổng ngân sách; nếu ngân sách chật thì Áo + Quần)
            Product bestTop = null, bestBottom = null, bestAcc = null;
            int bestScore = int.MinValue;
            decimal bestTotal = 0m;

            decimal? maxBudget = profile.MaxPrice;
            decimal? minBudget = profile.MinPrice;

            if (wantsAccessory && accessories.Count > 0)
            {
                foreach (var t in tops)
                {
                    int tScore = ScoreProductForStylist(t, profile, styleBp, occBp);
                    foreach (var b in bottoms)
                    {
                        decimal twoTotal = t.EffectivePrice + b.EffectivePrice;
                        if (maxBudget.HasValue && twoTotal >= maxBudget.Value) continue;
                        int bScore = ScoreProductForStylist(b, profile, styleBp, occBp);
                        int colorBonus = ColorHarmonyBonus(t, b, profile.PreferredColor);

                        foreach (var a in accessories)
                        {
                            decimal total = twoTotal + a.EffectivePrice;
                            if (maxBudget.HasValue && total > maxBudget.Value) continue;
                            if (minBudget.HasValue && total < minBudget.Value) continue;

                            int score = tScore + bScore + ScoreAccessoryForStylist(a, profile, styleBp, occBp) + colorBonus + 18;
                            if (score > bestScore || (score == bestScore && total < bestTotal))
                            {
                                bestScore = score;
                                bestTotal = total;
                                bestTop = t;
                                bestBottom = b;
                                bestAcc = a;
                            }
                        }
                    }
                }
            }

            // Fallback: ghép 2 món Áo + Quần nếu không đủ ngân sách cho 3 món
            if (bestTop == null || bestBottom == null)
            {
                bestScore = int.MinValue;
                foreach (var t in tops)
                {
                    int tScore = ScoreProductForStylist(t, profile, styleBp, occBp);
                    foreach (var b in bottoms)
                    {
                        decimal total = t.EffectivePrice + b.EffectivePrice;
                        if (maxBudget.HasValue && total > maxBudget.Value) continue;
                        if (minBudget.HasValue && total < minBudget.Value) continue;

                        int score = tScore + ScoreProductForStylist(b, profile, styleBp, occBp) + ColorHarmonyBonus(t, b, profile.PreferredColor);
                        if (score > bestScore || (score == bestScore && total < bestTotal))
                        {
                            bestScore = score;
                            bestTotal = total;
                            bestTop = t;
                            bestBottom = b;
                            bestAcc = null;
                        }
                    }
                }
            }

            if (bestTop == null || bestBottom == null)
            {
                string budgetNote = maxBudget.HasValue
                    ? " trong mức ngân sách " + FormatMoney(maxBudget.Value)
                    : string.Empty;
                return new OutfitEvaluation
                {
                    Products = new List<Product>(),
                    Reply = string.Format("Hiện kho chưa ghép được trọn bộ áo và quần còn hàng khớp đúng tiêu chí{0}. {1} muốn nới nhẹ ngân sách hay đổi sang kiểu áo/quần khác để {2} chọn lại?",
                        budgetNote, addr.CustomerCap, addr.Self),
                    Suggestions = new List<string>
                    {
                        "Phối đồ đi làm ngân sách 1 triệu",
                        "Combo đi chơi dưới 800k",
                        "Bỏ giới hạn giá và gợi ý lại"
                    },
                    StructuredFacts = new { mode = "outfit_empty", budgetMax = maxBudget }
                };
            }

            var chosen = new List<Product> { bestTop, bestBottom };
            if (bestAcc != null) chosen.Add(bestAcc);

            var sb = new StringBuilder();
            // Tiêu đề ngữ cảnh ngắn gọn, không chào lại
            string contextDesc = BuildOutfitContextHeading(styleBp, occBp, profile);
            sb.AppendFormat("{0} gợi ý set đồ {1}:\n", addr.SelfCap, contextDesc);
            sb.AppendFormat("- **Áo:** {0} ({1}) — {2}\n", bestTop.ProductName, FormatMoney(bestTop.EffectivePrice), ExplainItemChoice(bestTop, profile, styleBp, occBp));
            sb.AppendFormat("- **Quần:** {0} ({1}) — {2}\n", bestBottom.ProductName, FormatMoney(bestBottom.EffectivePrice), ExplainItemChoice(bestBottom, profile, styleBp, occBp));
            if (bestAcc != null)
            {
                sb.AppendFormat("- **Phụ kiện:** {0} ({1}) — {2}\n", bestAcc.ProductName, FormatMoney(bestAcc.EffectivePrice), ExplainItemChoice(bestAcc, profile, styleBp, occBp));
            }

            sb.AppendFormat("**Tổng set ({0} món): {1}**", chosen.Count, FormatMoney(bestTotal));
            if (maxBudget.HasValue)
            {
                decimal remain = maxBudget.Value - bestTotal;
                sb.AppendFormat(" (nằm gọn trong ngân sách {0}, còn dư {1}).", FormatMoney(maxBudget.Value), FormatMoney(remain));
            }
            else
            {
                sb.Append(".");
            }

            if (bestAcc == null && maxBudget.HasValue && accessories.Count > 0)
            {
                var cheapestAcc = accessories.OrderBy(a => a.EffectivePrice).First();
                sb.AppendFormat("\nVới mức ngân sách này, {0} ưu tiên trọn bộ áo và quần chất lượng trước; nếu muốn thêm phụ kiện như {1} ({2}), tổng sẽ nhích lên nhẹ.",
                    addr.Self, cheapestAcc.ProductName, FormatMoney(cheapestAcc.EffectivePrice));
            }

            string tip = occBp != null ? occBp.StylingTip
                : styleBp != null ? "Giữ bảng màu xoay quanh " + styleBp.Palette + " và điểm thêm " + styleBp.AccessoryTip + " sẽ ra đúng chất " + styleBp.DisplayName + "."
                : "Phối thêm giày tối giản cùng tông màu chủ đạo để tổng thể liền mạch hơn.";
            sb.Append("\n" + tip);

            if (!profile.HeightCm.HasValue && !profile.WeightKg.HasValue)
            {
                sb.AppendFormat("\nNếu {0} muốn chốt luôn size cho set này, nhắn {1} chiều cao và cân nặng nhé.", addr.Customer, addr.Self);
            }

            return new OutfitEvaluation
            {
                Products = chosen,
                TotalAmount = bestTotal,
                IncludesAccessory = bestAcc != null,
                Reply = sb.ToString().Trim(),
                Suggestions = new List<string>
                {
                    "So sánh 2 mẫu đầu giúp mình",
                    "Đổi sang phong cách Old Money",
                    "Tư vấn size cho set này"
                },
                StructuredFacts = new
                {
                    mode = "outfit_combo",
                    style = styleBp?.DisplayName,
                    occasion = occBp?.DisplayName,
                    bodyShape = GetBodyShapeDisplayName(profile.BodyShape),
                    budgetMaxVnd = maxBudget,
                    totalVnd = bestTotal,
                    includesAccessory = bestAcc != null,
                    items = chosen.Select(p => new
                    {
                        id = p.ProductID,
                        role = p.Category.Slug.StartsWith("ao-") ? "Áo" : p.Category.Slug.StartsWith("quan-") ? "Quần" : "Phụ kiện",
                        name = p.ProductName,
                        priceVnd = p.EffectivePrice,
                        colors = GetInStockColors(p),
                        sizes = GetInStockSizes(p),
                        reason = ExplainItemChoice(p, profile, styleBp, occBp)
                    }).ToList(),
                    stylingTip = tip
                }
            };
        }

        internal static ComparisonEvaluation BuildComparison(StylistProfile profile, List<Product> productsToCompare)
        {
            var addr = GetAddressing(profile);
            if (productsToCompare == null || productsToCompare.Count < 2)
            {
                return new ComparisonEvaluation
                {
                    Products = productsToCompare ?? new List<Product>(),
                    Reply = string.Format("Để so sánh sát nhất, {0} cần ít nhất 2 mẫu. {1} có thể chọn 2 mẫu trong danh sách gần nhất (ví dụ: “so sánh mẫu 1 và mẫu 2”) hoặc nêu loại sản phẩm đang phân vân nhé.",
                        addr.Self, addr.CustomerCap),
                    Suggestions = new List<string>
                    {
                        "So sánh áo sơ mi Oxford và sơ mi Linen",
                        "So sánh quần tây Sidetab và quần tây Smart",
                        "Gợi ý 2 mẫu áo khoác đi làm"
                    },
                    StructuredFacts = new { mode = "compare_need_items" }
                };
            }

            var items = productsToCompare.Take(3).ToList();
            var sb = new StringBuilder();
            sb.AppendFormat("{0} so sánh nhanh ưu và điểm cần cân nhắc của {1} mẫu này:\n", addr.SelfCap, items.Count);

            var structuredItems = new List<object>();
            var comparisonRows = new List<ComparisonItemSummary>();
            for (int i = 0; i < items.Count; i++)
            {
                var p = items[i];
                string pros = ExtractPros(p);
                string cons = ExtractCons(p, items);
                string bestFor = ExtractBestFor(p);
                string priceText = FormatMoney(p.EffectivePrice) + (p.HasSale ? " (-" + p.DiscountPercent + "%)" : string.Empty);
                sb.AppendFormat("\n{0}. **{1}** — {2}{3}\n",
                    i + 1,
                    p.ProductName,
                    FormatMoney(p.EffectivePrice),
                    p.HasSale ? " (đang giảm " + p.DiscountPercent + "%)" : string.Empty);
                sb.AppendFormat("   - Ưu điểm: {0}\n", pros);
                sb.AppendFormat("   - Cân nhắc: {0}\n", cons);

                comparisonRows.Add(new ComparisonItemSummary
                {
                    Id = p.ProductID,
                    Name = p.ProductName,
                    PriceText = priceText,
                    Pros = pros,
                    Cons = cons,
                    BestFor = bestFor
                });

                structuredItems.Add(new
                {
                    id = p.ProductID,
                    name = p.ProductName,
                    category = p.Category?.CategoryName,
                    priceVnd = p.EffectivePrice,
                    hasSale = p.HasSale,
                    discountPercent = p.DiscountPercent,
                    colors = GetInStockColors(p),
                    sizes = GetInStockSizes(p),
                    pros,
                    cons,
                    bestFor
                });
            }

            // Chốt gợi ý dựa theo ưu tiên của khách
            var cheaper = items.OrderBy(p => p.EffectivePrice).First();
            var dressier = items.OrderByDescending(p => ScoreFormality(p)).First();
            var moreRelaxed = items.FirstOrDefault(p => p.ProductID != dressier.ProductID) ?? items.Last();
            sb.Append("\n**Gợi ý chọn nhanh:** ");
            if (dressier.ProductID != cheaper.ProductID)
            {
                sb.AppendFormat("Nếu {0} ưu tiên vẻ chỉn chu, đứng phom cho công sở hay gặp gỡ quan trọng thì chọn **{1}**; còn nếu muốn dễ mặc hằng ngày và tối ưu ngân sách hơn thì **{2}** hợp lý hơn.",
                    addr.Customer, dressier.ProductName, cheaper.ProductName);
            }
            else if (moreRelaxed.ProductID != dressier.ProductID)
            {
                sb.AppendFormat("**{0}** đang nhỉnh hơn về mức giá và độ chỉn chu, phù hợp {1}; còn nếu {2} ưu tiên sự thoáng nhẹ, thoải mái cho {3} thì **{4}** đáng cân nhắc hơn.",
                    dressier.ProductName, ExtractBestFor(dressier), addr.Customer, ExtractBestFor(moreRelaxed), moreRelaxed.ProductName);
            }
            else
            {
                sb.AppendFormat("**{0}** đang cân bằng tốt cả về mức giá lẫn tính ứng dụng.", cheaper.ProductName);
            }

            sb.AppendFormat(" {0} dự định mặc chủ yếu cho dịp nào để {1} chốt giúp một mẫu nhé?", addr.CustomerCap, addr.Self);

            return new ComparisonEvaluation
            {
                Products = items,
                Rows = comparisonRows,
                Reply = sb.ToString().Trim(),
                Suggestions = new List<string>
                {
                    "Phối đồ với mẫu thứ 1",
                    "Phối đồ với mẫu thứ 2",
                    "Kiểm tra size còn hàng mẫu thứ 1"
                },
                StructuredFacts = new
                {
                    mode = "compare_products",
                    items = structuredItems,
                    style = GetStyleDisplayName(profile.StyleKey),
                    occasion = GetOccasionDisplayName(profile.OccasionKey)
                }
            };
        }

        internal static ConsultationEvaluation BuildConsultation(
            StylistProfile profile,
            List<Product> inStockProducts,
            string norm)
        {
            var addr = GetAddressing(profile);

            // 1. Xử lý khách khó tính / chê đắt / chưa ưng mẫu
            if (profile.CustomerMood == "price-sensitive")
            {
                var affordable = inStockProducts
                    .Where(p => p.EffectivePrice <= (profile.MaxPrice ?? 350000m))
                    .OrderByDescending(p => p.Category.Slug != "phu-kien" ? 1 : 0)
                    .ThenByDescending(p => p.HasSale ? p.DiscountPercent : 0)
                    .ThenBy(p => p.EffectivePrice)
                    .Take(4)
                    .ToList();

                var sbPrice = new StringBuilder();
                sbPrice.AppendFormat("{0} hiểu, chọn đồ vừa tầm ngân sách mà vẫn bền dáng mới là đáng tiền. ", addr.SelfCap);
                if (affordable.Count > 0)
                {
                    sbPrice.AppendFormat("{0} lọc ra vài mẫu dễ mặc, chất ổn và đang có mức giá mềm hơn để {1} xem qua — không cần chọn ngay nếu chưa thật sự ưng:\n", addr.SelfCap, addr.Customer);
                    foreach (var p in affordable.Take(3))
                    {
                        sbPrice.AppendFormat("- **{0}** ({1}): {2}\n", p.ProductName, FormatMoney(p.EffectivePrice), ExplainItemChoice(p, profile, null, null));
                    }
                }
                sbPrice.AppendFormat("{0} muốn giới hạn ngân sách khoảng bao nhiêu cho mỗi món hoặc cả set để {1} lọc đúng tầm giá hơn?", addr.CustomerCap, addr.Self);

                return new ConsultationEvaluation
                {
                    Products = affordable,
                    Reply = sbPrice.ToString().Trim(),
                    Suggestions = new List<string>
                    {
                        "Tìm áo dưới 250k",
                        "Sản phẩm đang giảm giá sâu",
                        "Combo áo quần dưới 700k"
                    },
                    StructuredFacts = new { mode = "price_sensitive_care", products = ToFacts(affordable) }
                };
            }

            if (profile.CustomerMood == "difficult")
            {
                var cleanMinimal = inStockProducts
                    .OrderByDescending(p => ScoreProductForStylist(p, profile, Styles["minimalist"], null))
                    .Take(3)
                    .ToList();

                string reply = string.Format(
                    "{0} ghi nhận góp ý của {1} — gu ăn mặc rất cá nhân nên chưa ưng những gợi ý trước là chuyện hoàn toàn bình thường. " +
                    "Để không làm mất thời gian của {1}, {1} chỉ cần nói giúp 1 điểm {1} không thích (ví dụ: phom rộng quá, màu sáng quá hay cần chất vải đứng hơn) và dịp sắp mặc, {0} sẽ đổi hướng sát gu hơn ngay.",
                    addr.SelfCap, addr.Customer);

                return new ConsultationEvaluation
                {
                    Products = cleanMinimal,
                    Reply = reply,
                    Suggestions = new List<string>
                    {
                        "Mình thích đồ tối giản, màu trầm",
                        "Gợi ý đồ đứng phom, không rộng thùng thình",
                        "Đổi sang phong cách Hollywood"
                    },
                    StructuredFacts = new { mode = "difficult_customer_care", products = ToFacts(cleanMinimal) }
                };
            }

            // 2. Xử lý khách chưa biết mua gì / đang phân vân
            if (profile.CustomerMood == "undecided" && string.IsNullOrEmpty(profile.StyleKey) && string.IsNullOrEmpty(profile.OccasionKey))
            {
                var versatile = PickVersatileStarters(inStockProducts);
                var sbUnd = new StringBuilder();
                sbUnd.AppendFormat("Chưa chốt được mua gì cũng rất dễ gỡ — thay vì xem dàn trải, {0} gợi ý thu gọn về 3 món nền dễ mặc nhất trong tủ đồ nam:\n", addr.Self);
                foreach (var p in versatile.Take(3))
                {
                    sbUnd.AppendFormat("- **{0}** ({1}): {2}\n", p.ProductName, FormatMoney(p.EffectivePrice), ExplainItemChoice(p, profile, null, null));
                }
                sbUnd.AppendFormat("\n{0} đang cần đồ cho dịp nào nhiều nhất (đi học, đi làm, hẹn hò hay đi chơi cuối tuần) và ngân sách dự kiến tầm bao nhiêu?", addr.CustomerCap);

                return new ConsultationEvaluation
                {
                    Products = versatile,
                    Reply = sbUnd.ToString().Trim(),
                    Suggestions = new List<string>
                    {
                        "Mình cần đồ đi làm gọn gàng",
                        "Tư vấn phong cách Smart Casual",
                        "Combo đi chơi dưới 900k"
                    },
                    StructuredFacts = new { mode = "undecided_guidance", products = ToFacts(versatile) }
                };
            }

            // 3. Tư vấn phối màu & phụ kiện
            if (IsColorOrAccessoryQuestion(norm))
            {
                return BuildColorAccessoryAdvice(profile, inStockProducts, norm);
            }

            // 4. Tư vấn chuyên sâu theo 7 phong cách
            if (!string.IsNullOrEmpty(profile.StyleKey) && Styles.TryGetValue(profile.StyleKey, out var styleBp))
            {
                var matched = inStockProducts
                    .Where(p => string.IsNullOrEmpty(profile.Size) || p.Category.Slug == "phu-kien" || HasVariant(p, null, profile.Size))
                    .OrderByDescending(p => ScoreProductForStylist(p, profile, styleBp, null))
                    .ThenByDescending(p => p.IsFeatured ? 1 : 0)
                    .Take(4)
                    .ToList();

                var sbStyle = new StringBuilder();
                sbStyle.AppendFormat("Phong cách **{0}** nổi bật ở {1}.\n", styleBp.DisplayName, styleBp.Summary);
                sbStyle.AppendFormat("- Bảng màu chuẩn: {0}.\n", styleBp.Palette);
                sbStyle.AppendFormat("- Phụ kiện gợi ý: {0}.\n", styleBp.AccessoryTip);

                if (matched.Count > 0)
                {
                    sbStyle.AppendFormat("\nMột vài mẫu đúng tinh thần {0} đang có sẵn tại NOVA.VN:\n", styleBp.DisplayName);
                    foreach (var p in matched.Take(3))
                    {
                        sbStyle.AppendFormat("- **{0}** ({1}): {2}\n", p.ProductName, FormatMoney(p.EffectivePrice), ExplainItemChoice(p, profile, styleBp, null));
                    }
                }

                if (!string.IsNullOrEmpty(profile.BodyShape))
                {
                    sbStyle.Append("\n" + BuildBodyShapeNote(profile.BodyShape, addr));
                }

                sbStyle.AppendFormat("\n{0} muốn {1} ghép luôn trọn bộ áo, quần và phụ kiện theo phong cách {2} trong một mức ngân sách cụ thể không?",
                    addr.CustomerCap, addr.Self, styleBp.DisplayName);

                return new ConsultationEvaluation
                {
                    Products = matched,
                    Reply = sbStyle.ToString().Trim(),
                    Suggestions = new List<string>
                    {
                        "Ghép combo " + styleBp.DisplayName + " dưới 1.2 triệu",
                        "So sánh mẫu 1 và mẫu 2",
                        "Tư vấn size 1m72 65kg"
                    },
                    StructuredFacts = new
                    {
                        mode = "style_consultation",
                        style = styleBp.DisplayName,
                        palette = styleBp.Palette,
                        accessoryTip = styleBp.AccessoryTip,
                        bodyShape = GetBodyShapeDisplayName(profile.BodyShape),
                        products = ToFacts(matched)
                    }
                };
            }

            // 5. Tư vấn theo vóc dáng
            if (!string.IsNullOrEmpty(profile.BodyShape))
            {
                var matched = inStockProducts
                    .OrderByDescending(p => ScoreProductForStylist(p, profile, null, null))
                    .Take(4)
                    .ToList();

                var sbBody = new StringBuilder();
                sbBody.AppendLine(BuildBodyShapeNote(profile.BodyShape, addr));
                if (matched.Count > 0)
                {
                    sbBody.AppendLine("\nCác mẫu hợp tôn dáng đang có sẵn:");
                    foreach (var p in matched.Take(3))
                    {
                        sbBody.AppendFormat("- **{0}** ({1}): {2}\n", p.ProductName, FormatMoney(p.EffectivePrice), ExplainItemChoice(p, profile, null, null));
                    }
                }
                sbBody.AppendFormat("\n{0} cho {1} biết thêm dịp mặc (đi làm, đi học, hẹn hò...) và mức ngân sách dự kiến để {1} phối trọn bộ nhé.",
                    addr.CustomerCap, addr.Self);

                return new ConsultationEvaluation
                {
                    Products = matched,
                    Reply = sbBody.ToString().Trim(),
                    Suggestions = new List<string>
                    {
                        "Phối đồ đi làm hợp dáng này",
                        "Phối đồ hẹn hò dưới 1 triệu",
                        "Tư vấn phong cách Minimalist"
                    },
                    StructuredFacts = new
                    {
                        mode = "body_shape_consultation",
                        bodyShape = GetBodyShapeDisplayName(profile.BodyShape),
                        products = ToFacts(matched)
                    }
                };
            }

            // 6. Tư vấn chung (phân vân nhẹ hoặc hỏi gợi ý mở)
            var picks = PickVersatileStarters(inStockProducts);
            return new ConsultationEvaluation
            {
                Products = picks,
                Reply = string.Format(
                    "Để {0} tư vấn đúng gu thay vì gợi ý chung chung, {1} chia sẻ giúp 1–2 ý: dịp {1} sắp mặc (đi học, đi làm, hẹn hò, dự tiệc, du lịch hay gặp đối tác) và phong cách {1} thích (tối giản, Hàn Quốc, Old Money, Streetwear, Smart Casual, Vintage hay Hollywood)?",
                    addr.Self, addr.Customer),
                Suggestions = new List<string>
                {
                    "Phối đồ đi làm phong cách Old Money",
                    "Combo hẹn hò phong cách Hollywood dưới 1.5tr",
                    "Gợi ý đồ đi học phong cách Hàn Quốc"
                },
                StructuredFacts = new { mode = "open_stylist_consultation", products = ToFacts(picks) }
            };
        }

        private static ConsultationEvaluation BuildColorAccessoryAdvice(StylistProfile profile, List<Product> inStockProducts, string norm)
        {
            var addr = GetAddressing(profile);
            var sb = new StringBuilder();

            if (!string.IsNullOrEmpty(profile.SkinTone))
            {
                if (profile.SkinTone == "ngam")
                {
                    sb.AppendLine("Với **da ngăm**, tông trắng kem, be cát, xanh navy, xanh rêu, xám khói và nâu đất sẽ làm da sáng và khỏe khoắn hơn hẳn so với màu neon hay trắng tinh quá gắt.");
                }
                else
                {
                    sb.AppendLine("Với **da sáng**, bảng màu linh hoạt từ đen tuyền, xanh navy, đỏ rượu đến xám charcoal và be cát — chỉ nên tránh mặc nguyên cây màu quá nhạt dễ bị nhợt.");
                }
            }
            else if (!string.IsNullOrEmpty(profile.PreferredColor))
            {
                sb.AppendLine(BuildColorPairingFormula(profile.PreferredColor));
            }
            else
            {
                sb.AppendLine("Công thức phối màu dễ áp dụng nhất là **tối đa 3 tông màu (60–30–10)**: 1 màu trung tính làm nền (đen, trắng kem, navy, xám), 1 màu bổ trợ (be cát, nâu, xanh nhạt) và 1 điểm nhấn nhỏ từ phụ kiện.");
            }

            bool asksAccessories = Regex.IsMatch(norm, @"\b(phu kien|that lung|kinh|tui|non|mu|balo|vi|tat|vo|khan)\b");
            List<Product> picks;
            if (asksAccessories)
            {
                picks = inStockProducts
                    .Where(p => p.Category.Slug == "phu-kien")
                    .OrderByDescending(p => ScoreAccessoryForStylist(p, profile,
                        !string.IsNullOrEmpty(profile.StyleKey) && Styles.ContainsKey(profile.StyleKey) ? Styles[profile.StyleKey] : null,
                        !string.IsNullOrEmpty(profile.OccasionKey) && Occasions.ContainsKey(profile.OccasionKey) ? Occasions[profile.OccasionKey] : null))
                    .Take(4)
                    .ToList();
                sb.AppendLine("\nGợi ý phụ kiện dễ nâng tầm set đồ đang có sẵn:");
            }
            else
            {
                var accSample = inStockProducts.Where(p => p.Category.Slug == "phu-kien").Take(2).ToList();
                var apparelSample = inStockProducts
                    .Where(p => p.Category.Slug != "phu-kien" && (string.IsNullOrEmpty(profile.PreferredColor) || HasVariant(p, profile.PreferredColor, null)))
                    .Take(2)
                    .ToList();
                picks = apparelSample.Concat(accSample).Take(4).ToList();
                sb.AppendLine("\nGợi ý mẫu và phụ kiện phối hợp dễ ứng dụng:");
            }

            foreach (var p in picks.Take(3))
            {
                sb.AppendFormat("- **{0}** ({1}): {2}\n", p.ProductName, FormatMoney(p.EffectivePrice), ExplainItemChoice(p, profile, null, null));
            }

            sb.AppendFormat("\n{0} đang muốn phối cùng món đồ sẵn có nào (ví dụ quần đen, jeans xanh hay sơ mi trắng) để {1} lên bảng màu cụ thể hơn?", addr.CustomerCap, addr.Self);

            return new ConsultationEvaluation
            {
                Products = picks,
                Reply = sb.ToString().Trim(),
                Suggestions = new List<string>
                {
                    "Phối đồ với quần tây đen đi làm",
                    "Chọn phụ kiện phong cách Old Money",
                    "Combo áo quần phụ kiện dưới 1 triệu"
                },
                StructuredFacts = new
                {
                    mode = "color_accessory_advice",
                    skinTone = profile.SkinTone,
                    preferredColor = profile.PreferredColor,
                    products = ToFacts(picks)
                }
            };
        }

        private static string BuildColorPairingFormula(string color)
        {
            string c = Normalize(color);
            if (c.Contains("den"))
                return "**Màu đen** dễ phối nhất với trắng kem, xám khói (tối giản hiện đại), hoặc be cát/nâu da (ấm áp, sang). Thêm thắt lưng da hoặc kính mát gọng vuông sẽ tạo điểm nhấn gọn mắt.";
            if (c.Contains("trang") || c.Contains("kem"))
                return "**Trắng / Trắng kem** rất ăn ý với xanh navy (Old Money), xám charcoal (đi làm) hoặc denim xanh/nâu đất (Hàn Quốc, Vintage).";
            if (c.Contains("navy") || c.Contains("xanh"))
                return "**Xanh Navy / Xanh** phối chuẩn nhất với trắng kem, be cát và xám nhạt; đi cùng phụ kiện da nâu hoặc đen đều rất lịch lãm.";
            if (c.Contains("be") || c.Contains("nau"))
                return "**Be / Nâu** rất hợp phối đồng tông đất (kem – be – nâu) hoặc tương phản nhẹ với trắng, đen và xanh rêu — chuẩn chất Hàn Quốc, Vintage và Old Money.";
            if (c.Contains("xam"))
                return "**Màu xám** cực dễ mặc kiểu Monochrome với đen và trắng kem, hoặc phối cùng xanh navy để trông thanh lịch và hiện đại hơn.";
            return "Với tông **" + color + "**, nên ghép cùng 1–2 màu trung tính như đen, trắng kem hoặc xám để tổng thể hài hòa, tránh bị rối mắt.";
        }

        private static string BuildBodyShapeNote(string bodyShape, AddressingPair addr)
        {
            switch (bodyShape)
            {
                case "gay":
                    return string.Format("Với dáng mảnh/gầy, {0} nên ưu tiên chất liệu đứng phom (cotton 250–280GSM, oxford, dệt kim) và gam sáng trung tính (trắng kem, be cát, xám sáng); có thể khoác nhẹ overshirt hoặc cardigan để vai trông đầy đặn hơn.", addr.Customer);
                case "day-dan":
                    return string.Format("Với dáng đầy đặn/có bụng, {0} nên chọn phom suông vừa (regular/relaxed), vai gọn, tông màu trầm (đen, navy, charcoal, rêu) và cổ mở/polo để phần thân trên trông thanh thoát hơn.", addr.Customer);
                case "vai-rong":
                    return string.Format("Với dáng vai rộng/tập gym, {0} rất hợp áo polo dệt kim, henley hoặc sơ mi tối giản vừa vai cùng chất vải có độ co giãn nhẹ để tôn vóc dáng mà không bị kích nách.", addr.Customer);
                case "thap":
                    return string.Format("Để tối ưu tỷ lệ chiều cao, {0} nên ưu tiên áo độ dài vừa hông (phom gọn hoặc boxy), quần ống đứng vừa phải và phối đồng tông hoặc tương phản nhẹ để kéo dài dáng chân.", addr.Customer);
                case "cao":
                    return string.Format("Với lợi thế chiều cao, {0} mặc rất đẹp các set layering (sơ mi khoác ngoài, blazer, áo khoác da) kết hợp quần ống suông hoặc xếp ly tạo tổng thể cân đối.", addr.Customer);
                default:
                    return string.Format("Với dáng cân đối, {0} dễ thử hầu hết các phom từ gọn gàng đến relaxed tùy hoàn cảnh.", addr.Customer);
            }
        }

        internal static string ExplainItemChoice(Product product, StylistProfile profile, StyleBlueprint styleBp, OccasionBlueprint occBp)
        {
            string nameNorm = Normalize(product.ProductName + " " + product.Description);
            var reasons = new List<string>();

            if (nameNorm.Contains("khong nhan") || nameNorm.Contains("khang khuan") || nameNorm.Contains("bamboo"))
                reasons.Add("vải thoáng, ít nhăn giữ vẻ chỉn chu cả ngày");
            else if (nameNorm.Contains("linen") || nameNorm.Contains("cooltouch") || nameNorm.Contains("airflow"))
                reasons.Add("chất liệu nhẹ mát, dễ chịu khi mặc lâu");
            else if (nameNorm.Contains("280gsm") || nameNorm.Contains("250gsm") || nameNorm.Contains("heavyweight"))
                reasons.Add("vải dày đứng phom, lên dáng gọn đẹp");
            else if (nameNorm.Contains("da biker") || nameNorm.Contains("da den") || nameNorm.Contains("da lon") || nameNorm.Contains("suede"))
                reasons.Add("tạo điểm nhấn nam tính, sắc nét chuẩn khí chất điện ảnh");
            else if (nameNorm.Contains("gurkha") || nameNorm.Contains("sidetab"))
                reasons.Add("cạp quần cắt sắc nét giúp tôn tỷ lệ chân và gọn vòng eo");
            else if (nameNorm.Contains("det kim") || nameNorm.Contains("cardigan"))
                reasons.Add("bề mặt dệt kim mịn đứng phom, sang trọng kín đáo");
            else if (nameNorm.Contains("jeans") || nameNorm.Contains("denim"))
                reasons.Add("chất denim đứng dáng, co giãn gọn chân dễ di chuyển");
            else if (nameNorm.Contains("lung thun") || nameNorm.Contains("co gian") || nameNorm.Contains("chong tuot"))
                reasons.Add("mặc thoải mái khi ngồi lâu mà vẫn giữ dáng lịch sự");
            else if (nameNorm.Contains("that lung") || nameNorm.Contains("vi da") || nameNorm.Contains("cardholder"))
                reasons.Add("hoàn thiện chi tiết gọn gàng, tăng độ chỉn chu cho tổng thể");
            else if (nameNorm.Contains("kinh"))
                reasons.Add("tạo điểm nhấn sắc nét cho gương mặt và tổng thể set đồ");
            else if (nameNorm.Contains("balo") || nameNorm.Contains("messenger") || nameNorm.Contains("tote") || nameNorm.Contains("tui deo"))
                reasons.Add("tiện đựng đồ hằng ngày mà vẫn hài hòa phom trang phục");
            else if (nameNorm.Contains("non") || nameNorm.Contains("bucket") || nameNorm.Contains("beanie"))
                reasons.Add("thêm điểm nhấn trẻ trung và hữu ích khi ra ngoài");
            else
                reasons.Add("phom dễ mặc, dễ phối linh hoạt nhiều hoàn cảnh");

            if (styleBp != null && styleBp.ProductTokens.Any(t => nameNorm.Contains(t)))
                reasons.Add("đúng tinh thần " + styleBp.DisplayName);
            else if (occBp != null)
                reasons.Add("hợp không khí " + occBp.DisplayName);
            else if (profile?.BodyShape == "day-dan" && (nameNorm.Contains("suong") || nameNorm.Contains("den") || nameNorm.Contains("navy") || nameNorm.Contains("relaxed")))
                reasons.Add("che khuyết điểm vòng eo tự nhiên");
            else if (profile?.BodyShape == "gay" && (nameNorm.Contains("280gsm") || nameNorm.Contains("boxy") || nameNorm.Contains("oxford") || nameNorm.Contains("overshirt")))
                reasons.Add("giúp phần vai và thân trên đầy đặn hơn");

            return string.Join(", ", reasons.Take(2)) + ".";
        }

        private static string ExtractPros(Product p)
        {
            string text = Normalize(p.ProductName + " " + p.Description);
            var pros = new List<string>();
            if (text.Contains("khong nhan") || text.Contains("chong nhan")) pros.Add("ít nhăn, dễ bảo quản");
            if (text.Contains("co gian") || text.Contains("lung thun") || text.Contains("thoang")) pros.Add("mặc thoáng và cử động thoải mái");
            if (text.Contains("280gsm") || text.Contains("250gsm") || text.Contains("heavyweight") || text.Contains("oxford") || text.Contains("tailored"))
                pros.Add("đứng phom, bền dáng");
            if (text.Contains("linen") || text.Contains("cooltouch") || text.Contains("bamboo"))
                pros.Add("mát da, hợp thời tiết nóng ẩm");
            if (p.HasSale) pros.Add("đang ưu đãi giảm " + p.DiscountPercent + "%");

            var colors = GetInStockColors(p);
            if (colors.Count >= 3) pros.Add("nhiều lựa chọn màu (" + string.Join(", ", colors.Take(3)) + ")");
            if (pros.Count == 0) pros.Add("thiết kế tối giản, dễ phối nhiều dịp");
            return string.Join("; ", pros.Take(2)) + ".";
        }

        private static string ExtractCons(Product p, List<Product> peers)
        {
            string text = Normalize(p.ProductName + " " + p.Description);
            decimal avgPrice = peers.Average(x => x.EffectivePrice);

            if (text.Contains("linen"))
                return "vải linen tự nhiên dễ có nếp nhăn nhẹ nếu cần vẻ cực kỳ phẳng phiu.";
            if (text.Contains("oversize") || text.Contains("baggy") || text.Contains("wide-leg") || text.Contains("jorts"))
                return "phom rộng cá tính, kém phù hợp nếu cần môi trường công sở quá trang trọng.";
            if (text.Contains("slimfit") || text.Contains("form om"))
                return "phom ôm gọn, người thích mặc rộng thoáng nên cân nhắc tăng 1 size.";
            if (text.Contains("da biker") || text.Contains("da den") || text.Contains("hoodie") || text.Contains("heavyweight") || text.Contains("wool"))
                return "chất vải khá dày, hợp trời mát hoặc phòng điều hòa hơn là nắng gắt.";
            if (text.Contains("sidetab") || text.Contains("gurkha") || text.Contains("blazer"))
                return "thiên về vẻ chỉn chu, ít phóng khoáng hơn khi mặc đi chơi suồng sã.";
            if (p.EffectivePrice > avgPrice * 1.15m)
                return "mức giá nhỉnh hơn các mẫu còn lại trong nhóm so sánh.";
            return "thiết kế hướng cơ bản nên cần thêm phụ kiện nếu muốn tạo điểm nhấn nổi bật.";
        }

        private static string ExtractBestFor(Product p)
        {
            string text = Normalize(p.ProductName + " " + p.Description);
            if (text.Contains("oxford") || text.Contains("bamboo") || text.Contains("sidetab") || text.Contains("office") || text.Contains("blazer"))
                return "đi làm, gặp đối tác, dự tiệc";
            if (text.Contains("linen") || text.Contains("cuban") || text.Contains("short"))
                return "du lịch, hẹn hò cuối tuần";
            if (text.Contains("oversize") || text.Contains("hoodie") || text.Contains("baggy") || text.Contains("cargo"))
                return "đi học, dạo phố, streetwear";
            return "mặc linh hoạt hằng ngày";
        }

        private static int ScoreFormality(Product p)
        {
            string text = Normalize(p.ProductName + " " + p.Description + " " + (p.Category?.Slug ?? ""));
            int score = 0;
            if (text.Contains("blazer") || text.Contains("suit") || text.Contains("gurkha") || text.Contains("sidetab")) score += 5;
            if (text.Contains("quan-tay") || text.Contains("ao-so-mi") || text.Contains("oxford") || text.Contains("bamboo")) score += 3;
            if (text.Contains("polo") || text.Contains("cardigan") || text.Contains("tailored")) score += 2;
            if (text.Contains("oversize") || text.Contains("graphic") || text.Contains("short") || text.Contains("jorts")) score -= 2;
            return score;
        }

        private static int ScoreProductForStylist(Product p, StylistProfile profile, StyleBlueprint styleBp, OccasionBlueprint occBp)
        {
            string text = Normalize(p.ProductName + " " + p.Description + " " + (p.Category?.Slug ?? ""));
            int score = p.IsFeatured ? 3 : 0;
            if (p.HasSale) score += 1;

            if (styleBp != null)
            {
                foreach (var token in styleBp.ProductTokens)
                {
                    if (text.Contains(token)) score += 16;
                }
                if (styleBp.PreferredTopSlugs.Contains(p.Category.Slug) || styleBp.PreferredBottomSlugs.Contains(p.Category.Slug))
                    score += 4;
            }

            if (occBp != null)
            {
                foreach (var token in occBp.ProductTokens)
                {
                    if (text.Contains(token)) score += 7;
                }
                if (occBp.TopSlugs.Contains(p.Category.Slug) || occBp.BottomSlugs.Contains(p.Category.Slug))
                    score += 3;
            }

            if (!string.IsNullOrEmpty(profile?.PreferredColor) && HasVariant(p, profile.PreferredColor, null))
                score += 6;

            if (profile?.BodyShape == "gay" && (text.Contains("280gsm") || text.Contains("250gsm") || text.Contains("boxy") || text.Contains("oxford") || text.Contains("overshirt") || text.Contains("cardigan")))
                score += 5;
            if (profile?.BodyShape == "day-dan" && (text.Contains("suong") || text.Contains("relaxed") || text.Contains("lung thun") || text.Contains("den") || text.Contains("navy") || text.Contains("charcoal")))
                score += 5;
            if (profile?.BodyShape == "vai-rong" && (text.Contains("co gian") || text.Contains("cooltouch") || text.Contains("polo") || text.Contains("henley")))
                score += 5;
            if (profile?.BodyShape == "thap" && (text.Contains("boxy") || text.Contains("cropped") || text.Contains("slimfit") || text.Contains("ong dung")))
                score += 5;

            if (profile?.FitPreference == "om" && (text.Contains("slim") || text.Contains("form om") || text.Contains("tailored")))
                score += 4;
            if (profile?.FitPreference == "rong" && (text.Contains("oversize") || text.Contains("boxy") || text.Contains("rong") || text.Contains("baggy") || text.Contains("wide-leg")))
                score += 4;

            return score;
        }

        private static int ScoreAccessoryForStylist(Product p, StylistProfile profile, StyleBlueprint styleBp, OccasionBlueprint occBp)
        {
            string text = Normalize(p.ProductName + " " + p.Description);
            int score = p.IsFeatured ? 2 : 0;
            if (styleBp != null)
            {
                foreach (var token in styleBp.AccessoryTokens)
                    if (text.Contains(token)) score += 14;
            }
            if (occBp != null)
            {
                foreach (var token in occBp.AccessoryTokens)
                    if (text.Contains(token)) score += 8;
            }
            if (!string.IsNullOrEmpty(profile?.PreferredColor) && HasVariant(p, profile.PreferredColor, null))
                score += 4;
            return score;
        }

        private static int ColorHarmonyBonus(Product top, Product bottom, string preferredColor)
        {
            int bonus = 0;
            if (!string.IsNullOrEmpty(preferredColor))
            {
                if (HasVariant(top, preferredColor, null) || HasVariant(bottom, preferredColor, null))
                    bonus += 6;
            }
            var topColors = GetInStockColors(top).Select(Normalize).ToList();
            var botColors = GetInStockColors(bottom).Select(Normalize).ToList();
            if (topColors.Any(c => c.Contains("trang") || c.Contains("kem") || c.Contains("be")) &&
                botColors.Any(c => c.Contains("den") || c.Contains("navy") || c.Contains("xam") || c.Contains("xanh")))
            {
                bonus += 4;
            }
            return bonus;
        }

        private static List<string> DetermineSlugs(List<string> explicitSlugs, string prefix, string[] occSlugs, string[] styleSlugs, string[] defaults)
        {
            var explicitMatch = explicitSlugs?.Where(s => s.StartsWith(prefix)).ToList();
            if (explicitMatch != null && explicitMatch.Count > 0) return explicitMatch;
            var result = new List<string>();
            if (occSlugs != null) result.AddRange(occSlugs.Where(s => s.StartsWith(prefix)));
            if (styleSlugs != null) result.AddRange(styleSlugs.Where(s => s.StartsWith(prefix)));
            if (result.Count == 0) result.AddRange(defaults);
            return result.Distinct().ToList();
        }

        private static string BuildOutfitContextHeading(StyleBlueprint styleBp, OccasionBlueprint occBp, StylistProfile profile)
        {
            var parts = new List<string>();
            if (occBp != null) parts.Add("dịp **" + occBp.DisplayName + "**");
            if (styleBp != null) parts.Add("phong cách **" + styleBp.DisplayName + "**");
            if (!string.IsNullOrEmpty(profile.BodyShape)) parts.Add("hợp " + GetBodyShapeDisplayName(profile.BodyShape));
            return parts.Count > 0 ? string.Join(", ", parts) : "gọn gàng, dễ ứng dụng";
        }

        private static List<Product> PickVersatileStarters(List<Product> inStockProducts)
        {
            var result = new List<Product>();
            string[] starterSlugs = { "ao-so-mi", "ao-thun", "quan-tay", "quan-jeans" };
            foreach (var slug in starterSlugs)
            {
                var item = inStockProducts
                    .Where(p => p.Category.Slug == slug)
                    .OrderByDescending(p => p.IsFeatured ? 1 : 0)
                    .ThenBy(p => p.EffectivePrice)
                    .FirstOrDefault();
                if (item != null) result.Add(item);
            }
            return result.Take(3).ToList();
        }

        private static List<object> ToFacts(IEnumerable<Product> products)
        {
            return (products ?? Enumerable.Empty<Product>()).Select(p => (object)new
            {
                id = p.ProductID,
                name = p.ProductName,
                category = p.Category?.CategoryName,
                priceVnd = p.EffectivePrice,
                hasSale = p.HasSale,
                discountPercent = p.DiscountPercent,
                colors = GetInStockColors(p),
                sizes = GetInStockSizes(p)
            }).ToList();
        }

        private static bool HasVariant(Product p, string color, string size)
        {
            return (p.Variants ?? new List<ProductVariant>()).Any(v =>
            {
                if (v.StockQuantity <= 0) return false;
                if (!string.IsNullOrEmpty(size) && !string.Equals(v.SizeName, size, StringComparison.OrdinalIgnoreCase))
                    return false;
                if (string.IsNullOrEmpty(color)) return true;
                return (" " + Normalize(v.ColorName) + " ").Contains(" " + Normalize(color) + " ");
            });
        }

        private static List<string> GetInStockColors(Product p)
        {
            return (p.Variants ?? new List<ProductVariant>())
                .Where(v => v.StockQuantity > 0 && !string.IsNullOrWhiteSpace(v.ColorName))
                .Select(v => v.ColorName.Trim())
                .Distinct()
                .ToList();
        }

        private static List<string> GetInStockSizes(Product p)
        {
            return (p.Variants ?? new List<ProductVariant>())
                .Where(v => v.StockQuantity > 0 && !string.IsNullOrWhiteSpace(v.SizeName))
                .Select(v => v.SizeName.Trim().ToUpperInvariant())
                .Distinct()
                .OrderBy(SizeRank)
                .ToList();
        }

        private static int RankByHeight(int cm)
        {
            if (cm <= 164) return 1;
            if (cm <= 172) return 2;
            if (cm <= 178) return 3;
            return 4;
        }

        private static int RankByWeight(int kg)
        {
            if (kg <= 56) return 1;
            if (kg <= 65) return 2;
            if (kg <= 74) return 3;
            return 4;
        }

        private static string RankToSize(int rank)
        {
            if (rank <= 1) return "S";
            if (rank == 2) return "M";
            if (rank == 3) return "L";
            return "XL";
        }

        private static int SizeRank(string size)
        {
            int idx = Array.IndexOf(SizeOrder, (size ?? string.Empty).ToUpperInvariant());
            return idx < 0 ? 99 : idx;
        }

        private static string FormatHeight(int cm)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}m{1:00}", cm / 100, cm % 100);
        }

        private static string FormatMoney(decimal amount)
        {
            return amount.ToString("N0", ViCulture) + "₫";
        }

        private static string Capitalize(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return char.ToUpper(text[0], ViCulture) + text.Substring(1);
        }

        internal static string Normalize(string input)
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
    }
}
