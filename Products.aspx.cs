using System;
using System.Collections.Generic;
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
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.DropDownList ddlCategory;
        protected global::System.Web.UI.WebControls.DropDownList ddlSort;
        protected global::System.Web.UI.WebControls.CheckBox chkSale;
        protected global::System.Web.UI.WebControls.Button btnFilter;
        protected global::System.Web.UI.WebControls.LinkButton btnClear;
        protected global::System.Web.UI.WebControls.Literal litActiveFilters;
        protected global::System.Web.UI.WebControls.Panel pnlEmpty;
        protected global::System.Web.UI.WebControls.Repeater rptProducts;
        protected global::System.Web.UI.WebControls.Literal litPager;

        private const int PageSize = 8;

        private int? _categoryId;
        private string _keyword = string.Empty;
        private bool _onlySale;
        private string _sortBy = "newest";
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
                ddlCategory.Items.Add(new ListItem(cat.CategoryName, cat.CategoryID.ToString()));
            }

            if (_categoryId.HasValue)
            {
                string catValue = _categoryId.Value.ToString();
                if (ddlCategory.Items.FindByValue(catValue) != null)
                {
                    ddlCategory.SelectedValue = catValue;
                }
            }

            txtSearch.Text = _keyword;
            chkSale.Checked = _onlySale;

            if (ddlSort.Items.FindByValue(_sortBy) != null)
            {
                ddlSort.SelectedValue = _sortBy;
            }

            bool hasActiveFilter = _categoryId.HasValue || _onlySale || !string.IsNullOrEmpty(_keyword) || _sortBy != "newest";
            btnClear.Visible = hasActiveFilter;
            BuildActiveFilterBadges();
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

            if (badges.Count > 0)
            {
                litActiveFilters.Text = "<div class=\"flex flex-wrap items-center gap-2\">" + string.Join(string.Empty, badges) + "</div>";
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
                _categoryId, _keyword, _onlySale, _sortBy, _page, PageSize, out _totalCount);

            int totalPages = Math.Max(1, (int)Math.Ceiling(_totalCount / (double)PageSize));
            if (_page > totalPages)
            {
                _page = totalPages;
                products = CatalogService.SearchProducts(
                    _categoryId, _keyword, _onlySale, _sortBy, _page, PageSize, out _totalCount);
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
            lblResultCount.Text = string.Format("{0} sản phẩm", _totalCount);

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
                sb.Append(PageLink(i, i.ToString(), i == _page, false, "Trang " + i));
            }

            if (end < totalPages)
            {
                if (end < totalPages - 1)
                {
                    sb.Append("<span class=\"px-2 text-neutral-400\" aria-hidden=\"true\">…</span>");
                }
                sb.Append(PageLink(totalPages, totalPages.ToString(), false, false, "Trang " + totalPages));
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
                qs.Add("cat=" + _categoryId.Value);
            }
            if (_onlySale)
            {
                qs.Add("sale=1");
            }
            if (!string.IsNullOrEmpty(_keyword))
            {
                qs.Add("kw=" + HttpUtility.UrlEncode(_keyword));
            }
            if (_sortBy != "newest")
            {
                qs.Add("sort=" + _sortBy);
            }
            if (page > 1)
            {
                qs.Add("page=" + page);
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
                qs.Add("cat=" + cat);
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
            string sort = ddlSort.SelectedValue;
            if (sort != "newest")
            {
                qs.Add("sort=" + sort);
            }

            string baseUrl = ResolveUrl("~/Products.aspx");
            return baseUrl + (qs.Count > 0 ? "?" + string.Join("&", qs) : string.Empty);
        }

        protected string ResolveProductImage(object rawUrl)
        {
            return CatalogService.ResolveImageUrl(Convert.ToString(rawUrl), ResolveUrl);
        }
    }
}
