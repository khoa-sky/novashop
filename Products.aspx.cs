using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Models;
using NovaShop.Services;

namespace NovaShop
{
    public partial class Products : Page
    {
        protected global::System.Web.UI.WebControls.Label lblBreadcrumb;
        protected global::System.Web.UI.WebControls.Label lblHeading;
        protected global::System.Web.UI.WebControls.Label lblResultCount;
        protected global::System.Web.UI.WebControls.Panel pnlSearchFilter;
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.TextBox txtMinPrice;
        protected global::System.Web.UI.WebControls.TextBox txtMaxPrice;
        protected global::System.Web.UI.WebControls.DropDownList ddlCategory;
        protected global::System.Web.UI.WebControls.DropDownList ddlSort;
        protected global::System.Web.UI.WebControls.CheckBox chkSale;
        protected global::System.Web.UI.WebControls.Button btnFilter;
        protected global::System.Web.UI.WebControls.LinkButton btnClear;
        protected global::System.Web.UI.WebControls.Literal litQuickPriceLinks;
        protected global::System.Web.UI.WebControls.Literal litActiveFilters;
        protected global::System.Web.UI.WebControls.Panel pnlEmpty;
        protected global::System.Web.UI.WebControls.Repeater rptProducts;
        protected global::System.Web.UI.WebControls.Literal litPager;

        private const int PageSize = 8;
        private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");

        private int? _categoryId;
        private string _keyword = string.Empty;
        private bool _onlySale;
        private string _sortBy = "newest";
        private decimal? _minPrice;
        private decimal? _maxPrice;
        private int _page = 1;
        private int _totalCount;
        private List<Category> _categories = new List<Category>();

        protected void Page_Load(object sender, EventArgs e)
        {
            ReadQueryString();
            txtSearch.Attributes["data-nova-submit-btn"] = btnFilter.ClientID;

            if (!IsPostBack)
            {
                BindFilters();
                BindProducts();
            }
        }

        private void ReadQueryString()
        {
            int cat;
            if (int.TryParse(Request.QueryString["cat"], out cat) && cat > 0)
            {
                _categoryId = cat;
            }

            _onlySale = Request.QueryString["sale"] == "1";

            string kw = Request.QueryString["kw"];
            _keyword = string.IsNullOrWhiteSpace(kw) ? string.Empty : kw.Trim();

            string sort = Request.QueryString["sort"];
            if (sort == "price_asc" || sort == "price_desc" || sort == "name_asc")
            {
                _sortBy = sort;
            }

            decimal minVal;
            if (TryParsePositivePrice(Request.QueryString["min"], out minVal))
            {
                _minPrice = minVal;
            }

            decimal maxVal;
            if (TryParsePositivePrice(Request.QueryString["max"], out maxVal))
            {
                _maxPrice = maxVal;
            }

            if (_minPrice.HasValue && _maxPrice.HasValue && _minPrice.Value > _maxPrice.Value)
            {
                decimal tmp = _minPrice.Value;
                _minPrice = _maxPrice.Value;
                _maxPrice = tmp;
            }

            int page;
            if (int.TryParse(Request.QueryString["page"], out page) && page > 0)
            {
                _page = page;
            }
        }

        private void BindFilters()
        {
            _categories = CatalogService.GetActiveCategories();

            ddlCategory.Items.Clear();
            ddlCategory.Items.Add(new ListItem("Tất cả danh mục", string.Empty));
            foreach (var cat in _categories)
            {
                ddlCategory.Items.Add(new ListItem(cat.CategoryName, cat.CategoryID.ToString(CultureInfo.InvariantCulture)));
            }

            if (_categoryId.HasValue)
            {
                string catValue = _categoryId.Value.ToString(CultureInfo.InvariantCulture);
                if (ddlCategory.Items.FindByValue(catValue) != null)
                {
                    ddlCategory.SelectedValue = catValue;
                }
            }

            txtSearch.Text = _keyword;
            txtMinPrice.Text = _minPrice.HasValue ? _minPrice.Value.ToString("0", CultureInfo.InvariantCulture) : string.Empty;
            txtMaxPrice.Text = _maxPrice.HasValue ? _maxPrice.Value.ToString("0", CultureInfo.InvariantCulture) : string.Empty;
            chkSale.Checked = _onlySale;

            if (ddlSort.Items.FindByValue(_sortBy) != null)
            {
                ddlSort.SelectedValue = _sortBy;
            }

            bool hasActiveFilter = _categoryId.HasValue
                || _onlySale
                || !string.IsNullOrEmpty(_keyword)
                || _sortBy != "newest"
                || _minPrice.HasValue
                || _maxPrice.HasValue;

            btnClear.Visible = hasActiveFilter;
            BuildQuickPriceLinks();
            BuildActiveFilterBadges();
        }

