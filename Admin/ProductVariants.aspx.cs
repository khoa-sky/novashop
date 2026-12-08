using System;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Models;

namespace NovaShop.Admin
{
    public partial class ProductVariants : Page
    {
        protected global::System.Web.UI.WebControls.HiddenField hfProductID;
        protected global::System.Web.UI.WebControls.HiddenField hfVariantID;
        protected global::System.Web.UI.WebControls.Label lblProduct;
        protected global::System.Web.UI.WebControls.DropDownList ddlProduct;
        protected global::System.Web.UI.WebControls.Literal litSelectedProduct;
        protected global::System.Web.UI.WebControls.Panel pnlNoProduct;
        protected global::System.Web.UI.WebControls.Literal litVariantCount;
        protected global::System.Web.UI.WebControls.Repeater rptVariants;
        protected global::System.Web.UI.WebControls.Panel pnlEmptyVariants;
        protected global::System.Web.UI.WebControls.Panel pnlVariantForm;
        protected global::System.Web.UI.WebControls.Literal litVariantFormMode;
        protected global::System.Web.UI.WebControls.Label lblVariantMessage;
        protected global::System.Web.UI.WebControls.ValidationSummary vsVariant;
        protected global::System.Web.UI.WebControls.Label lblSKU;
        protected global::System.Web.UI.WebControls.TextBox txtSKU;
        protected global::System.Web.UI.WebControls.Label lblColorName;
        protected global::System.Web.UI.WebControls.TextBox txtColorName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvColorName;
        protected global::System.Web.UI.WebControls.Label lblSizeName;
        protected global::System.Web.UI.WebControls.DropDownList ddlSizeName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvSizeName;
        protected global::System.Web.UI.WebControls.Label lblStockQuantity;
        protected global::System.Web.UI.WebControls.TextBox txtStockQuantity;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvStockQuantity;
        protected global::System.Web.UI.WebControls.RangeValidator rvStockQuantity;
        protected global::System.Web.UI.WebControls.Button btnSaveVariant;
        protected global::System.Web.UI.WebControls.Button btnCancelVariant;

