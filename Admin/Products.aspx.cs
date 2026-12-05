using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Models;

namespace NovaShop.Admin
{
    public partial class Products : Page
    {
        protected global::System.Web.UI.WebControls.DropDownList ddlCategoryFilter;
        protected global::System.Web.UI.WebControls.Button btnFilterProducts;
        protected global::System.Web.UI.WebControls.Button btnClearProductFilters;
        protected global::System.Web.UI.WebControls.Repeater rptProducts;
        protected global::System.Web.UI.WebControls.Literal litProductCount;
        protected global::System.Web.UI.WebControls.Panel pnlEmptyProducts;
        protected global::System.Web.UI.WebControls.Literal litProductFormMode;
        protected global::System.Web.UI.WebControls.Label lblProductMessage;
        protected global::System.Web.UI.WebControls.HiddenField hfProductID;
        protected global::System.Web.UI.WebControls.TextBox txtProductName;
        protected global::System.Web.UI.WebControls.DropDownList ddlCategory;
        protected global::System.Web.UI.WebControls.TextBox txtPrice;
        protected global::System.Web.UI.WebControls.TextBox txtSalePrice;
        protected global::System.Web.UI.WebControls.TextBox txtThumbnail;
        protected global::System.Web.UI.WebControls.FileUpload fuProductImage;
        protected global::System.Web.UI.WebControls.TextBox txtDescription;
        protected global::System.Web.UI.WebControls.CheckBox chkIsFeatured;
        protected global::System.Web.UI.WebControls.CheckBox chkProductIsActive;
        protected global::System.Web.UI.WebControls.Button btnSaveProduct;
        protected global::System.Web.UI.WebControls.Button btnCancelProduct;

        protected void Page_Init(object sender, EventArgs e)
        {
            UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        }

        private const long MaxImageBytes = 5 * 1024 * 1024;
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCategoryDropdowns();
                ClearProductForm();

                int categoryId;
                if (int.TryParse(Request.QueryString["categoryId"], NumberStyles.Integer, CultureInfo.InvariantCulture, out categoryId) && categoryId > 0)
                {
                    string value = categoryId.ToString(CultureInfo.InvariantCulture);
                    if (ddlCategoryFilter.Items.FindByValue(value) != null)
                    {
                        ddlCategoryFilter.SelectedValue = value;
                    }
                }

