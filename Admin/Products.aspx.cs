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
        protected global::System.Web.UI.WebControls.Panel pnlProductFilter;
        protected global::System.Web.UI.WebControls.Label lblSearchProduct;
        protected global::System.Web.UI.WebControls.TextBox txtSearchProduct;
        protected global::System.Web.UI.WebControls.Label lblCategoryFilter;
        protected global::System.Web.UI.WebControls.DropDownList ddlCategoryFilter;
        protected global::System.Web.UI.WebControls.Button btnFilterProducts;
        protected global::System.Web.UI.WebControls.Button btnClearProductFilters;
        protected global::System.Web.UI.WebControls.Literal litProductCount;
        protected global::System.Web.UI.WebControls.Repeater rptProducts;
        protected global::System.Web.UI.WebControls.Panel pnlEmptyProducts;
        protected global::System.Web.UI.WebControls.Panel pnlProductPager;
        protected global::System.Web.UI.WebControls.Literal litProductPageInfo;
        protected global::System.Web.UI.WebControls.Button btnProductPrev;
        protected global::System.Web.UI.WebControls.Button btnProductNext;
        protected global::System.Web.UI.WebControls.Literal litProductFormMode;
        protected global::System.Web.UI.WebControls.Label lblProductMessage;
        protected global::System.Web.UI.WebControls.ValidationSummary vsProduct;
        protected global::System.Web.UI.WebControls.HiddenField hfProductID;
        protected global::System.Web.UI.WebControls.Label lblProductName;
        protected global::System.Web.UI.WebControls.TextBox txtProductName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvProductName;
        protected global::System.Web.UI.WebControls.Label lblCategory;
        protected global::System.Web.UI.WebControls.DropDownList ddlCategory;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvCategory;
        protected global::System.Web.UI.WebControls.Label lblPrice;
        protected global::System.Web.UI.WebControls.TextBox txtPrice;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvPrice;
        protected global::System.Web.UI.WebControls.RangeValidator rvPrice;
        protected global::System.Web.UI.WebControls.Label lblSalePrice;
        protected global::System.Web.UI.WebControls.TextBox txtSalePrice;
        protected global::System.Web.UI.WebControls.RangeValidator rvSalePrice;
        protected global::System.Web.UI.WebControls.CompareValidator cvSalePrice;
        protected global::System.Web.UI.WebControls.Label lblThumbnail;
        protected global::System.Web.UI.WebControls.TextBox txtThumbnail;
        protected global::System.Web.UI.WebControls.Label lblProductImage;
        protected global::System.Web.UI.WebControls.FileUpload fuProductImage;
        protected global::System.Web.UI.WebControls.Label lblDescription;
        protected global::System.Web.UI.WebControls.TextBox txtDescription;
        protected global::System.Web.UI.WebControls.CheckBox chkIsFeatured;
        protected global::System.Web.UI.WebControls.Label lblIsFeatured;
        protected global::System.Web.UI.WebControls.CheckBox chkProductIsActive;
        protected global::System.Web.UI.WebControls.Label lblProductIsActive;
        protected global::System.Web.UI.WebControls.Button btnSaveProduct;
        protected global::System.Web.UI.WebControls.Button btnCancelProduct;

        private const int ProductPageSize = 10;
        private const long MaxImageBytes = 5 * 1024 * 1024;
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");

        private int CurrentPage
        {
            get
            {
                object val = ViewState["ProductPage"];
                int page = val is int ? (int)val : 1;
                return page < 1 ? 1 : page;
            }
            set
            {
                ViewState["ProductPage"] = value < 1 ? 1 : value;
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        }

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

                string kw = Request.QueryString["kw"];
                if (!string.IsNullOrWhiteSpace(kw))
                {
                    txtSearchProduct.Text = kw.Trim();
                }

                BindProducts();
            }
        }

        protected void ddlCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindProducts();
        }

        protected void btnFilterProducts_Click(object sender, EventArgs e)
        {
            CurrentPage = 1;
            BindProducts();
        }

        protected void btnClearProductFilters_Click(object sender, EventArgs e)
        {
            txtSearchProduct.Text = string.Empty;
            if (ddlCategoryFilter.Items.Count > 0)
            {
                ddlCategoryFilter.SelectedIndex = 0;
            }

            CurrentPage = 1;
            BindProducts();
        }

        protected void btnProductPrev_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 1)
            {
                CurrentPage = CurrentPage - 1;
            }

            BindProducts();
        }

        protected void btnProductNext_Click(object sender, EventArgs e)
        {
            CurrentPage = CurrentPage + 1;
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
            if (!TryParseMoney(txtPrice.Text, out price) || price <= 0)
            {
                SetProductMessage("Giá gốc phải lớn hơn 0.", false);
                return;
            }

            decimal? salePrice = null;
            string salePriceText = (txtSalePrice.Text ?? string.Empty).Trim();
            if (salePriceText.Length > 0)
            {
                decimal parsedSalePrice;
                if (!TryParseMoney(salePriceText, out parsedSalePrice) || parsedSalePrice <= 0)
                {
                    SetProductMessage("Giá sale phải lớn hơn 0 (hoặc để trống nếu không giảm giá).", false);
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
                if (thumbnail != null)
                {
                    if (thumbnail.Length > 500)
                    {
                        SetProductMessage("Đường dẫn ảnh tối đa 500 ký tự.", false);
                        return;
                    }

                    if (!IsValidThumbnailPath(thumbnail))
                    {
                        SetProductMessage("Đường dẫn ảnh không hợp lệ. Chỉ chấp nhận URL http://, https:// hoặc đường dẫn nội bộ bắt đầu bằng ~/ hoặc /.", false);
                        return;
                    }
                }
            }

            string orphanOldThumbnail = null;

            using (var db = new ShopDbContext())
            {
                if (!db.Categories.Any(c => c.CategoryID == categoryId))
                {
                    if (uploadedImage != null)
                    {
                        DeleteUploadedImage(uploadedImage);
                    }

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
                            if (uploadedImage != null)
                            {
                                DeleteUploadedImage(uploadedImage);
                            }

                            SetProductMessage("Không tìm thấy sản phẩm cần sửa.", false);
                            BindProducts();
                            return;
                        }

                        string previousThumbnail = product.Thumbnail;

                        product.CategoryID = categoryId;
                        product.ProductName = productName;
                        product.Price = price;
                        product.SalePrice = salePrice;
                        product.Thumbnail = thumbnail;
                        product.Description = (txtDescription.Text ?? string.Empty).Trim();
                        product.IsFeatured = chkIsFeatured.Checked;
                        product.IsActive = chkProductIsActive.Checked;
                        db.SaveChanges();

                        // Đánh dấu xóa ảnh upload cũ nếu đã đổi sang ảnh khác và không còn sản phẩm nào dùng chung
                        if (!string.IsNullOrWhiteSpace(previousThumbnail) &&
                            previousThumbnail.StartsWith("~/Assets/images/products/", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(previousThumbnail, thumbnail, StringComparison.OrdinalIgnoreCase) &&
                            !db.Products.Any(p => p.ProductID != productId && p.Thumbnail == previousThumbnail))
                        {
                            orphanOldThumbnail = previousThumbnail;
                        }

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

            if (!string.IsNullOrWhiteSpace(orphanOldThumbnail))
            {
                DeleteUploadedImage(orphanOldThumbnail);
            }

            BindCategoryDropdowns();
            BindProducts();
            ClearProductForm();
        }

        protected void btnCancelProduct_Click(object sender, EventArgs e)
        {
            ClearProductForm();
            lblProductMessage.Visible = false;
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
                    string catVal = product.CategoryID.ToString(CultureInfo.InvariantCulture);
                    if (ddlCategory.Items.FindByValue(catVal) != null)
                    {
                        ddlCategory.SelectedValue = catVal;
                    }

                    txtPrice.Text = product.Price.ToString("0.##", CultureInfo.InvariantCulture);
                    txtSalePrice.Text = product.SalePrice.HasValue ? product.SalePrice.Value.ToString("0.##", CultureInfo.InvariantCulture) : string.Empty;
                    txtThumbnail.Text = product.Thumbnail ?? string.Empty;
                    txtDescription.Text = product.Description ?? string.Empty;
                    chkIsFeatured.Checked = product.IsFeatured;
                    chkProductIsActive.Checked = product.IsActive;
                    btnSaveProduct.Text = "Lưu thay đổi";
                    btnCancelProduct.Visible = true;
                    litProductFormMode.Text = "Đang sửa sản phẩm #" + product.ProductID.ToString(CultureInfo.InvariantCulture);
                    lblProductMessage.Visible = false;
                    Page.SetFocus(txtProductName);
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
                    SetProductMessage(product.IsActive
                        ? "Đã mở bán lại sản phẩm “" + product.ProductName + "”."
                        : "Đã ngừng bán sản phẩm “" + product.ProductName + "”.", true);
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
                ddlCategory.Items.Add(new ListItem("— Chọn danh mục —", string.Empty));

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

            string keyword = (txtSearchProduct.Text ?? string.Empty).Trim();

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

                if (keyword.Length > 0)
                {
                    string numericCandidate = keyword.TrimStart('#');
                    int parsedId;
                    if (int.TryParse(numericCandidate, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedId) && parsedId > 0)
                    {
                        query = query.Where(p => p.ProductID == parsedId || p.ProductName.Contains(keyword));
                    }
                    else
                    {
                        query = query.Where(p => p.ProductName.Contains(keyword));
                    }
                }

                int totalCount = query.Count();
                int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)ProductPageSize));
                int currentPage = CurrentPage;
                if (currentPage > totalPages)
                {
                    currentPage = totalPages;
                    CurrentPage = currentPage;
                }

                var products = query
                    .OrderByDescending(p => p.CreatedAt)
                    .ThenBy(p => p.ProductName)
                    .Skip((currentPage - 1) * ProductPageSize)
                    .Take(ProductPageSize)
                    .ToList()
                    .Select(p => new ProductListItem
                    {
                        ProductID = p.ProductID,
                        ProductName = p.ProductName,
                        CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty,
                        Price = p.Price,
                        EffectivePrice = p.EffectivePrice,
                        HasSale = p.HasSale,
                        DiscountPercent = p.DiscountPercent,
                        Thumbnail = p.Thumbnail,
                        IsFeatured = p.IsFeatured,
                        IsActive = p.IsActive,
                        VariantCount = p.Variants == null ? 0 : p.Variants.Count,
                        TotalStock = p.Variants == null ? 0 : p.Variants.Sum(v => v.StockQuantity)
                    })
                    .ToList();

                rptProducts.DataSource = products;
                rptProducts.DataBind();
                litProductCount.Text = totalCount.ToString("N0", VietnameseCulture);
                pnlEmptyProducts.Visible = totalCount == 0;

                pnlProductPager.Visible = totalPages > 1;
                litProductPageInfo.Text = string.Format(
                    VietnameseCulture,
                    "Trang {0} / {1} (tổng {2:N0} sản phẩm)",
                    currentPage,
                    totalPages,
                    totalCount);
                btnProductPrev.Enabled = currentPage > 1;
                btnProductNext.Enabled = currentPage < totalPages;
            }
        }

        private void DeleteProduct(int productId)
        {
            string localThumbToDelete = null;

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
                    SetProductMessage("Không thể xóa sản phẩm đã phát sinh đơn hàng. Hãy bấm “Ngừng bán” để ẩn sản phẩm khỏi cửa hàng.", false);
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

                string deletedName = product.ProductName;
                localThumbToDelete = product.Thumbnail;

                db.Products.Remove(product);
                db.SaveChanges();
                SetProductMessage("Đã xóa sản phẩm “" + deletedName + "”.", true);
            }

            if (!string.IsNullOrWhiteSpace(localThumbToDelete))
            {
                DeleteUploadedImage(localThumbToDelete);
            }

            BindProducts();
            ClearProductForm();
        }

        private void ClearProductForm()
        {
            hfProductID.Value = "0";
            txtProductName.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtSalePrice.Text = string.Empty;
            txtThumbnail.Text = string.Empty;
            txtDescription.Text = string.Empty;
            chkIsFeatured.Checked = false;
            chkProductIsActive.Checked = true;
            btnSaveProduct.Text = "Thêm sản phẩm";
            btnCancelProduct.Visible = false;
            litProductFormMode.Text = "Thêm sản phẩm mới";

            if (ddlCategory.Items.Count > 1 && string.IsNullOrEmpty(ddlCategory.SelectedValue))
            {
                ddlCategory.SelectedIndex = 1;
            }
        }

        private void SetProductMessage(string message, bool success)
        {
            lblProductMessage.Visible = true;
            lblProductMessage.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
            lblProductMessage.CssClass = success
                ? "mt-4 block border border-green-200 bg-green-50 p-3 text-sm font-medium text-green-900"
                : "mt-4 block border border-red-200 bg-red-50 p-3 text-sm font-medium text-red-800";
        }

        private static bool IsValidThumbnailPath(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return true;
            }

            string trimmed = value.Trim();
            if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                Uri parsed;
                return Uri.TryCreate(trimmed, UriKind.Absolute, out parsed) &&
                       (parsed.Scheme == Uri.UriSchemeHttp || parsed.Scheme == Uri.UriSchemeHttps);
            }

            if (trimmed.StartsWith("~/", StringComparison.Ordinal) || trimmed.StartsWith("/", StringComparison.Ordinal))
            {
                return trimmed.IndexOf("..", StringComparison.Ordinal) < 0 &&
                       trimmed.IndexOf('\r') < 0 &&
                       trimmed.IndexOf('\n') < 0;
            }

            return false;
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
                error = "Ảnh chỉ hỗ trợ định dạng JPG, PNG, GIF hoặc WebP.";
                return null;
            }

            if (upload.PostedFile.ContentLength <= 0)
            {
                error = "File ảnh rỗng. Vui lòng chọn ảnh khác.";
                return null;
            }

            if (upload.PostedFile.ContentLength > MaxImageBytes)
            {
                error = "Dung lượng ảnh tối đa 5 MB.";
                return null;
            }

            try
            {
                string directory = Server.MapPath("~/Assets/images/products/");
                Directory.CreateDirectory(directory);
                string fileName = "nv-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + "-" + Guid.NewGuid().ToString("N").Substring(0, 8) + extension;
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
            if (decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
            {
                return true;
            }

            return decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.CurrentCulture, out value);
        }

        protected string StockSummaryCss(object totalStockObj)
        {
            int stock = Convert.ToInt32(totalStockObj ?? 0, CultureInfo.InvariantCulture);
            if (stock <= 0)
            {
                return "font-semibold text-red-600";
            }
            if (stock < 5)
            {
                return "font-semibold text-amber-700";
            }
            return "text-neutral-500";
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

            if (url.StartsWith("~/", StringComparison.Ordinal) || url.StartsWith("/", StringComparison.Ordinal))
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

        private sealed class ProductListItem
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public string CategoryName { get; set; }
            public decimal Price { get; set; }
            public decimal EffectivePrice { get; set; }
            public bool HasSale { get; set; }
            public int DiscountPercent { get; set; }
            public string Thumbnail { get; set; }
            public bool IsFeatured { get; set; }
            public bool IsActive { get; set; }
            public int VariantCount { get; set; }
            public int TotalStock { get; set; }
        }
    }
}
