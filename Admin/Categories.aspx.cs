using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Models;

namespace NovaShop.Admin
{
    public partial class Categories : Page
    {
        protected global::System.Web.UI.WebControls.Literal litCategoryCount;
        protected global::System.Web.UI.WebControls.Repeater rptCategories;
        protected global::System.Web.UI.WebControls.Panel pnlEmptyCategories;
        protected global::System.Web.UI.WebControls.Literal litCategoryFormMode;
        protected global::System.Web.UI.WebControls.Label lblCategoryMessage;
        protected global::System.Web.UI.WebControls.ValidationSummary vsCategory;
        protected global::System.Web.UI.WebControls.HiddenField hfCategoryID;
        protected global::System.Web.UI.WebControls.Label lblCategoryName;
        protected global::System.Web.UI.WebControls.TextBox txtCategoryName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvCategoryName;
        protected global::System.Web.UI.WebControls.Label lblCategorySlug;
        protected global::System.Web.UI.WebControls.TextBox txtSlug;
        protected global::System.Web.UI.WebControls.Label lblDisplayOrder;
        protected global::System.Web.UI.WebControls.TextBox txtDisplayOrder;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvDisplayOrder;
        protected global::System.Web.UI.WebControls.RangeValidator rvDisplayOrder;
        protected global::System.Web.UI.WebControls.CheckBox chkCategoryIsActive;
        protected global::System.Web.UI.WebControls.Label lblCategoryIsActive;
        protected global::System.Web.UI.WebControls.Button btnSaveCategory;
        protected global::System.Web.UI.WebControls.Button btnCancelCategory;

        protected void Page_Init(object sender, EventArgs e)
        {
            UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCategories();
                ClearCategoryForm();
            }
        }

        protected void btnSaveCategory_Click(object sender, EventArgs e)
        {
            Page.Validate("Category");
            if (!Page.IsValid)
            {
                return;
            }

            int categoryId;
            if (!int.TryParse(hfCategoryID.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out categoryId))
            {
                categoryId = 0;
            }

            string categoryName = (txtCategoryName.Text ?? string.Empty).Trim();
            if (categoryName.Length == 0)
            {
                SetCategoryMessage("Nhập tên danh mục.", false);
                return;
            }

            if (categoryName.Length > 100)
            {
                SetCategoryMessage("Tên danh mục tối đa 100 ký tự.", false);
                return;
            }

            int displayOrder;
            if (!int.TryParse(txtDisplayOrder.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out displayOrder) || displayOrder < 0)
            {
                SetCategoryMessage("Thứ tự hiển thị phải là số nguyên từ 0 trở lên.", false);
                return;
            }

            using (var db = new ShopDbContext())
            {
                string slug = MakeSlug((txtSlug.Text ?? string.Empty).Trim());
                if (string.IsNullOrWhiteSpace(slug))
                {
                    slug = MakeSlug(categoryName);
                }

                if (string.IsNullOrWhiteSpace(slug))
                {
                    slug = "danh-muc";
                }

                slug = EnsureUniqueSlug(db, slug, categoryId);
                bool isActive = chkCategoryIsActive.Checked;

                if (categoryId == 0)
                {
                    var category = new Category
                    {
                        CategoryName = categoryName,
                        Slug = slug,
                        DisplayOrder = displayOrder,
                        IsActive = isActive
                    };

                    db.Categories.Add(category);
                    db.SaveChanges();
                    SetCategoryMessage("Đã thêm danh mục “" + categoryName + "”.", true);
                }
                else
                {
                    var category = db.Categories.Find(categoryId);
                    if (category == null)
                    {
                        SetCategoryMessage("Không tìm thấy danh mục cần sửa.", false);
                        BindCategories();
                        return;
                    }

                    category.CategoryName = categoryName;
                    category.Slug = slug;
                    category.DisplayOrder = displayOrder;
                    category.IsActive = isActive;
                    db.SaveChanges();
                    SetCategoryMessage("Đã lưu thay đổi danh mục “" + categoryName + "”.", true);
                }
            }

            BindCategories();
            ClearCategoryForm();
        }

        protected void btnCancelCategory_Click(object sender, EventArgs e)
        {
            ClearCategoryForm();
            lblCategoryMessage.Visible = false;
        }