                BindProducts();
            }
        }

        protected void ddlCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindProducts();
        }

        protected void btnFilterProducts_Click(object sender, EventArgs e)
        {
            BindProducts();
        }

        protected void btnClearProductFilters_Click(object sender, EventArgs e)
        {
            if (ddlCategoryFilter.Items.Count > 0)
            {
                ddlCategoryFilter.SelectedIndex = 0;
            }

            BindProducts();
        }

        protected void btnSaveProduct_Click(object sender, EventArgs e)
        {
            Page.Validate("Product");
            if (!Page.IsValid)
            {
                return;
            }

            int productId;
            if (!int.TryParse(hfProductID.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out productId))
            {
                productId = 0;
            }

            string productName = (txtProductName.Text ?? string.Empty).Trim();
            if (productName.Length == 0)
            {
                SetProductMessage("Nhập tên sản phẩm.", false);
                return;
            }

            if (productName.Length > 200)
            {
                SetProductMessage("Tên sản phẩm tối đa 200 ký tự.", false);
                return;
            }

            int categoryId;
            if (!int.TryParse(ddlCategory.SelectedValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out categoryId) || categoryId <= 0)
            {
                SetProductMessage("Chọn danh mục hợp lệ.", false);
                return;
            }

            decimal price;
            if (!TryParseMoney(txtPrice.Text, out price) || price < 0)
            {
                SetProductMessage("Giá gốc phải là số không âm.", false);
                return;
            }

            decimal? salePrice = null;
            string salePriceText = (txtSalePrice.Text ?? string.Empty).Trim();
            if (salePriceText.Length > 0)
            {
                decimal parsedSalePrice;
                if (!TryParseMoney(salePriceText, out parsedSalePrice) || parsedSalePrice < 0)
                {
                    SetProductMessage("Giá sale phải là số không âm.", false);
                    return;
                }

                if (parsedSalePrice >= price)
                {
                    SetProductMessage("Giá sale phải nhỏ hơn giá gốc.", false);
                    return;
                }

                salePrice = parsedSalePrice;
            }

            string uploadError;
            string uploadedImage = SaveProductImage(fuProductImage, out uploadError);
            if (!string.IsNullOrEmpty(uploadError))
            {
                SetProductMessage(uploadError, false);
                return;
            }

            string thumbnail = uploadedImage;
            if (thumbnail == null)
            {
                string thumbnailText = (txtThumbnail.Text ?? string.Empty).Trim();
                thumbnail = thumbnailText.Length == 0 ? null : thumbnailText;
                if (thumbnail != null && thumbnail.Length > 500)
                {
                    SetProductMessage("URL ảnh tối đa 500 ký tự.", false);
                    return;
                }
            }

            using (var db = new ShopDbContext())
            {
                if (!db.Categories.Any(c => c.CategoryID == categoryId))
                {
                    SetProductMessage("Danh mục đã chọn không còn tồn tại.", false);
                    return;
                }

                try
                {
                    if (productId == 0)
                    {
                        var product = new Product
                        {
                            CategoryID = categoryId,
                            ProductName = productName,
                            Price = price,
                            SalePrice = salePrice,
                            Thumbnail = thumbnail,
                            Description = (txtDescription.Text ?? string.Empty).Trim(),
                            IsFeatured = chkIsFeatured.Checked,
                            IsActive = chkProductIsActive.Checked,
                            CreatedAt = DateTime.Now
                        };

                        db.Products.Add(product);
                        db.SaveChanges();
                        SetProductMessage("Đã thêm sản phẩm “" + productName + "”.", true);
                    }
                    else
                    {
                        var product = db.Products.Find(productId);
                        if (product == null)
                        {
                            SetProductMessage("Không tìm thấy sản phẩm cần sửa.", false);
                            BindProducts();
                            return;
                        }

                        product.CategoryID = categoryId;
                        product.ProductName = productName;
                        product.Price = price;
                        product.SalePrice = salePrice;
                        product.Thumbnail = thumbnail;
                        product.Description = (txtDescription.Text ?? string.Empty).Trim();
                        product.IsFeatured = chkIsFeatured.Checked;
                        product.IsActive = chkProductIsActive.Checked;
                        db.SaveChanges();
                        SetProductMessage("Đã lưu thay đổi sản phẩm “" + productName + "”.", true);
                    }
                }
                catch (Exception ex)
                {
                    if (uploadedImage != null)
                    {
                        DeleteUploadedImage(uploadedImage);
                    }

                    SetProductMessage("Không lưu được sản phẩm. Kiểm tra dữ liệu và thử lại. " + ex.Message, false);
                    return;
                }
            }

            BindCategoryDropdowns();
            BindProducts();
            ClearProductForm();
        }

        protected void btnCancelProduct_Click(object sender, EventArgs e)
        {
            ClearProductForm();
        }

        protected void rptProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int productId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out productId))
            {
                SetProductMessage("Mã sản phẩm không hợp lệ.", false);
                return;
            }

            if (e.CommandName == "Edit")
            {
                using (var db = new ShopDbContext())
                {
                    var product = db.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductID == productId);
                    if (product == null)
                    {
                        SetProductMessage("Không tìm thấy sản phẩm.", false);
                        return;
                    }

                    hfProductID.Value = product.ProductID.ToString(CultureInfo.InvariantCulture);
                    txtProductName.Text = product.ProductName;
                    if (ddlCategory.Items.FindByValue(product.CategoryID.ToString(CultureInfo.InvariantCulture)) != null)
                    {
                        ddlCategory.SelectedValue = product.CategoryID.ToString(CultureInfo.InvariantCulture);
                    }

                    txtPrice.Text = product.Price.ToString("0.##", CultureInfo.CurrentCulture);
                    txtSalePrice.Text = product.SalePrice.HasValue ? product.SalePrice.Value.ToString("0.##", CultureInfo.CurrentCulture) : string.Empty;
                    txtThumbnail.Text = product.Thumbnail ?? string.Empty;
                    txtDescription.Text = product.Description ?? string.Empty;
                    chkIsFeatured.Checked = product.IsFeatured;
                    chkProductIsActive.Checked = product.IsActive;
                    btnSaveProduct.Text = "Lưu thay đổi";
                    btnCancelProduct.Visible = true;
                    litProductFormMode.Text = "Đang sửa sản phẩm #" + product.ProductID.ToString(CultureInfo.InvariantCulture);
                    Page.SetFocus("txtProductName");
                }

                return;
            }

            if (e.CommandName == "ToggleActive")
            {
                using (var db = new ShopDbContext())
                {
                    var product = db.Products.Find(productId);
                    if (product == null)
                    {
                        SetProductMessage("Không tìm thấy sản phẩm.", false);
                        return;
                    }

                    product.IsActive = !product.IsActive;
                    db.SaveChanges();
                    SetProductMessage(product.IsActive ? "Đã bật bán sản phẩm." : "Đã ngừng bán sản phẩm.", true);
                }

                BindProducts();
                return;
            }

            if (e.CommandName == "Delete")
            {
                DeleteProduct(productId);
            }
        }

        private void BindCategoryDropdowns()
        {
            string selectedCategory = ddlCategory.SelectedValue;
            string selectedFilter = ddlCategoryFilter.SelectedValue;

            using (var db = new ShopDbContext())
            {
                var categories = db.Categories.OrderBy(c => c.DisplayOrder).ThenBy(c => c.CategoryName).ToList();

                ddlCategoryFilter.Items.Clear();
                ddlCategoryFilter.Items.Add(new ListItem("Tất cả danh mục", string.Empty));
                ddlCategory.Items.Clear();

                foreach (var category in categories)
                {
                    string value = category.CategoryID.ToString(CultureInfo.InvariantCulture);
                    string suffix = category.IsActive ? string.Empty : " (đang ẩn)";
                    ddlCategoryFilter.Items.Add(new ListItem(category.CategoryName + suffix, value));
                    ddlCategory.Items.Add(new ListItem(category.CategoryName + suffix, value));
                }
            }

            if (!string.IsNullOrEmpty(selectedFilter) && ddlCategoryFilter.Items.FindByValue(selectedFilter) != null)
            {
                ddlCategoryFilter.SelectedValue = selectedFilter;
            }

            if (!string.IsNullOrEmpty(selectedCategory) && ddlCategory.Items.FindByValue(selectedCategory) != null)
            {
                ddlCategory.SelectedValue = selectedCategory;
            }
        }

        private void BindProducts()
        {
            int categoryId;
            if (!int.TryParse(ddlCategoryFilter.SelectedValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out categoryId))
            {
                categoryId = 0;
            }

            using (var db = new ShopDbContext())
            {
                var query = db.Products
                    .Include(p => p.Category)
                    .Include(p => p.Variants)
                    .AsQueryable();

                if (categoryId > 0)
                {
                    query = query.Where(p => p.CategoryID == categoryId);
                }

                var products = query.OrderBy(p => p.ProductName).ToList();
                rptProducts.DataSource = products;
                rptProducts.DataBind();
                litProductCount.Text = products.Count.ToString(VietnameseCulture);
                pnlEmptyProducts.Visible = products.Count == 0;
            }
        }

        private void DeleteProduct(int productId)
        {
            using (var db = new ShopDbContext())
            {
                var product = db.Products.Find(productId);
                if (product == null)
                {
                    SetProductMessage("Không tìm thấy sản phẩm.", false);
                    return;
                }

                var variantIds = db.ProductVariants.Where(v => v.ProductID == productId).Select(v => v.VariantID).ToList();
                if (variantIds.Count > 0 && db.OrderDetails.Any(od => variantIds.Contains(od.VariantID)))
                {
                    SetProductMessage("Không xóa sản phẩm đã có trong lịch sử đơn hàng. Hãy ngừng bán sản phẩm thay vì xóa.", false);
                    return;
                }

                var images = db.ProductImages.Where(i => i.ProductID == productId).ToList();
                foreach (var image in images)
                {
                    db.ProductImages.Remove(image);
                }

                var variants = db.ProductVariants.Where(v => v.ProductID == productId).ToList();
                foreach (var variant in variants)
                {
                    db.ProductVariants.Remove(variant);
                }

                db.Products.Remove(product);
                db.SaveChanges();
                SetProductMessage("Đã xóa sản phẩm.", true);
            }

            BindProducts();
            ClearProductForm();
        }

        private void ClearProductForm()
        {
            hfProductID.Value = "0";
            txtProductName.Text = string.Empty;
            txtPrice.Text = "0";
            txtSalePrice.Text = string.Empty;
            txtThumbnail.Text = string.Empty;
            txtDescription.Text = string.Empty;
            chkIsFeatured.Checked = false;
            chkProductIsActive.Checked = true;
            btnSaveProduct.Text = "Thêm sản phẩm";
            btnCancelProduct.Visible = false;
            litProductFormMode.Text = "Thêm sản phẩm mới";

            if (ddlCategory.Items.Count > 0 && string.IsNullOrEmpty(ddlCategory.SelectedValue))
            {
                ddlCategory.SelectedIndex = 0;
            }
        }

        private void SetProductMessage(string message, bool success)
        {
            lblProductMessage.Text = message;
            lblProductMessage.CssClass = success ? "mt-4 block text-sm font-medium text-green-800" : "mt-4 block text-sm font-medium text-red-700";
        }

        private string SaveProductImage(FileUpload upload, out string error)
        {
            error = string.Empty;
            if (upload == null || !upload.HasFile)
            {
                return null;
            }

            string extension = Path.GetExtension(upload.FileName ?? string.Empty).ToLowerInvariant();
            if (Array.IndexOf(AllowedImageExtensions, extension) < 0)
            {
                error = "Ảnh chỉ hỗ trợ JPG, PNG, GIF hoặc WebP.";
                return null;
            }

            if (upload.PostedFile.ContentLength <= 0)
            {
                error = "File ảnh rỗng. Chọn ảnh khác.";
                return null;
            }

            if (upload.PostedFile.ContentLength > MaxImageBytes)
            {
                error = "Ảnh tối đa 5 MB.";
                return null;
            }

            try
            {
                string directory = Server.MapPath("~/Assets/images/products/");
                Directory.CreateDirectory(directory);
                string fileName = Guid.NewGuid().ToString("N") + extension;
                string fullPath = Path.Combine(directory, fileName);
                upload.SaveAs(fullPath);
                return "~/Assets/images/products/" + fileName;
            }
            catch (Exception ex)
            {
                error = "Không lưu được ảnh upload. Kiểm tra quyền thư mục ~/Assets/images/products/. " + ex.Message;
                return null;
            }
        }

        private void DeleteUploadedImage(string imageUrl)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.StartsWith("~/Assets/images/products/", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                string fullPath = Server.MapPath(imageUrl);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch
            {
            }
        }

        private bool TryParseMoney(string text, out decimal value)
        {
            string trimmed = (text ?? string.Empty).Trim();
            if (decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
            {
                return true;
            }

            return decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        protected string FormatMoney(object value)
        {
            decimal amount = ConvertMoney(value);
            return amount.ToString("N0", VietnameseCulture) + " ₫";
        }

        protected bool HasProductImage(object value)
        {
            return !string.IsNullOrWhiteSpace(Convert.ToString(value, CultureInfo.InvariantCulture));
        }

        protected string ResolveProductImageUrl(object value)
        {
            string url = (Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty).Trim();
            if (url.Length == 0)
            {
                return string.Empty;
            }

            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
            {
                return url;
            }

            if (url.StartsWith("~/") || url.StartsWith("/"))
            {
                return ResolveUrl(url);
            }

            return ResolveUrl("~/" + url.TrimStart('/'));
        }

        protected string Encode(object value)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty);
        }

        private static decimal ConvertMoney(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return 0m;
            }

            if (value is decimal)
            {
                return (decimal)value;
            }

            decimal amount;
            if (decimal.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            {
                return amount;
            }

            return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
        }
    }
}
