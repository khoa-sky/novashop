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
    public partial class Default : Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlCats;
        protected global::System.Web.UI.WebControls.Repeater rptCats;
        protected global::System.Web.UI.WebControls.Repeater rptFeatured;
        protected global::System.Web.UI.WebControls.Panel pnlNoFeatured;
        protected global::System.Web.UI.WebControls.Repeater rptLatest;
        protected global::System.Web.UI.WebControls.Panel pnlNoLatest;

        protected string BannerShirtUrl { get; private set; } = string.Empty;
        protected string BannerJeansUrl { get; private set; } = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            var categories = CatalogService.GetActiveCategories();
            BannerShirtUrl = ResolveBannerCategoryUrl(
                categories,
                new[] { "ao-so-mi" },
                new[] { "Áo sơ mi" },
                "Áo sơ mi");
            BannerJeansUrl = ResolveBannerCategoryUrl(
                categories,
                new[] { "quan-jeans", "jeans" },
                new[] { "Quần Jeans", "Quần jean" },
                "Jeans");

            if (!IsPostBack)
            {
                pnlCats.Visible = categories != null && categories.Count > 0;
                rptCats.DataSource = categories;
                rptCats.DataBind();

                var featured = CatalogService.GetFeaturedProducts(8);
                bool hasFeatured = featured != null && featured.Count > 0;
                pnlNoFeatured.Visible = !hasFeatured;
                rptFeatured.Visible = hasFeatured;
                rptFeatured.DataSource = featured;
                rptFeatured.DataBind();

                var latest = CatalogService.GetLatestProducts(8);
                bool hasLatest = latest != null && latest.Count > 0;
                pnlNoLatest.Visible = !hasLatest;
                rptLatest.Visible = hasLatest;
                rptLatest.DataSource = latest;
                rptLatest.DataBind();
            }
        }

        private string ResolveBannerCategoryUrl(List<Category> categories, string[] targetSlugs, string[] targetNames, string fallbackKeyword)
        {
            if (categories != null && categories.Count > 0)
            {
                var matched = categories.FirstOrDefault(c =>
                    (!string.IsNullOrWhiteSpace(c.Slug) && targetSlugs.Any(s => string.Equals(c.Slug.Trim(), s, StringComparison.OrdinalIgnoreCase))) ||
                    (!string.IsNullOrWhiteSpace(c.CategoryName) && targetNames.Any(n => string.Equals(c.CategoryName.Trim(), n, StringComparison.OrdinalIgnoreCase))));

                if (matched != null)
                {
                    return ResolveUrl("~/Products.aspx?cat=" + matched.CategoryID);
                }
            }

            return ResolveUrl("~/Products.aspx?kw=" + HttpUtility.UrlEncode(fallbackKeyword));
        }

        protected string ResolveProductImage(object rawUrl)
        {
            return CatalogService.ResolveImageUrl(Convert.ToString(rawUrl), ResolveUrl);
        }
    }
}
