using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Models;
using NovaShop.Services;

namespace NovaShop
{
    public partial class ProductDetail : Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlNotFound;
        protected global::System.Web.UI.WebControls.Panel pnlDetail;
        protected global::System.Web.UI.WebControls.Panel pnlThumbs;
        protected global::System.Web.UI.WebControls.Repeater rptThumbs;
        protected global::System.Web.UI.WebControls.Panel pnlOldPrice;
        protected global::System.Web.UI.WebControls.Panel pnlDiscount;
        protected global::System.Web.UI.WebControls.HiddenField hfVariantId;
        protected global::System.Web.UI.WebControls.Panel pnlNoVariants;
        protected global::System.Web.UI.WebControls.Panel pnlVariantSelector;
        protected global::System.Web.UI.WebControls.Label lblStock;
        protected global::System.Web.UI.WebControls.TextBox txtQuantity;
        protected global::System.Web.UI.WebControls.Button btnAddToCart;
        protected global::System.Web.UI.WebControls.Panel pnlFeedback;
        protected global::System.Web.UI.WebControls.Label lblMessage;
        protected global::System.Web.UI.WebControls.HyperLink lnkViewCart;
        protected global::System.Web.UI.WebControls.Panel pnlRelated;
        protected global::System.Web.UI.WebControls.Repeater rptRelated;

        private Product _product;
        private List<ProductVariant> _variants = new List<ProductVariant>();

        protected int ProductId { get; private set; }
        protected string ProductName { get; private set; } = string.Empty;
        protected string CategoryName { get; private set; } = "Sản phẩm";
        protected string CategoryUrl { get; private set; } = string.Empty;
        protected string MainImageUrl { get; private set; } = string.Empty;
        protected string EffectivePrice { get; private set; } = string.Empty;
        protected string OriginalPrice { get; private set; } = string.Empty;
        protected string DiscountPercent { get; private set; } = string.Empty;
        protected string HtmlDescription { get; private set; } = string.Empty;
        protected string VariantsJson { get; private set; } = "[]";
        protected string SelectedColorName { get; private set; } = string.Empty;
        protected string SelectedSizeName { get; private set; } = string.Empty;
        protected string SelectedSku { get; private set; } = "—";

        protected void Page_Load(object sender, EventArgs e)
        {
            int productId;
            if (!int.TryParse(Request.QueryString["id"], out productId) || productId <= 0)
            {
                ShowNotFound();
                return;
            }

            _product = CatalogService.GetProductWithVariants(productId);
            if (_product == null)
            {
                ShowNotFound();
                return;
            }

            BindProduct();
            LoadVariants();

            if (!IsPostBack)
            {
                BindThumbs();
                BindVariantSelection(null);
                BindRelated();
            }
            else
            {
                int postedVariantId;
                int? preferredId = int.TryParse(hfVariantId.Value, out postedVariantId) && postedVariantId > 0
                    ? (int?)postedVariantId
                    : null;
                BindVariantSelection(preferredId);
            }
        }

        private void ShowNotFound()
        {
            pnlNotFound.Visible = true;
            pnlDetail.Visible = false;
            Page.Title = "Sản phẩm không tồn tại";
        }

        private void BindProduct()
        {
            ProductId = _product.ProductID;
            ProductName = _product.ProductName;
            Page.Title = ProductName;

            if (_product.Category != null)
            {
                CategoryName = _product.Category.CategoryName;
                CategoryUrl = ResolveUrl("~/Products.aspx?cat=" + _product.CategoryID);
            }
            else
            {
                CategoryName = "Sản phẩm";
                CategoryUrl = ResolveUrl("~/Products.aspx");
            }

            var images = CollectGalleryImages();
            MainImageUrl = images.Count > 0 ? images[0] : CatalogService.PlaceholderImageDataUri;

            EffectivePrice = _product.EffectivePrice.ToString("N0") + "₫";
            OriginalPrice = _product.Price.ToString("N0") + "₫";
            DiscountPercent = _product.DiscountPercent.ToString();

            pnlOldPrice.Visible = _product.HasSale;
            pnlDiscount.Visible = _product.HasSale;

            HtmlDescription = string.IsNullOrWhiteSpace(_product.Description)
                ? "Sản phẩm đang được cập nhật mô tả chi tiết."
                : HttpUtility.HtmlEncode(_product.Description);
        }

        private List<string> CollectGalleryImages()
        {
            var result = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (!string.IsNullOrWhiteSpace(_product.Thumbnail))
            {
                string thumb = CatalogService.ResolveImageUrl(_product.Thumbnail, ResolveUrl);
                if (seen.Add(thumb))
                {
                    result.Add(thumb);
                }
            }

            if (_product.Images != null)
            {
                var ordered = _product.Images
                    .Where(i => !string.IsNullOrWhiteSpace(i.ImageUrl))
                    .OrderBy(i => i.SortOrder)
                    .ToList();

                foreach (var img in ordered)
                {
                    string resolved = CatalogService.ResolveImageUrl(img.ImageUrl, ResolveUrl);
                    if (seen.Add(resolved))
                    {
                        result.Add(resolved);
                    }
                }
            }

            return result;
        }

        private void BindThumbs()
        {
            var images = CollectGalleryImages();
            if (images.Count > 1)
            {
                pnlThumbs.Visible = true;
                rptThumbs.DataSource = images;
                rptThumbs.DataBind();
            }
            else
            {
                pnlThumbs.Visible = false;
            }
        }