        private void BuildQuickPriceLinks()
        {
            var sb = new StringBuilder();
            sb.Append(QuickPriceLink(
                "Tất cả mức giá",
                null,
                null,
                !_minPrice.HasValue && !_maxPrice.HasValue));
            sb.Append(QuickPriceLink(
                "Dưới 300k",
                null,
                300000m,
                !_minPrice.HasValue && _maxPrice.HasValue && _maxPrice.Value == 300000m));
            sb.Append(QuickPriceLink(
                "300k – 500k",
                300000m,
                500000m,
                _minPrice.HasValue && _minPrice.Value == 300000m && _maxPrice.HasValue && _maxPrice.Value == 500000m));
            sb.Append(QuickPriceLink(
                "Trên 500k",
                500000m,
                null,
                _minPrice.HasValue && _minPrice.Value == 500000m && !_maxPrice.HasValue));

            litQuickPriceLinks.Text = sb.ToString();
        }

        private string QuickPriceLink(string label, decimal? minPrice, decimal? maxPrice, bool isActive)
        {
            string url = HttpUtility.HtmlAttributeEncode(BuildPriceRangeUrl(minPrice, maxPrice));
            string cls = isActive
                ? "nova-focus inline-flex items-center px-3 py-1.5 text-xs font-semibold border border-neutral-900 bg-neutral-900 text-white transition-colors"
                : "nova-focus inline-flex items-center px-3 py-1.5 text-xs font-medium border border-neutral-300 bg-white text-neutral-700 hover:border-neutral-900 hover:text-neutral-900 transition-colors";
            string currentAttr = isActive ? " aria-current=\"true\"" : string.Empty;

            return "<a href=\"" + url + "\" class=\"" + cls + "\"" + currentAttr + ">" + HttpUtility.HtmlEncode(label) + "</a>";
        }

