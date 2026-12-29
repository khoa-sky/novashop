using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Models;
using NovaShop.Services;

namespace NovaShop
{
    public partial class SiteMaster : MasterPage
    {
        protected global::System.Web.UI.WebControls.PlaceHolder phGuest;
        protected global::System.Web.UI.WebControls.PlaceHolder phUser;
        protected global::System.Web.UI.WebControls.Literal litUserName;
        protected global::System.Web.UI.WebControls.HyperLink lnkAdmin;
        protected global::System.Web.UI.WebControls.LinkButton btnLogout;
        protected global::System.Web.UI.WebControls.Literal litCartCount;
        protected global::System.Web.UI.WebControls.HyperLink lnkAllProducts;
        protected global::System.Web.UI.WebControls.Repeater rptCategories;
        protected global::System.Web.UI.WebControls.HyperLink lnkSaleNav;
        protected global::System.Web.UI.WebControls.Literal litMegaMenus;

        private const string ChevronSvgHtml =
            "<svg xmlns=\"http://www.w3.org/2000/svg\" class=\"nova-mega-chevron hidden lg:inline-block w-3 h-3 shrink-0\" fill=\"none\" viewBox=\"0 0 24 24\" stroke=\"currentColor\" stroke-width=\"1.8\" aria-hidden=\"true\">" +
            "<path stroke-linecap=\"round\" stroke-linejoin=\"round\" d=\"m19.5 8.25-7.5 7.5-7.5-7.5\" />" +
            "</svg>";

        private List<Category> _activeCategories;

        private sealed class MegaLinkItem
        {
            public string Label { get; set; }
            public string SubLabel { get; set; }
            public string Url { get; set; }
        }

        private sealed class MegaColumnGroup
        {
            public string Heading { get; set; }
            public List<MegaLinkItem> Items { get; set; }
        }

        private sealed class MegaCardInfo
        {
            public string Eyebrow { get; set; }
            public string Title { get; set; }
            public string Subtitle { get; set; }
            public string ImageUrl { get; set; }
            public string LinkUrl { get; set; }
        }

        protected string ResolveAssetUrl(string virtualPath)
        {
            string url = ResolveUrl(virtualPath);
            try
            {
                string physical = HostingEnvironment.MapPath(virtualPath);
                if (!string.IsNullOrEmpty(physical) && File.Exists(physical))
                {
                    long stamp = File.GetLastWriteTimeUtc(physical).Ticks;
                    return url + "?v=" + stamp;
                }
            }
            catch
            {
                // Bỏ qua nếu không đọc được timestamp tệp
            }
            return url;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCategories();
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            BindAccountState();
            HighlightStaticNavLinks();
            EnsureMegaMenusRendered();
            litCartCount.Text = CartService.GetTotalQuantity().ToString();
            base.OnPreRender(e);
        }

        private List<Category> GetCachedCategories()
        {
            if (_activeCategories == null)
            {
                _activeCategories = CatalogService.GetActiveCategories() ?? new List<Category>();
            }
            return _activeCategories;
        }

        private void BindCategories()
        {
            var categories = GetCachedCategories();
            rptCategories.DataSource = categories;
            rptCategories.DataBind();
        }