        protected void Page_Init(object sender, EventArgs e)
        {
            UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int productId;
                if (int.TryParse(Request.QueryString["productId"], NumberStyles.Integer, CultureInfo.InvariantCulture, out productId) && productId > 0)
                {
                    hfProductID.Value = productId.ToString(CultureInfo.InvariantCulture);
                }

                BindProducts();
                ClearVariantForm();
            }
        }

        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfProductID.Value = ddlProduct.SelectedValue ?? string.Empty;
            lblVariantMessage.Visible = false;
            ClearVariantForm();
            SetSelectedProduct();
            BindVariants();
        }

        protected void btnSaveVariant_Click(object sender, EventArgs e)
        {
            Page.Validate("Variant");
            if (!Page.IsValid)
            {
                return;
            }

            int productId;
            if (!int.TryParse(hfProductID.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out productId) || productId <= 0)
            {
                SetVariantMessage("Chọn sản phẩm trước khi lưu biến thể.", false);
                return;
            }

            int variantId;
            if (!int.TryParse(hfVariantID.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out variantId))
            {
                variantId = 0;
            }

            string colorName = (txtColorName.Text ?? string.Empty).Trim();
            if (colorName.Length == 0)
            {
                SetVariantMessage("Nhập màu sắc.", false);
                return;
            }

            if (colorName.Length > 50)
            {
                SetVariantMessage("Màu sắc tối đa 50 ký tự.", false);
                return;
            }

            string sizeName = (ddlSizeName.SelectedValue ?? string.Empty).Trim();
            if (sizeName.Length == 0)
            {
                SetVariantMessage("Chọn size.", false);
                return;
            }

            int stockQuantity;
            if (!int.TryParse(txtStockQuantity.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out stockQuantity) || stockQuantity < 0)
            {
                SetVariantMessage("Số lượng tồn kho phải là số nguyên không âm.", false);
                return;
            }

            if (stockQuantity > 999999)
            {
                SetVariantMessage("Số lượng tồn kho tối đa 999999.", false);
                return;
            }

            using (var db = new ShopDbContext())
            {
                if (!db.Products.Any(p => p.ProductID == productId))
                {
                    SetVariantMessage("Sản phẩm đã chọn không còn tồn tại.", false);
                    return;
                }

                // Kiểm tra trùng cặp Màu sắc + Size trong cùng 1 sản phẩm
                var existingSameProduct = db.ProductVariants
                    .Where(v => v.ProductID == productId && v.VariantID != variantId)
                    .Select(v => new { v.ColorName, v.SizeName })
                    .ToList();

                bool duplicateColorSize = existingSameProduct.Any(v =>
                    string.Equals((v.ColorName ?? string.Empty).Trim(), colorName, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((v.SizeName ?? string.Empty).Trim(), sizeName, StringComparison.OrdinalIgnoreCase));

                if (duplicateColorSize)
                {
                    SetVariantMessage("Biến thể màu “" + colorName + "” - Size " + sizeName + " đã tồn tại cho sản phẩm này.", false);
                    return;
                }

                string sku = (txtSKU.Text ?? string.Empty).Trim();
                if (sku.Length == 0)
                {
                    sku = GenerateUniqueSku(db, productId, sizeName);
                }

                if (sku.Length > 60)
                {
                    SetVariantMessage("SKU tối đa 60 ký tự.", false);
                    return;
                }

                string skuNormalized = sku.ToUpperInvariant();
                if (db.ProductVariants.Any(v => v.VariantID != variantId && v.SKU != null && v.SKU.ToUpper() == skuNormalized))
                {
                    SetVariantMessage("Mã SKU “" + sku + "” đã tồn tại. Vui lòng nhập SKU khác.", false);
                    return;
                }

                if (variantId == 0)
                {
                    var variant = new ProductVariant
                    {
                        ProductID = productId,
                        SKU = sku,
                        ColorName = colorName,
                        SizeName = sizeName,
                        StockQuantity = stockQuantity
                    };

                    db.ProductVariants.Add(variant);
                    db.SaveChanges();
                    SetVariantMessage("Đã thêm biến thể “" + colorName + " / Size " + sizeName + "”.", true);
                }
                else
                {
                    var variant = db.ProductVariants.Find(variantId);
                    if (variant == null)
                    {
                        SetVariantMessage("Không tìm thấy biến thể cần sửa.", false);
                        BindVariants();
                        return;
                    }

                    variant.ProductID = productId;
                    variant.SKU = sku;
                    variant.ColorName = colorName;
                    variant.SizeName = sizeName;
                    variant.StockQuantity = stockQuantity;
                    db.SaveChanges();
                    SetVariantMessage("Đã lưu thay đổi biến thể “" + colorName + " / Size " + sizeName + "”.", true);
                }
            }

            BindVariants();
            ClearVariantForm();
        }

        protected void btnCancelVariant_Click(object sender, EventArgs e)
        {
            ClearVariantForm();
            lblVariantMessage.Visible = false;
        }

        protected void rptVariants_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int variantId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out variantId))
            {
                SetVariantMessage("Mã biến thể không hợp lệ.", false);
                return;
            }

            if (e.CommandName == "UpdateStock")
            {
                UpdateStock(e, variantId);
                return;
            }

            if (e.CommandName == "Edit")
            {
                using (var db = new ShopDbContext())
                {
                    var variant = db.ProductVariants.Find(variantId);
                    if (variant == null)
                    {
                        SetVariantMessage("Không tìm thấy biến thể.", false);
                        return;
                    }

                    hfVariantID.Value = variant.VariantID.ToString(CultureInfo.InvariantCulture);
                    hfProductID.Value = variant.ProductID.ToString(CultureInfo.InvariantCulture);
                    txtSKU.Text = variant.SKU ?? string.Empty;
                    txtColorName.Text = variant.ColorName;
                    txtStockQuantity.Text = variant.StockQuantity.ToString(CultureInfo.InvariantCulture);
                    if (ddlSizeName.Items.FindByValue(variant.SizeName) != null)
                    {
                        ddlSizeName.SelectedValue = variant.SizeName;
                    }
                    else if (!string.IsNullOrWhiteSpace(variant.SizeName))
                    {
                        ddlSizeName.Items.Add(new ListItem(variant.SizeName, variant.SizeName));
                        ddlSizeName.SelectedValue = variant.SizeName;
                    }

                    btnSaveVariant.Text = "Lưu thay đổi";
                    btnCancelVariant.Visible = true;
                    litVariantFormMode.Text = "Đang sửa biến thể #" + variant.VariantID.ToString(CultureInfo.InvariantCulture);
                    lblVariantMessage.Visible = false;
                    Page.SetFocus(txtColorName);
                }

                return;
            }

            if (e.CommandName == "Delete")
            {
                using (var db = new ShopDbContext())
                {
                    var variant = db.ProductVariants.Find(variantId);
                    if (variant == null)
                    {
                        SetVariantMessage("Không tìm thấy biến thể.", false);
                        return;
                    }

                    if (db.OrderDetails.Any(od => od.VariantID == variantId))
                    {
                        SetVariantMessage("Không thể xóa biến thể đã có trong lịch sử đơn hàng. Hãy cập nhật tồn kho về 0.", false);
                        return;
                    }

                    string label = variant.ColorName + " / Size " + variant.SizeName;
                    db.ProductVariants.Remove(variant);
                    db.SaveChanges();
                    SetVariantMessage("Đã xóa biến thể “" + label + "”.", true);
                }

                BindVariants();
                ClearVariantForm();
            }
        }

        private void UpdateStock(RepeaterCommandEventArgs e, int variantId)
        {
            var quantityBox = e.Item.FindControl("txtStockQuantityEdit") as TextBox;
            if (quantityBox == null)
            {
                SetVariantMessage("Không tìm thấy ô số lượng tồn kho.", false);
                return;
            }

            int stockQuantity;
            if (!int.TryParse(quantityBox.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out stockQuantity) || stockQuantity < 0)
            {
                SetVariantMessage("Số lượng tồn kho phải là số nguyên không âm.", false);
                return;
            }

            if (stockQuantity > 999999)
            {
                SetVariantMessage("Số lượng tồn kho tối đa 999999.", false);
                return;
            }

            using (var db = new ShopDbContext())
            {
                var variant = db.ProductVariants.Find(variantId);
                if (variant == null)
                {
                    SetVariantMessage("Không tìm thấy biến thể.", false);
                    return;
                }

                variant.StockQuantity = stockQuantity;
                db.SaveChanges();
                SetVariantMessage("Đã cập nhật tồn kho “" + variant.ColorName + " / Size " + variant.SizeName + "” thành " + stockQuantity.ToString(CultureInfo.InvariantCulture) + ".", true);
            }

            BindVariants();
        }

        private void BindProducts()
        {
            string selectedProduct = hfProductID.Value;
            if (string.IsNullOrEmpty(selectedProduct))
            {
                selectedProduct = ddlProduct.SelectedValue;
            }

            using (var db = new ShopDbContext())
            {
                var products = db.Products.OrderBy(p => p.ProductName).ToList();
                ddlProduct.Items.Clear();
                ddlProduct.Items.Add(new ListItem("Chọn sản phẩm…", string.Empty));
                foreach (var product in products)
                {
                    string value = product.ProductID.ToString(CultureInfo.InvariantCulture);
                    ddlProduct.Items.Add(new ListItem(product.ProductName + " (#" + value + ")", value));
                }

                if (!string.IsNullOrEmpty(selectedProduct) && ddlProduct.Items.FindByValue(selectedProduct) != null)
                {
                    ddlProduct.SelectedValue = selectedProduct;
                }
                else
                {
                    ddlProduct.SelectedIndex = 0;
                }

                pnlNoProduct.Visible = products.Count == 0;
            }

            hfProductID.Value = ddlProduct.SelectedValue ?? string.Empty;
            SetSelectedProduct();
            BindVariants();
        }

        private void BindVariants()
        {
            int productId;
            if (!int.TryParse(hfProductID.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out productId) || productId <= 0)
            {
                rptVariants.DataSource = null;
                rptVariants.DataBind();
                litVariantCount.Text = "0";
                pnlEmptyVariants.Visible = true;
                pnlVariantForm.Visible = false;
                return;
            }

            using (var db = new ShopDbContext())
            {
                var variants = db.ProductVariants
                    .Include(v => v.Product)
                    .Where(v => v.ProductID == productId)
                    .ToList()
                    .OrderBy(v => v.ColorName)
                    .ThenBy(v => SizeRank(v.SizeName))
                    .ThenBy(v => v.SKU)
                    .ToList();

                rptVariants.DataSource = variants;
                rptVariants.DataBind();
                litVariantCount.Text = variants.Count.ToString(CultureInfo.InvariantCulture);
                pnlEmptyVariants.Visible = variants.Count == 0;
                pnlVariantForm.Visible = db.Products.Any(p => p.ProductID == productId);
            }
        }

        private void SetSelectedProduct()
        {
            int productId;
            if (!int.TryParse(hfProductID.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out productId) || productId <= 0)
            {
                litSelectedProduct.Text = "Chưa chọn sản phẩm.";
                pnlVariantForm.Visible = false;
                return;
            }

            using (var db = new ShopDbContext())
            {
                var product = db.Products.Find(productId);
                if (product == null)
                {
                    litSelectedProduct.Text = "Không tìm thấy sản phẩm.";
                    pnlVariantForm.Visible = false;
                    return;
                }

                litSelectedProduct.Text = "Sản phẩm đang chọn: " + HttpUtility.HtmlEncode(product.ProductName) + " (#" + product.ProductID.ToString(CultureInfo.InvariantCulture) + ")";
                pnlVariantForm.Visible = true;
            }
        }

        private void ClearVariantForm()
        {
            hfVariantID.Value = "0";
            txtSKU.Text = string.Empty;
            txtColorName.Text = string.Empty;
            txtStockQuantity.Text = "0";
            if (ddlSizeName.Items.FindByValue("S") != null)
            {
                ddlSizeName.SelectedValue = "S";
            }

            btnSaveVariant.Text = "Thêm biến thể";
            btnCancelVariant.Visible = false;
            litVariantFormMode.Text = "Thêm biến thể mới";
        }

        private void SetVariantMessage(string message, bool success)
        {
            lblVariantMessage.Visible = true;
            lblVariantMessage.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
            lblVariantMessage.CssClass = success
                ? "mt-4 block border border-green-200 bg-green-50 p-3 text-sm font-medium text-green-900"
                : "mt-4 block border border-red-200 bg-red-50 p-3 text-sm font-medium text-red-800";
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

        private static string GenerateUniqueSku(ShopDbContext db, int productId, string sizeName)
        {
            string cleanSize = (sizeName ?? "SZ").Trim().ToUpperInvariant();
            string candidate;
            do
            {
                string suffix = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
                candidate = "NV-" + productId.ToString(CultureInfo.InvariantCulture) + "-" + cleanSize + "-" + suffix;
            }
            while (db.ProductVariants.Any(v => v.SKU == candidate));

            return candidate;
        }

        protected string StockBadgeCss(object value)
        {
            int stock = Convert.ToInt32(value ?? 0, CultureInfo.InvariantCulture);
            if (stock <= 0)
            {
                return "inline-flex border border-red-300 bg-red-50 px-2 py-0.5 text-xs font-semibold text-red-700";
            }
            if (stock < 5)
            {
                return "inline-flex border border-amber-300 bg-amber-50 px-2 py-0.5 text-xs font-semibold text-amber-800";
            }
            return "font-semibold text-neutral-900";
        }

        protected string FormatStockLabel(object value)
        {
            int stock = Convert.ToInt32(value ?? 0, CultureInfo.InvariantCulture);
            if (stock <= 0)
            {
                return "Hết hàng (0)";
            }
            if (stock < 5)
            {
                return "Sắp hết (" + stock.ToString(CultureInfo.InvariantCulture) + ")";
            }
            return stock.ToString(CultureInfo.InvariantCulture);
        }

        protected string Encode(object value)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty);
        }
    }
}
