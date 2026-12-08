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
        protected Label lblBreadcrumb, lblHeading, lblResultCount;
        protected TextBox txtSearch;
        protected DropDownList ddlCategory, ddlSort;
        protected CheckBox chkSale;
        protected Panel pnlEmpty;
        protected Repeater rptProducts;
        protected Literal litPager;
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
                ddlCategory.SelectedValue = _categoryId.Value.ToString();
            }

            txtSearch.Text = _keyword;
            chkSale.Checked = _onlySale;
            ddlSort.SelectedValue = _sortBy;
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

            lblHeading.Text = heading;
            lblBreadcrumb.Text = heading;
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

            sb.Append(PageLink(_page - 1, "‹", _page <= 1));

            int start = Math.Max(1, _page - 2);
            int end = Math.Min(totalPages, _page + 2);

            if (start > 1)
            {
                sb.Append(PageLink(1, "1", false));
                if (start > 2)
                {
                    sb.Append("<span class=\"px-2 text-neutral-400\">…</span>");
                }
            }

            for (int i = start; i <= end; i++)
            {
                sb.Append(PageLink(i, i.ToString(), i == _page));
            }

            if (end < totalPages)
            {
                if (end < totalPages - 1)
                {
                    sb.Append("<span class=\"px-2 text-neutral-400\">…</span>");
                }
                sb.Append(PageLink(totalPages, totalPages.ToString(), false));
            }

            sb.Append(PageLink(_page + 1, "›", _page >= totalPages));

            litPager.Text = sb.ToString();
        }

        private string PageLink(int page, string text, bool disabled)
        {
            string cls = disabled
                ? "px-3.5 py-2 text-sm border border-neutral-200 text-neutral-300 cursor-not-allowed"
                : "px-3.5 py-2 text-sm border border-neutral-200 hover:border-neutral-900 transition";

            if (disabled)
            {
                return "<span class=\"" + cls + "\">" + text + "</span>";
            }

            string url = HttpUtility.HtmlAttributeEncode(BuildUrl(page));
            return "<a href=\"" + url + "\" class=\"" + cls + "\">" + text + "</a>";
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

            return "Products.aspx" + (qs.Count > 0 ? "?" + string.Join("&", qs) : string.Empty);
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            Response.Redirect(BuildFilterUrl(), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("Products.aspx", false);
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
            string kw = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(kw))
            {
                qs.Add("kw=" + HttpUtility.UrlEncode(kw));
            }
            string sort = ddlSort.SelectedValue;
            if (sort != "newest")
            {
                qs.Add("sort=" + sort);
            }

            return "Products.aspx" + (qs.Count > 0 ? "?" + string.Join("&", qs) : string.Empty);
        }
    }
}