        private void LoadVariants()
        {
            _variants = _product.Variants != null
                ? _product.Variants
                    .OrderBy(v => v.ColorName)
                    .ThenBy(v => SizeRank(v.SizeName))
                    .ThenBy(v => v.VariantID)
                    .ToList()
                : new List<ProductVariant>();
        }

        private void BindVariantSelection(int? preferredVariantId)
        {
            if (_variants.Count == 0)
            {
                pnlNoVariants.Visible = true;
                pnlVariantSelector.Visible = false;
                VariantsJson = "[]";
                return;
            }

            pnlNoVariants.Visible = false;
            pnlVariantSelector.Visible = true;

            var payload = _variants.Select(v => new
            {
                id = v.VariantID,
                sku = v.SKU ?? string.Empty,
                color = v.ColorName ?? string.Empty,
                size = v.SizeName ?? string.Empty,
                stock = v.StockQuantity
            }).ToList();

            var serializer = new JavaScriptSerializer();
            VariantsJson = serializer.Serialize(payload).Replace("</", "<\\/");

            ProductVariant selected = null;
            if (preferredVariantId.HasValue)
            {
                selected = _variants.FirstOrDefault(v => v.VariantID == preferredVariantId.Value);
            }

            if (selected == null)
            {
                selected = _variants.FirstOrDefault(v => v.StockQuantity > 0) ?? _variants[0];
            }

            hfVariantId.Value = selected.VariantID.ToString();
            SelectedColorName = selected.ColorName ?? string.Empty;
            SelectedSizeName = selected.SizeName ?? string.Empty;
            SelectedSku = string.IsNullOrWhiteSpace(selected.SKU) ? "—" : selected.SKU;

            bool anyStock = _variants.Any(v => v.StockQuantity > 0);
            if (!anyStock)
            {
                btnAddToCart.Enabled = false;
                btnAddToCart.Text = "Hết hàng";
                lblStock.Text = "Sản phẩm hiện tạm hết hàng.";
                lblStock.CssClass = "block mt-2.5 text-xs font-medium text-red-600";
                return;
            }

            if (selected.StockQuantity > 0)
            {
                btnAddToCart.Enabled = true;
                btnAddToCart.Text = "Thêm vào giỏ hàng";
                if (selected.StockQuantity < 5)
                {
                    lblStock.Text = string.Format("Sắp hết hàng — chỉ còn {0} sản phẩm.", selected.StockQuantity);
                    lblStock.CssClass = "block mt-2.5 text-xs font-medium text-amber-700";
                }
                else
                {
                    lblStock.Text = string.Format("Còn {0} sản phẩm sẵn sàng giao.", selected.StockQuantity);
                    lblStock.CssClass = "block mt-2.5 text-xs font-medium text-emerald-700";
                }
            }
            else
            {
                btnAddToCart.Enabled = false;
                btnAddToCart.Text = "Hết hàng";
                lblStock.Text = "Lựa chọn này hiện đã hết hàng.";
                lblStock.CssClass = "block mt-2.5 text-xs font-medium text-red-600";
            }
        }

        private static int SizeRank(string size)
        {
            switch ((size ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "XS": return 0;
                case "S": return 1;
                case "M": return 2;
                case "L": return 3;
                case "XL": return 4;
                case "XXL": return 5;
                default: return 10;
            }
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            int variantId;
            if (!int.TryParse(hfVariantId.Value, out variantId) || variantId <= 0)
            {
                ShowMessage(false, "Vui lòng chọn Màu sắc và Kích cỡ trước khi thêm vào giỏ hàng.");
                return;
            }

            var chosen = _variants.FirstOrDefault(v => v.VariantID == variantId);
            if (chosen == null)
            {
                ShowMessage(false, "Biến thể bạn chọn không hợp lệ. Vui lòng chọn lại Màu sắc và Kích cỡ.");
                return;
            }

            if (chosen.StockQuantity <= 0)
            {
                ShowMessage(false, "Màu sắc và kích cỡ này hiện đã hết hàng.");
                return;
            }

            int quantity;
            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 1)
            {
                quantity = 1;
                txtQuantity.Text = "1";
            }

            string message;
            bool ok = CartService.AddToCart(variantId, quantity, out message);
            ShowMessage(ok, message);
        }

        private void ShowMessage(bool success, string text)
        {
            pnlFeedback.Visible = true;
            lblMessage.Text = HttpUtility.HtmlEncode(text);
            lnkViewCart.Visible = success;
            pnlFeedback.CssClass = success
                ? "mt-5 px-4 py-3.5 text-sm border border-emerald-200 bg-emerald-50 text-emerald-900 flex flex-wrap items-center justify-between gap-3"
                : "mt-5 px-4 py-3.5 text-sm border border-red-200 bg-red-50 text-red-800 flex flex-wrap items-center justify-between gap-3";
        }

        private void BindRelated()
        {
            if (_product.CategoryID <= 0)
            {
                return;
            }

            var related = CatalogService.GetRelatedProducts(_product.CategoryID, _product.ProductID, 4);
            if (related != null && related.Count > 0)
            {
                rptRelated.DataSource = related;
                rptRelated.DataBind();
                pnlRelated.Visible = true;
            }
            else
            {
                pnlRelated.Visible = false;
            }
        }

        protected string ResolveProductImage(object rawUrl)
        {
            return CatalogService.ResolveImageUrl(Convert.ToString(rawUrl), ResolveUrl);
        }
    }
}