        private void BindAccountState()
        {
            var user = AuthService.GetCurrentUser();
            bool loggedIn = user != null;

            phGuest.Visible = !loggedIn;
            phUser.Visible = loggedIn;

            if (!loggedIn) return;

            litUserName.Text = Server.HtmlEncode(user.FullName ?? string.Empty);
            lnkAdmin.Visible = string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        private void HighlightStaticNavLinks()
        {
            string currentPage = VirtualPathUtility.GetFileName(Request.AppRelativeCurrentExecutionFilePath ?? string.Empty) ?? string.Empty;
            bool isProductsPage = string.Equals(currentPage, "products.aspx", StringComparison.OrdinalIgnoreCase);
            bool hasCat = !string.IsNullOrWhiteSpace(Request.QueryString["cat"]);
            bool isSale = string.Equals(Request.QueryString["sale"], "1", StringComparison.OrdinalIgnoreCase);

            bool allActive = isProductsPage && !hasCat && !isSale;
            lnkAllProducts.CssClass = allActive
                ? "nav-link-nova inline-flex items-center h-full text-neutral-900 font-semibold focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900"
                : "nav-link-nova inline-flex items-center h-full text-neutral-600 hover:text-neutral-900 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900";

            bool saleActive = isProductsPage && isSale;
            lnkSaleNav.CssClass = saleActive
                ? "nova-mega-trigger inline-flex items-center gap-1 h-full text-red-600 font-bold focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-red-600"
                : "nova-mega-trigger inline-flex items-center gap-1 h-full text-red-600 hover:text-red-700 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-red-600";
        }

        protected void rptCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            var category = e.Item.DataItem as Category;
            var link = e.Item.FindControl("lnkCategory") as HyperLink;
            if (category == null || link == null) return;

            link.Text = "<span>" + Server.HtmlEncode(category.CategoryName ?? string.Empty) + "</span>" + ChevronSvgHtml;
            link.NavigateUrl = ResolveUrl("~/Products.aspx") + "?cat=" + category.CategoryID;
            link.Attributes["data-mega-key"] = "cat-" + category.CategoryID;
            link.Attributes["aria-haspopup"] = "true";
            link.Attributes["aria-expanded"] = "false";

            string currentCategory = Request.QueryString["cat"];
            bool isActive = string.Equals(currentCategory, category.CategoryID.ToString(), StringComparison.OrdinalIgnoreCase);
            link.CssClass = isActive
                ? "nova-mega-trigger inline-flex items-center gap-1 h-full text-neutral-900 font-semibold hover:text-red-600 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900"
                : "nova-mega-trigger inline-flex items-center gap-1 h-full text-neutral-600 hover:text-red-600 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900";
        }

        private void EnsureMegaMenusRendered()
        {
            if (litMegaMenus == null || !string.IsNullOrEmpty(litMegaMenus.Text))
            {
                return;
            }

            var categories = GetCachedCategories();
            var categoryThumbs = new Dictionary<int, string>();
            string saleThumb = null;

            try
            {
                using (var db = new ShopDbContext())
                {
                    var thumbRows = db.Products
                                      .Where(p => p.IsActive && p.Thumbnail != null && p.Thumbnail != "")
                                      .OrderByDescending(p => p.IsFeatured)
                                      .ThenByDescending(p => p.CreatedAt)
                                      .Select(p => new
                                      {
                                          p.CategoryID,
                                          p.Thumbnail,
                                          IsSale = p.SalePrice.HasValue && p.SalePrice.Value > 0 && p.SalePrice.Value < p.Price
                                      })
                                      .ToList();

                    foreach (var row in thumbRows)
                    {
                        if (!categoryThumbs.ContainsKey(row.CategoryID))
                        {
                            categoryThumbs[row.CategoryID] = row.Thumbnail;
                        }
                        if (saleThumb == null && row.IsSale)
                        {
                            saleThumb = row.Thumbnail;
                        }
                    }
                }
            }
            catch
            {
                // Bỏ qua nếu DB tạm không sẵn sàng; vẫn hiển thị bộ ảnh dự phòng sắc nét
            }

            string productsBase = ResolveUrl("~/Products.aspx");
            var sb = new StringBuilder(8192);

            foreach (var category in categories)
            {
                string rawDbThumb;
                categoryThumbs.TryGetValue(category.CategoryID, out rawDbThumb);
                RenderCategoryMegaPanel(sb, category, rawDbThumb, productsBase);
            }

            RenderSaleMegaPanel(sb, categories, saleThumb, productsBase);
            litMegaMenus.Text = sb.ToString();
        }

        private string BuildCategoryUrl(string productsBase, int categoryId, string extraQuery)
        {
            string url = productsBase + "?cat=" + categoryId;
            if (!string.IsNullOrWhiteSpace(extraQuery))
            {
                url += "&" + extraQuery;
            }
            return url;
        }

        private string BuildKwQuery(string keyword)
        {
            return "kw=" + HttpUtility.UrlEncode(keyword ?? string.Empty);
        }

        private string ResolveCardImage(string dbThumb, string curatedFallback)
        {
            if (!string.IsNullOrWhiteSpace(dbThumb))
            {
                return CatalogService.ResolveImageUrl(dbThumb, ResolveUrl);
            }
            if (!string.IsNullOrWhiteSpace(curatedFallback))
            {
                return curatedFallback;
            }
            return CatalogService.PlaceholderImageDataUri;
        }