        private string BuildPriceRangeUrl(decimal? minPrice, decimal? maxPrice)
        {
            var qs = new List<string>();

            if (_categoryId.HasValue)
            {
                qs.Add("cat=" + _categoryId.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (_onlySale)
            {
                qs.Add("sale=1");
            }
            if (!string.IsNullOrEmpty(_keyword))
            {
                qs.Add("kw=" + HttpUtility.UrlEncode(_keyword));
            }
            if (minPrice.HasValue && minPrice.Value > 0)
            {
                qs.Add("min=" + minPrice.Value.ToString("0", CultureInfo.InvariantCulture));
            }
            if (maxPrice.HasValue && maxPrice.Value > 0)
            {
                qs.Add("max=" + maxPrice.Value.ToString("0", CultureInfo.InvariantCulture));
            }
            if (_sortBy != "newest")
            {
                qs.Add("sort=" + _sortBy);
            }

            string baseUrl = ResolveUrl("~/Products.aspx");
            return baseUrl + (qs.Count > 0 ? "?" + string.Join("&", qs) : string.Empty);
        }

        private void BuildActiveFilterBadges()
        {
            var badges = new List<string>();

            if (_categoryId.HasValue)
            {
                var cat = _categories.Find(c => c.CategoryID == _categoryId.Value);
                if (cat != null)
                {
                    badges.Add("<span class=\"inline-flex items-center px-2.5 py-1 text-xs bg-white border border-neutral-300 text-neutral-700\">Danh mục: " + HttpUtility.HtmlEncode(cat.CategoryName) + "</span>");
                }
            }

            if (_onlySale)
            {
                badges.Add("<span class=\"inline-flex items-center px-2.5 py-1 text-xs bg-red-50 border border-red-200 text-red-700\">Đang SALE</span>");
            }

            if (!string.IsNullOrEmpty(_keyword))
            {
                badges.Add("<span class=\"inline-flex items-center px-2.5 py-1 text-xs bg-white border border-neutral-300 text-neutral-700\">Từ khóa: “" + HttpUtility.HtmlEncode(_keyword) + "”</span>");
            }

            if (_minPrice.HasValue && _maxPrice.HasValue)
            {
                string label = string.Format(VietnameseCulture, "Giá: {0:N0}₫ – {1:N0}₫", _minPrice.Value, _maxPrice.Value);
                badges.Add("<span class=\"inline-flex items-center px-2.5 py-1 text-xs bg-white border border-neutral-300 text-neutral-700 nova-tabular\">" + HttpUtility.HtmlEncode(label) + "</span>");
            }
            else if (_minPrice.HasValue)
            {
                string label = string.Format(VietnameseCulture, "Giá từ: {0:N0}₫", _minPrice.Value);
                badges.Add("<span class=\"inline-flex items-center px-2.5 py-1 text-xs bg-white border border-neutral-300 text-neutral-700 nova-tabular\">" + HttpUtility.HtmlEncode(label) + "</span>");
            }
            else if (_maxPrice.HasValue)
            {
                string label = string.Format(VietnameseCulture, "Giá đến: {0:N0}₫", _maxPrice.Value);
                badges.Add("<span class=\"inline-flex items-center px-2.5 py-1 text-xs bg-white border border-neutral-300 text-neutral-700 nova-tabular\">" + HttpUtility.HtmlEncode(label) + "</span>");
            }

            if (badges.Count > 0)
            {
                litActiveFilters.Text = "<div class=\"pt-2 border-t border-neutral-200/80 flex flex-wrap items-center gap-2\">" + string.Join(string.Empty, badges) + "</div>";
            }
            else
            {
                litActiveFilters.Text = string.Empty;
            }
        }

        private void BindProducts()
        {
            _totalCount = 0;
            var products = CatalogService.SearchProducts(
                _categoryId, _keyword, _onlySale, _sortBy, _page, PageSize, out _totalCount, _minPrice, _maxPrice);

            int totalPages = Math.Max(1, (int)Math.Ceiling(_totalCount / (double)PageSize));
            if (_page > totalPages)
            {
                _page = totalPages;
                products = CatalogService.SearchProducts(
                    _categoryId, _keyword, _onlySale, _sortBy, _page, PageSize, out _totalCount, _minPrice, _maxPrice);
            }

            rptProducts.DataSource = products;
            rptProducts.DataBind();

            bool isEmpty = products == null || products.Count == 0;
            pnlEmpty.Visible = isEmpty;
            rptProducts.Visible = !isEmpty;

            string heading = "Tất cả sản phẩm";
            if (_categoryId.HasValue)
            {
                var cat = _categories.Find(c => c.CategoryID == _categoryId.Value);
                if (cat != null)
                {
                    heading = cat.CategoryName;
                }
            }
            else if (!string.IsNullOrEmpty(_keyword))
            {
                heading = "Kết quả cho “" + _keyword + "”";
            }
            else if (_onlySale)
            {
                heading = "Sản phẩm đang SALE";
            }

            lblHeading.Text = HttpUtility.HtmlEncode(heading);
            lblBreadcrumb.Text = HttpUtility.HtmlEncode(heading);
            Page.Title = heading;
            lblResultCount.Text = string.Format(VietnameseCulture, "{0:N0} sản phẩm", _totalCount);

            BuildPager(totalPages);
        }

        private void BuildPager(int totalPages)
        {
            if (totalPages <= 1)
            {
                litPager.Text = string.Empty;
                return;
            }

            var sb = new StringBuilder();

            sb.Append(PageLink(_page - 1, "‹", false, _page <= 1, "Trang trước"));

            int start = Math.Max(1, _page - 2);
            int end = Math.Min(totalPages, _page + 2);

            if (start > 1)
            {
                sb.Append(PageLink(1, "1", false, false, "Trang 1"));
                if (start > 2)
                {
                    sb.Append("<span class=\"px-2 text-neutral-400\" aria-hidden=\"true\">…</span>");
                }
            }

            for (int i = start; i <= end; i++)
            {
                sb.Append(PageLink(i, i.ToString(CultureInfo.InvariantCulture), i == _page, false, "Trang " + i));
            }

            if (end < totalPages)
            {
                if (end < totalPages - 1)
                {
                    sb.Append("<span class=\"px-2 text-neutral-400\" aria-hidden=\"true\">…</span>");
                }
                sb.Append(PageLink(totalPages, totalPages.ToString(CultureInfo.InvariantCulture), false, false, "Trang " + totalPages));
            }

            sb.Append(PageLink(_page + 1, "›", false, _page >= totalPages, "Trang sau"));

            litPager.Text = sb.ToString();
        }

        private string PageLink(int page, string text, bool isActive, bool isDisabled, string ariaLabel)
        {
            if (isActive)
            {
                return "<span aria-current=\"page\" class=\"px-3.5 py-2 text-sm font-semibold border border-neutral-900 bg-neutral-900 text-white\">" +
                    HttpUtility.HtmlEncode(text) + "</span>";
            }

            if (isDisabled)
            {
                return "<span aria-disabled=\"true\" aria-label=\"" + HttpUtility.HtmlAttributeEncode(ariaLabel) +
                    "\" class=\"px-3.5 py-2 text-sm border border-neutral-200 text-neutral-300 cursor-not-allowed select-none\">" +
                    HttpUtility.HtmlEncode(text) + "</span>";
            }

            string url = HttpUtility.HtmlAttributeEncode(BuildUrl(page));
            return "<a href=\"" + url + "\" aria-label=\"" + HttpUtility.HtmlAttributeEncode(ariaLabel) +
                "\" class=\"nova-focus px-3.5 py-2 text-sm border border-neutral-200 text-neutral-800 hover:border-neutral-900 transition-colors duration-200\">" +
                HttpUtility.HtmlEncode(text) + "</a>";
        }

        private string BuildUrl(int page)
        {
            var qs = new List<string>();

            if (_categoryId.HasValue)
            {
                qs.Add("cat=" + _categoryId.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (_onlySale)
            {
                qs.Add("sale=1");
            }
            if (!string.IsNullOrEmpty(_keyword))
            {
                qs.Add("kw=" + HttpUtility.UrlEncode(_keyword));
            }
            if (_minPrice.HasValue)
            {
                qs.Add("min=" + _minPrice.Value.ToString("0", CultureInfo.InvariantCulture));
            }
            if (_maxPrice.HasValue)
            {
                qs.Add("max=" + _maxPrice.Value.ToString("0", CultureInfo.InvariantCulture));
            }
            if (_sortBy != "newest")
            {
                qs.Add("sort=" + _sortBy);
            }
            if (page > 1)
            {
                qs.Add("page=" + page.ToString(CultureInfo.InvariantCulture));
            }

            string baseUrl = ResolveUrl("~/Products.aspx");
            return baseUrl + (qs.Count > 0 ? "?" + string.Join("&", qs) : string.Empty);
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            Response.Redirect(BuildFilterUrl(), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect(ResolveUrl("~/Products.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private string BuildFilterUrl()
        {
            var qs = new List<string>();

            int cat;
            if (int.TryParse(ddlCategory.SelectedValue, out cat) && cat > 0)
            {
                qs.Add("cat=" + cat.ToString(CultureInfo.InvariantCulture));
            }
            if (chkSale.Checked)
            {
                qs.Add("sale=1");
            }
            string kw = (txtSearch.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(kw))
            {
                qs.Add("kw=" + HttpUtility.UrlEncode(kw));
            }

            decimal minParsed;
            bool hasMin = TryParsePositivePrice(txtMinPrice.Text, out minParsed);
            decimal maxParsed;
            bool hasMax = TryParsePositivePrice(txtMaxPrice.Text, out maxParsed);

            if (hasMin && hasMax && minParsed > maxParsed)
            {
                decimal swap = minParsed;
                minParsed = maxParsed;
                maxParsed = swap;
            }

            if (hasMin)
            {
                qs.Add("min=" + minParsed.ToString("0", CultureInfo.InvariantCulture));
            }
            if (hasMax)
            {
                qs.Add("max=" + maxParsed.ToString("0", CultureInfo.InvariantCulture));
            }

            string sort = ddlSort.SelectedValue;
            if (sort != "newest")
            {
                qs.Add("sort=" + sort);
            }

            string baseUrl = ResolveUrl("~/Products.aspx");
            return baseUrl + (qs.Count > 0 ? "?" + string.Join("&", qs) : string.Empty);
        }

        private static bool TryParsePositivePrice(string raw, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(raw))
            {
                return false;
            }

            string trimmed = raw.Trim();
            if (decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.InvariantCulture, out value) && value > 0)
            {
                return true;
            }

            if (decimal.TryParse(trimmed, NumberStyles.Number, VietnameseCulture, out value) && value > 0)
            {
                return true;
            }

            value = 0m;
            return false;
        }

        protected string ResolveProductImage(object rawUrl)
        {
            return CatalogService.ResolveImageUrl(Convert.ToString(rawUrl), ResolveUrl);
        }
    }
}
