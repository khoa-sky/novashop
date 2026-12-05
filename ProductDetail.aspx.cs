using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Models;
using NovaShop.Services;

namespace NovaShop
{
    public partial class ProductDetail : Page
    {
        protected Panel pnlNotFound, pnlDetail, pnlOldPrice, pnlDiscount, pnlRelated;
        protected Repeater rptThumbs, rptRelated;
        protected DropDownList ddlVariant;
        protected Label lblStock, lblMessage;
        protected TextBox txtQuantity;
        protected Button btnAddToCart;
        private Product _product;
        private List<ProductVariant> _variants = new List<ProductVariant>();

        protected int ProductId { get; private set; }
        protected string ProductName { get; private set; } = string.Empty;
        protected string CategoryName { get; private set; } = string.Empty;
        protected string CategoryUrl { get; private set; } = "~/Products.aspx";
        protected string MainImageUrl { get; private set; } = string.Empty;
        protected string EffectivePrice { get; private set; } = string.Empty;
        protected string OriginalPrice { get; private set; } = string.Empty;
        protected string DiscountPercent { get; private set; } = string.Empty;
        protected string HtmlDescription { get; private set; } = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            int productId;
            if (!int.TryParse(Request.QueryString["id"], out productId))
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

            if (!IsPostBack)
            {
                BindVariants();
                BindThumbs();
                BindRelated();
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
                CategoryUrl = "Products.aspx?cat=" + _product.CategoryID;
            }

            var images = _product.Images?
                .Where(i => !string.IsNullOrWhiteSpace(i.ImageUrl))
                .OrderBy(i => i.SortOrder)
                .Select(i => i.ImageUrl)
                .ToList() ?? new List<string>();

            if (images.Count == 0 && !string.IsNullOrWhiteSpace(_product.Thumbnail))
            {
                images.Add(_product.Thumbnail);
            }

            MainImageUrl = images.FirstOrDefault() ?? string.Empty;

            EffectivePrice = _product.EffectivePrice.ToString("N0") + "₫";
            OriginalPrice = _product.Price.ToString("N0") + "₫";
            DiscountPercent = _product.DiscountPercent.ToString();

            pnlOldPrice.Visible = _product.HasSale;
            pnlDiscount.Visible = _product.HasSale;

            HtmlDescription = string.IsNullOrWhiteSpace(_product.Description)
                ? "Sản phẩm đang được cập nhật mô tả chi tiết."
                : HttpUtility.HtmlEncode(_product.Description);
        }

        private void BindThumbs()
        {
            var images = _product.Images?
                .Where(i => !string.IsNullOrWhiteSpace(i.ImageUrl))
                .OrderBy(i => i.SortOrder)
                .Select(i => i.ImageUrl)
                .ToList() ?? new List<string>();

            if (images.Count == 0 && !string.IsNullOrWhiteSpace(_product.Thumbnail))
            {
                images.Add(_product.Thumbnail);
            }

            if (images.Count > 1)
            {
                rptThumbs.DataSource = images;
                rptThumbs.DataBind();
            }
        }

        private void BindVariants()
        {
            _variants = _product.Variants?
                .OrderBy(v => v.ColorName)
                .ThenBy(v => SizeRank(v.SizeName))
                .ToList() ?? new List<ProductVariant>();

            ddlVariant.Items.Clear();

            foreach (var v in _variants)
            {
                var item = new ListItem(
                    string.Format("{0} · Size {1} — {2}", v.ColorName, v.SizeName,
                        v.StockQuantity > 0 ? "Còn " + v.StockQuantity : "Hết hàng"),
                    v.VariantID.ToString());
                item.Enabled = v.StockQuantity > 0;
                ddlVariant.Items.Add(item);
            }

            bool hasStock = _variants.Any(v => v.StockQuantity > 0);
            btnAddToCart.Enabled = hasStock;

            if (!hasStock)
            {
                lblStock.Text = "Sản phẩm tạm hết hàng.";
                lblStock.CssClass = "block mt-2 text-xs font-medium text-red-600";
                return;
            }

            ListItem firstAvailable = ddlVariant.Items.Cast<ListItem>().FirstOrDefault(i => i.Enabled);
            if (firstAvailable != null)
            {
                firstAvailable.Selected = true;
            }

            UpdateStockLabel();
        }

        private static int SizeRank(string size)
        {
            switch ((size ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "S": return 1;
                case "M": return 2;
                case "L": return 3;
                case "XL": return 4;
                default: return 5;
            }
        }

        private void UpdateStockLabel()
        {
            int variantId;
            if (!int.TryParse(ddlVariant.SelectedValue, out variantId))
            {
                return;
            }

            var variant = _variants.FirstOrDefault(v => v.VariantID == variantId);
            if (variant == null)
            {
                return;
            }

            if (variant.StockQuantity > 0)
            {
                lblStock.Text = string.Format("Còn {0} sản phẩm cho lựa chọn này.", variant.StockQuantity);
                lblStock.CssClass = "block mt-2 text-xs font-medium text-green-700";
            }
            else
            {
                lblStock.Text = "Lựa chọn này đã hết hàng.";
                lblStock.CssClass = "block mt-2 text-xs font-medium text-red-600";
            }
        }

        protected void ddlVariant_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateStockLabel();
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            int variantId;
            if (!int.TryParse(ddlVariant.SelectedValue, out variantId) || variantId <= 0)
            {
                ShowMessage(false, "Vui chọn Màu sắc và Size trước khi thêm vào giỏ.");
                return;
            }

            int quantity;
            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 1)
            {
                quantity = 1;
            }

            string message;
            bool ok = CartService.AddToCart(variantId, quantity, out message);
            ShowMessage(ok, message);
        }

        private void ShowMessage(bool success, string text)
        {
            lblMessage.Visible = true;
            lblMessage.Text = HttpUtility.HtmlEncode(text);
            lblMessage.CssClass = success
                ? "block mt-4 px-4 py-3 text-sm border border-green-200 bg-green-50 text-green-800"
                : "block mt-4 px-4 py-3 text-sm border border-red-200 bg-red-50 text-red-800";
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
        }
    }
}