        private static string NormalizeSlug(Category category)
        {
            string slug = (category.Slug ?? string.Empty).Trim().ToLowerInvariant();
            if (!string.IsNullOrEmpty(slug))
            {
                return slug;
            }

            string name = (category.CategoryName ?? string.Empty).Trim().ToLowerInvariant();
            if (name.Contains("thun")) return "ao-thun";
            if (name.Contains("sơ mi") || name.Contains("so mi")) return "ao-so-mi";
            if (name.Contains("khoác") || name.Contains("khoac")) return "ao-khoac";
            if (name.Contains("jean")) return "quan-jeans";
            if (name.Contains("dài") || name.Contains("dai")) return "quan-dai";
            if (name.Contains("tây") || name.Contains("tay")) return "quan-tay";
            if (name.Contains("short")) return "quan-short";
            if (name.Contains("phụ kiện") || name.Contains("phu kien")) return "phu-kien";
            return string.Empty;
        }

        private void RenderCategoryMegaPanel(StringBuilder sb, Category category, string dbThumb, string productsBase)
        {
            int catId = category.CategoryID;
            string catName = category.CategoryName ?? "Danh mục";
            string allCatUrl = BuildCategoryUrl(productsBase, catId, null);
            string slug = NormalizeSlug(category);

            if (slug == "phu-kien")
            {
                var groups = new List<MegaColumnGroup>
                {
                    new MegaColumnGroup
                    {
                        Heading = "BALO, TÚI & PHỤ KIỆN DA",
                        Items = new List<MegaLinkItem>
                        {
                            new MegaLinkItem { Label = "Túi Tote", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Túi Tote")) },
                            new MegaLinkItem { Label = "Túi Đeo", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Túi Đeo")) },
                            new MegaLinkItem { Label = "Ví", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Ví Da")) },
                            new MegaLinkItem { Label = "Thắt Lưng", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Thắt Lưng")) },
                            new MegaLinkItem { Label = "Balo", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Balo")) }
                        }
                    },
                    new MegaColumnGroup
                    {
                        Heading = "TẤT VỚ & PHỤ TRỢ",
                        Items = new List<MegaLinkItem>
                        {
                            new MegaLinkItem { Label = "Tất Vớ Cổ Cao", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Tất Vớ Cổ Cao")) },
                            new MegaLinkItem { Label = "Tất Vớ Tàng Hình", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Tất Vớ Tàng Hình")) }
                        }
                    },
                    new MegaColumnGroup
                    {
                        Heading = "ĐIỂM NHẤN PHONG CÁCH",
                        Items = new List<MegaLinkItem>
                        {
                            new MegaLinkItem { Label = "Nón Lưỡi Trai & Beanie", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Nón")) },
                            new MegaLinkItem { Label = "Nón Bucket", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Bucket")) },
                            new MegaLinkItem { Label = "Mắt Kính Râm Minimal", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Kính")) },
                            new MegaLinkItem { Label = "Khăn Choàng Cổ", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Khăn")) }
                        }
                    }
                };

                var card = new MegaCardInfo
                {
                    Eyebrow = "ESSENTIAL GEAR",
                    Title = "Phụ Kiện Tối Giản",
                    Subtitle = "Hoàn thiện từng chi tiết trang phục",
                    ImageUrl = ResolveCardImage(dbThumb, "https://images.unsplash.com/photo-1548036328-c9fa89d128fa?auto=format&fit=crop&w=800&q=80"),
                    LinkUrl = allCatUrl
                };

                RenderMultiGroupPanelHtml(sb, "cat-" + catId, catName, groups, allCatUrl, card);
                return;
            }

            List<MegaLinkItem> styleLinks;
            List<MegaLinkItem> lineLinks;
            MegaCardInfo featureCard;
            string lineHeading = "THEO DÒNG SẢN PHẨM";

            switch (slug)
            {
                case "ao-thun":
                    styleLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Áo Thun Cổ Tròn & Boxy", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Boxy")) },
                        new MegaLinkItem { Label = "Áo Thun Cổ Polo & Henley", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Polo")) },
                        new MegaLinkItem { Label = "Áo Thun Tank Top", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Tank Top")) },
                        new MegaLinkItem { Label = "Áo Thun Dệt Kim & Waffle", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Dệt")) }
                    };
                    lineLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Mặc Hằng Ngày", SubLabel = "(Áo Trơn / Cơ Bản / 280GSM)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Cotton")) },
                        new MegaLinkItem { Label = "Nâng Cấp Hiệu Năng", SubLabel = "(CoolTouch / Dry-Fit)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("CoolTouch")) },
                        new MegaLinkItem { Label = "Bề Mặt Vải Khác Biệt", SubLabel = "(Dệt nổi / Waffle / Washed)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Wash")) },
                        new MegaLinkItem { Label = "Thiết Kế Khác Biệt", SubLabel = "(Raglan / Line Art / Oversize)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Raglan")) },
                        new MegaLinkItem { Label = "Hình In & Thêu", SubLabel = "(Graphic tee / Typography)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Graphic")) },
                        new MegaLinkItem { Label = "Thể Thao & Blockcore", SubLabel = "(Chạy bộ / Jersey Retro)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Thể Thao")) }
                    };
                    featureCard = new MegaCardInfo
                    {
                        Eyebrow = "NEW ARRIVAL",
                        Title = "Bộ Sưu Tập Áo Thun 2026",
                        Subtitle = "Chất liệu cao cấp, nâng tầm phong cách",
                        ImageUrl = ResolveCardImage(dbThumb, "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=800&q=80"),
                        LinkUrl = allCatUrl
                    };
                    break;

                case "ao-so-mi":
                    styleLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Áo Sơ Mi Tay Ngắn", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Tay Ngắn")) },
                        new MegaLinkItem { Label = "Áo Sơ Mi Tay Dài", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Dài Tay")) }
                    };
                    lineLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Mặc Hằng Ngày", SubLabel = "(Cơ bản)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Oxford")) },
                        new MegaLinkItem { Label = "Nâng Cấp Hiệu Năng", SubLabel = "(Khử mùi / Khô thoáng)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Kháng Khuẩn")) },
                        new MegaLinkItem { Label = "Bề Mặt Vải Khác Biệt", SubLabel = "(Dệt caro / Dệt sọc / Nhăn)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Dệt Sọc")) },
                        new MegaLinkItem { Label = "Màu Sắc Đặc Biệt", SubLabel = "(Multi Color / Tek Black)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Tek Black")) }
                    };
                    featureCard = new MegaCardInfo
                    {
                        Eyebrow = "OFFICE CASUAL",
                        Title = "Sơ Mi Kháng Khuẩn",
                        Subtitle = "Phù hợp mọi không gian công sở",
                        ImageUrl = ResolveCardImage(dbThumb, "https://images.unsplash.com/photo-1596755094514-f87e34085b2c?auto=format&fit=crop&w=800&q=80"),
                        LinkUrl = allCatUrl
                    };
                    break;

                case "ao-khoac":
                    styleLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Áo Khoác Dù & Gorpcore", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Trượt Nước")) },
                        new MegaLinkItem { Label = "Áo Khoác Hoodie & Zip", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Hoodie")) },
                        new MegaLinkItem { Label = "Áo Khoác Jean & Varsity", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Jean")) },
                        new MegaLinkItem { Label = "Áo Khoác Kaki & Harrington", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Cổ Bẻ")) },
                        new MegaLinkItem { Label = "Blazer, Cardigan & Da", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Blazer")) }
                    };
                    lineLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Mặc Hằng Ngày", SubLabel = "(Hoodie / Bomber / Cardigan)", Url = allCatUrl },
                        new MegaLinkItem { Label = "Màu Sắc Đặc Biệt", SubLabel = "(Tek Black / Đen Kem Varsity)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Varsity")) },
                        new MegaLinkItem { Label = "Thiết Kế Khác Biệt", SubLabel = "(Double-Zip / Gile / Blazer)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Gile")) },
                        new MegaLinkItem { Label = "Bề Mặt Vải Khác Biệt", SubLabel = "(Da lộn / Da Biker / Denim)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Da")) },
                        new MegaLinkItem { Label = "Nâng Cấp Hiệu Năng", SubLabel = "(Gorpcore 3 lớp / Chống UV)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Chống")) }
                    };
                    featureCard = new MegaCardInfo
                    {
                        Eyebrow = "OUTERWEAR",
                        Title = "Áo Khoác Thời Tiết",
                        Subtitle = "Chống nước & Cản gió vượt trội",
                        ImageUrl = ResolveCardImage(dbThumb, "https://images.unsplash.com/photo-1551028719-00167b16eac5?auto=format&fit=crop&w=800&q=80"),
                        LinkUrl = allCatUrl
                    };
                    break;

                case "quan-jeans":
                    styleLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Quần Jeans Nguyên Bản", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Nguyên Bản")) },
                        new MegaLinkItem { Label = "Quần Jeans Slim Fit", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Slimfit")) },
                        new MegaLinkItem { Label = "Quần Jeans Ống Suông", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Ống Suông")) }
                    };
                    lineLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Mặc Hằng Ngày", SubLabel = "(Cơ bản)", Url = allCatUrl },
                        new MegaLinkItem { Label = "Bề Mặt Vải Khác Biệt", SubLabel = "(Dệt sọc)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Dệt Sọc")) },
                        new MegaLinkItem { Label = "Nâng Cấp Hiệu Năng", SubLabel = "(Co giãn / Mát hơn)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Co Giãn")) },
                        new MegaLinkItem { Label = "Dáng Ống Đặc Biệt", SubLabel = "(Ống cong / Loe / Siêu rộng)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Ống Cong")) },
                        new MegaLinkItem { Label = "Màu Sắc Đặc Biệt", SubLabel = "(Tek Black)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Tek Black")) }
                    };
                    featureCard = new MegaCardInfo
                    {
                        Eyebrow = "DENIM COLLECTION",
                        Title = "Jeans Fit Đột Phá",
                        Subtitle = "Thoải mái chuẩn form cho người Việt",
                        ImageUrl = ResolveCardImage(dbThumb, "https://images.unsplash.com/photo-1542272604-787c3835535d?auto=format&fit=crop&w=800&q=80"),
                        LinkUrl = allCatUrl
                    };
                    break;

                case "quan-dai":
                    styleLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Quần Dài Lưng Gài", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Lưng Gài")) },
                        new MegaLinkItem { Label = "Quần Dài Lưng Thun", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Lưng Thun")) }
                    };
                    lineLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Mặc Hằng Ngày", SubLabel = "(Cơ bản / Túi hộp)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Túi Hộp")) },
                        new MegaLinkItem { Label = "Nâng Cấp Hiệu Năng", SubLabel = "(Vòng eo dễ chịu)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Co Giãn")) },
                        new MegaLinkItem { Label = "Dáng Ống Đặc Biệt", SubLabel = "(Ống cong / Suông)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Ống Suông")) },
                        new MegaLinkItem { Label = "Bề Mặt Vải Khác Biệt", SubLabel = "(Vải Linen)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Linen")) }
                    };
                    featureCard = new MegaCardInfo
                    {
                        Eyebrow = "COMFORT WEAR",
                        Title = "Linen & Cargo Pants",
                        Subtitle = "Nhẹ nhàng, phong cách hiện đại",
                        ImageUrl = ResolveCardImage(dbThumb, "https://images.unsplash.com/photo-1517445312882-bc9910d016b7?auto=format&fit=crop&w=800&q=80"),
                        LinkUrl = allCatUrl
                    };
                    break;

                case "quan-tay":
                    styleLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Quần Tây Nam Smart", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Smart")) },
                        new MegaLinkItem { Label = "Quần Tây Sidetab", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Sidetab")) }
                    };
                    lineLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Mặc Hằng Ngày", SubLabel = "(Văn phòng cơ bản)", Url = allCatUrl },
                        new MegaLinkItem { Label = "Nâng Cấp Hiệu Năng", SubLabel = "(Chống tuột áo / Eo thun)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Chống Tuột")) },
                        new MegaLinkItem { Label = "Dáng Ống Đặc Biệt", SubLabel = "(Ống rộng / Straight)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Straight")) }
                    };
                    featureCard = new MegaCardInfo
                    {
                        Eyebrow = "GENTLEMAN",
                        Title = "Quần Tây Thông Minh",
                        Subtitle = "Đai lưng chống tuột sơ mi tiện lợi",
                        ImageUrl = ResolveCardImage(dbThumb, "https://images.unsplash.com/photo-1594633312681-425c7b97ccd1?auto=format&fit=crop&w=800&q=80"),
                        LinkUrl = allCatUrl
                    };
                    break;

                case "quan-short":
                    styleLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Quần Short Lưng Thun & Nỉ", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Thể Thao")) },
                        new MegaLinkItem { Label = "Quần Short Kaki & Xếp Ly", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Kaki")) },
                        new MegaLinkItem { Label = "Quần Short Jeans & Jorts", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Denim")) }
                    };
                    lineLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Mặc Hằng Ngày", SubLabel = "(Basic / French Terry / Cargo)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Cargo")) },
                        new MegaLinkItem { Label = "Bề Mặt Vải Khác Biệt", SubLabel = "(Dệt nổi / Linen)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Linen")) },
                        new MegaLinkItem { Label = "Dáng Ống Đặc Biệt", SubLabel = "(Jorts qua gối / Ống chữ A)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Jorts")) },
                        new MegaLinkItem { Label = "Nâng Cấp Hiệu Năng", SubLabel = "(Mesh 2 lớp / Nhanh khô)", Url = BuildCategoryUrl(productsBase, catId, BuildKwQuery("Thoáng")) }
                    };
                    featureCard = new MegaCardInfo
                    {
                        Eyebrow = "SUMMER VIBE",
                        Title = "Shorts Năng Động",
                        Subtitle = "Mát mẻ & Tự do vận động",
                        ImageUrl = ResolveCardImage(dbThumb, "https://images.unsplash.com/photo-1591195853828-11db59a44f6b?auto=format&fit=crop&w=800&q=80"),
                        LinkUrl = allCatUrl
                    };
                    break;

                default:
                    styleLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Tất cả " + catName, Url = allCatUrl },
                        new MegaLinkItem { Label = "Hàng mới về", Url = BuildCategoryUrl(productsBase, catId, "sort=newest") },
                        new MegaLinkItem { Label = "Sản phẩm đang ưu đãi", Url = BuildCategoryUrl(productsBase, catId, "sale=1") },
                        new MegaLinkItem { Label = "Giá thấp đến cao", Url = BuildCategoryUrl(productsBase, catId, "sort=price_asc") }
                    };
                    lineHeading = "CHỌN NHANH THEO MỨC GIÁ";
                    lineLinks = new List<MegaLinkItem>
                    {
                        new MegaLinkItem { Label = "Dưới 300.000₫", SubLabel = "(Thiết kế cơ bản mỗi ngày)", Url = BuildCategoryUrl(productsBase, catId, "max=300000") },
                        new MegaLinkItem { Label = "300.000₫ – 500.000₫", SubLabel = "(Dòng chủ lực NOVA.VN)", Url = BuildCategoryUrl(productsBase, catId, "min=300000&max=500000") },
                        new MegaLinkItem { Label = "Trên 500.000₫", SubLabel = "(Chất liệu tuyển chọn cao cấp)", Url = BuildCategoryUrl(productsBase, catId, "min=500000") }
                    };
                    featureCard = new MegaCardInfo
                    {
                        Eyebrow = "NOVA COLLECTION",
                        Title = catName,
                        Subtitle = "Khám phá các thiết kế tối giản mới nhất",
                        ImageUrl = ResolveCardImage(dbThumb, null),
                        LinkUrl = allCatUrl
                    };
                    break;
            }

            RenderStandardPanelHtml(sb, "cat-" + catId, catName, "THEO KIỂU SẢN PHẨM", styleLinks, lineHeading, lineLinks, allCatUrl, featureCard);
        }

        private void RenderSaleMegaPanel(StringBuilder sb, List<Category> categories, string saleThumb, string productsBase)
        {
            string saleUrl = productsBase + "?sale=1";
            var styleLinks = new List<MegaLinkItem>
            {
                new MegaLinkItem { Label = "Tất cả sản phẩm đang SALE", Url = saleUrl },
                new MegaLinkItem { Label = "Ưu đãi dưới 300.000₫", Url = productsBase + "?sale=1&max=300000" },
                new MegaLinkItem { Label = "Ưu đãi 300.000₫ – 500.000₫", Url = productsBase + "?sale=1&min=300000&max=500000" },
                new MegaLinkItem { Label = "Thiết kế giảm sâu nhất", Url = productsBase + "?sale=1&sort=price_asc" }
            };

            var lineLinks = new List<MegaLinkItem>();
            foreach (var cat in categories.Take(6))
            {
                lineLinks.Add(new MegaLinkItem
                {
                    Label = cat.CategoryName ?? "Danh mục",
                    SubLabel = "(Đang ưu đãi tại NOVA.VN)",
                    Url = productsBase + "?cat=" + cat.CategoryID + "&sale=1"
                });
            }

            var featureCard = new MegaCardInfo
            {
                Eyebrow = "SEASON SALE",
                Title = "Ưu Đãi Đặc Biệt Đến 30%",
                Subtitle = "Săn ngay tủ đồ cơ bản giá tốt nhất",
                ImageUrl = ResolveCardImage(saleThumb, "https://images.unsplash.com/photo-1503342217505-b0a15ec3261c?auto=format&fit=crop&w=800&q=80"),
                LinkUrl = saleUrl
            };

            RenderStandardPanelHtml(sb, "sale", "Ưu đãi Sale", "THEO MỨC ƯU ĐÃI", styleLinks, "DANH MỤC ĐANG ƯU ĐÃI", lineLinks, saleUrl, featureCard);
        }

        private static void RenderStandardPanelHtml(
            StringBuilder sb,
            string panelKey,
            string regionName,
            string styleHeading,
            List<MegaLinkItem> styleLinks,
            string lineHeading,
            List<MegaLinkItem> lineLinks,
            string viewAllUrl,
            MegaCardInfo card)
        {
            sb.Append("<div class=\"nova-mega-panel hidden\" data-mega-panel=\"")
              .Append(HttpUtility.HtmlAttributeEncode(panelKey))
              .Append("\" role=\"region\" aria-label=\"")
              .Append(HttpUtility.HtmlAttributeEncode("Danh mục " + regionName))
              .Append("\">");

            sb.Append("<div class=\"grid grid-cols-12 gap-8 items-start\">");

            // Cột 1: Theo kiểu sản phẩm (3 cột)
            sb.Append("<div class=\"col-span-3 border-r border-neutral-100 pr-6 flex flex-col justify-between min-h-[240px]\">");
            sb.Append("<div>");
            sb.Append("<p class=\"text-[11px] font-semibold uppercase tracking-[0.14em] text-neutral-400 mb-4\">")
              .Append(HttpUtility.HtmlEncode(styleHeading))
              .Append("</p>");
            sb.Append("<ul class=\"space-y-3\">");
            foreach (var item in styleLinks)
            {
                sb.Append("<li><a href=\"")
                  .Append(HttpUtility.HtmlAttributeEncode(item.Url))
                  .Append("\" class=\"block text-sm text-neutral-700 hover:text-red-600 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900\">")
                  .Append(HttpUtility.HtmlEncode(item.Label))
                  .Append("</a></li>");
            }
            sb.Append("</ul>");
            sb.Append("</div>");
            sb.Append("<div class=\"pt-5 mt-5 border-t border-neutral-100\">");
            sb.Append("<a href=\"")
              .Append(HttpUtility.HtmlAttributeEncode(viewAllUrl))
              .Append("\" class=\"inline-flex items-center gap-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-900 hover:text-red-600 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900\">Xem tất cả ")
              .Append(HttpUtility.HtmlEncode(regionName))
              .Append(" <span aria-hidden=\"true\">&rarr;</span></a>");
            sb.Append("</div>");
            sb.Append("</div>");

            // Cột 2: Theo dòng sản phẩm (5 cột, chia 2 cột nhỏ có mô tả phụ)
            sb.Append("<div class=\"col-span-5 border-r border-neutral-100 pr-6 min-h-[240px]\">");
            sb.Append("<p class=\"text-[11px] font-semibold uppercase tracking-[0.14em] text-neutral-400 mb-4\">")
              .Append(HttpUtility.HtmlEncode(lineHeading))
              .Append("</p>");
            sb.Append("<div class=\"grid grid-cols-2 gap-x-8 gap-y-5\">");
            foreach (var item in lineLinks)
            {
                sb.Append("<a href=\"")
                  .Append(HttpUtility.HtmlAttributeEncode(item.Url))
                  .Append("\" class=\"group block focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900\">");
                sb.Append("<span class=\"block text-sm font-medium text-neutral-800 group-hover:text-red-600 transition-colors\">")
                  .Append(HttpUtility.HtmlEncode(item.Label))
                  .Append("</span>");
                if (!string.IsNullOrEmpty(item.SubLabel))
                {
                    sb.Append("<span class=\"block text-xs text-neutral-400 mt-0.5 leading-snug\">")
                      .Append(HttpUtility.HtmlEncode(item.SubLabel))
                      .Append("</span>");
                }
                sb.Append("</a>");
            }
            sb.Append("</div>");
            sb.Append("</div>");

            // Cột 3: Thẻ Hình Tượng Trưng (4 cột)
            sb.Append("<div class=\"col-span-4\">");
            RenderFeatureCardHtml(sb, card);
            sb.Append("</div>");

            sb.Append("</div></div>");
        }

        private static void RenderMultiGroupPanelHtml(
            StringBuilder sb,
            string panelKey,
            string regionName,
            List<MegaColumnGroup> groups,
            string viewAllUrl,
            MegaCardInfo card)
        {
            sb.Append("<div class=\"nova-mega-panel hidden\" data-mega-panel=\"")
              .Append(HttpUtility.HtmlAttributeEncode(panelKey))
              .Append("\" role=\"region\" aria-label=\"")
              .Append(HttpUtility.HtmlAttributeEncode("Danh mục " + regionName))
              .Append("\">");

            sb.Append("<div class=\"grid grid-cols-12 gap-8 items-start\">");

            // 3 nhóm cột trải trên 8 cột trái/giữa
            sb.Append("<div class=\"col-span-8 border-r border-neutral-100 pr-6 flex flex-col justify-between min-h-[240px]\">");
            sb.Append("<div class=\"grid grid-cols-3 gap-6\">");
            foreach (var group in groups)
            {
                sb.Append("<div>");
                sb.Append("<p class=\"text-[11px] font-semibold uppercase tracking-[0.14em] text-neutral-900 mb-4\">")
                  .Append(HttpUtility.HtmlEncode(group.Heading))
                  .Append("</p>");
                sb.Append("<ul class=\"space-y-3\">");
                foreach (var item in group.Items)
                {
                    sb.Append("<li><a href=\"")
                      .Append(HttpUtility.HtmlAttributeEncode(item.Url))
                      .Append("\" class=\"block text-sm text-neutral-600 hover:text-red-600 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900\">")
                      .Append(HttpUtility.HtmlEncode(item.Label))
                      .Append("</a></li>");
                }
                sb.Append("</ul>");
                sb.Append("</div>");
            }
            sb.Append("</div>");
            sb.Append("<div class=\"pt-5 mt-5 border-t border-neutral-100\">");
            sb.Append("<a href=\"")
              .Append(HttpUtility.HtmlAttributeEncode(viewAllUrl))
              .Append("\" class=\"inline-flex items-center gap-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-900 hover:text-red-600 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900\">Xem tất cả ")
              .Append(HttpUtility.HtmlEncode(regionName))
              .Append(" <span aria-hidden=\"true\">&rarr;</span></a>");
            sb.Append("</div>");
            sb.Append("</div>");

            // Thẻ Hình Tượng Trưng bên phải (4 cột)
            sb.Append("<div class=\"col-span-4\">");
            RenderFeatureCardHtml(sb, card);
            sb.Append("</div>");

            sb.Append("</div></div>");
        }

        private static void RenderFeatureCardHtml(StringBuilder sb, MegaCardInfo card)
        {
            sb.Append("<a href=\"")
              .Append(HttpUtility.HtmlAttributeEncode(card.LinkUrl))
              .Append("\" class=\"group relative block aspect-[4/3] max-w-[300px] w-full ml-auto overflow-hidden bg-neutral-100 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2\">");
            sb.Append("<img src=\"")
              .Append(HttpUtility.HtmlAttributeEncode(card.ImageUrl))
              .Append("\" alt=\"")
              .Append(HttpUtility.HtmlAttributeEncode(card.Title))
              .Append("\" loading=\"lazy\" data-nova-img=\"1\" class=\"w-full h-full object-cover transition-transform duration-500 ease-out group-hover:scale-105\" />");
            sb.Append("<div class=\"absolute inset-0 bg-gradient-to-t from-black/80 via-black/25 to-transparent\"></div>");
            sb.Append("<div class=\"absolute inset-x-0 bottom-0 p-5 text-white\">");
            sb.Append("<p class=\"text-[10px] font-semibold uppercase tracking-[0.18em] text-white/85\">")
              .Append(HttpUtility.HtmlEncode(card.Eyebrow))
              .Append("</p>");
            sb.Append("<p class=\"mt-1 font-serif text-lg font-semibold leading-snug text-white\">")
              .Append(HttpUtility.HtmlEncode(card.Title))
              .Append("</p>");
            sb.Append("<p class=\"mt-1 text-xs text-white/85 leading-relaxed\">")
              .Append(HttpUtility.HtmlEncode(card.Subtitle))
              .Append("</p>");
            sb.Append("</div>");
            sb.Append("</a>");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            AuthService.Logout();
            Response.Redirect(ResolveUrl("~/Default.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