        protected void rptCategories_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int categoryId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out categoryId))
            {
                SetCategoryMessage("Mã danh mục không hợp lệ.", false);
                return;
            }

            if (e.CommandName == "Edit")
            {
                using (var db = new ShopDbContext())
                {
                    var category = db.Categories.Find(categoryId);
                    if (category == null)
                    {
                        SetCategoryMessage("Không tìm thấy danh mục.", false);
                        return;
                    }

                    hfCategoryID.Value = category.CategoryID.ToString(CultureInfo.InvariantCulture);
                    txtCategoryName.Text = category.CategoryName;
                    txtSlug.Text = category.Slug;
                    txtDisplayOrder.Text = category.DisplayOrder.ToString(CultureInfo.InvariantCulture);
                    chkCategoryIsActive.Checked = category.IsActive;
                    btnSaveCategory.Text = "Lưu thay đổi";
                    btnCancelCategory.Visible = true;
                    litCategoryFormMode.Text = "Đang sửa danh mục #" + category.CategoryID.ToString(CultureInfo.InvariantCulture);
                    lblCategoryMessage.Visible = false;
                    Page.SetFocus(txtCategoryName);
                }

                return;
            }

            if (e.CommandName == "ToggleActive")
            {
                using (var db = new ShopDbContext())
                {
                    var category = db.Categories.Find(categoryId);
                    if (category == null)
                    {
                        SetCategoryMessage("Không tìm thấy danh mục.", false);
                        return;
                    }

                    category.IsActive = !category.IsActive;
                    db.SaveChanges();
                    SetCategoryMessage(category.IsActive ? "Đã hiện danh mục “" + category.CategoryName + "”." : "Đã ẩn danh mục “" + category.CategoryName + "”.", true);
                }

                BindCategories();
                return;
            }

            if (e.CommandName == "Delete")
            {
                using (var db = new ShopDbContext())
                {
                    var category = db.Categories.Find(categoryId);
                    if (category == null)
                    {
                        SetCategoryMessage("Không tìm thấy danh mục.", false);
                        return;
                    }

                    if (db.Products.Any(p => p.CategoryID == categoryId))
                    {
                        SetCategoryMessage("Không thể xóa danh mục đang có sản phẩm. Hãy chuyển sản phẩm sang danh mục khác hoặc ẩn danh mục.", false);
                        return;
                    }

                    if (db.Categories.Any(c => c.ParentID == categoryId))
                    {
                        SetCategoryMessage("Không thể xóa danh mục đang chứa danh mục con. Hãy xử lý danh mục con trước.", false);
                        return;
                    }

                    string deletedName = category.CategoryName;
                    db.Categories.Remove(category);
                    db.SaveChanges();
                    SetCategoryMessage("Đã xóa danh mục “" + deletedName + "”.", true);
                }

                BindCategories();
                ClearCategoryForm();
            }
        }

        private void BindCategories()
        {
            using (var db = new ShopDbContext())
            {
                var categories = db.Categories
                    .OrderBy(c => c.DisplayOrder)
                    .ThenBy(c => c.CategoryName)
                    .Select(c => new CategoryListItem
                    {
                        CategoryID = c.CategoryID,
                        CategoryName = c.CategoryName,
                        Slug = c.Slug,
                        DisplayOrder = c.DisplayOrder,
                        IsActive = c.IsActive,
                        ProductCount = c.Products.Count
                    })
                    .ToList();

                rptCategories.DataSource = categories;
                rptCategories.DataBind();
                litCategoryCount.Text = categories.Count.ToString(CultureInfo.InvariantCulture);
                pnlEmptyCategories.Visible = categories.Count == 0;
            }
        }

        private void ClearCategoryForm()
        {
            hfCategoryID.Value = "0";
            txtCategoryName.Text = string.Empty;
            txtSlug.Text = string.Empty;
            txtDisplayOrder.Text = "0";
            chkCategoryIsActive.Checked = true;
            btnSaveCategory.Text = "Thêm danh mục";
            btnCancelCategory.Visible = false;
            litCategoryFormMode.Text = "Thêm danh mục mới";
        }

        private void SetCategoryMessage(string message, bool success)
        {
            lblCategoryMessage.Visible = true;
            lblCategoryMessage.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
            lblCategoryMessage.CssClass = success
                ? "mt-4 block border border-green-200 bg-green-50 p-3 text-sm font-medium text-green-900"
                : "mt-4 block border border-red-200 bg-red-50 p-3 text-sm font-medium text-red-800";
        }

        private string EnsureUniqueSlug(ShopDbContext db, string slug, int categoryId)
        {
            string baseSlug = slug;
            if (baseSlug.Length > 120)
            {
                baseSlug = baseSlug.Substring(0, 120).TrimEnd('-');
            }

            string candidate = baseSlug;
            int suffix = 2;
            while (db.Categories.Any(c => c.Slug == candidate && c.CategoryID != categoryId))
            {
                string suffixText = "-" + suffix.ToString(CultureInfo.InvariantCulture);
                int maxBaseLength = 120 - suffixText.Length;
                string trimmedBase = baseSlug.Length > maxBaseLength ? baseSlug.Substring(0, maxBaseLength).TrimEnd('-') : baseSlug;
                candidate = trimmedBase + suffixText;
                suffix++;
            }

            return candidate;
        }

        private string MakeSlug(string value)
        {
            string normalized = RemoveDiacritics(value ?? string.Empty).Trim().ToLowerInvariant();
            normalized = Regex.Replace(normalized, @"\s+", "-");
            normalized = Regex.Replace(normalized, "[^a-z0-9-]", string.Empty);
            normalized = Regex.Replace(normalized, "-{2,}", "-");
            return normalized.Trim('-');
        }

        private string RemoveDiacritics(string text)
        {
            string normalized = text.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();
            foreach (char c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(c);
                }
            }

            return builder.ToString().Normalize(NormalizationForm.FormC).Replace("đ", "d").Replace("Đ", "D");
        }

        protected string Encode(object value)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty);
        }

        private sealed class CategoryListItem
        {
            public int CategoryID { get; set; }
            public string CategoryName { get; set; }
            public string Slug { get; set; }
            public int DisplayOrder { get; set; }
            public bool IsActive { get; set; }
            public int ProductCount { get; set; }
        }
    }
}
