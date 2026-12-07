using System;
using System.Web.UI;
using System.Web.UI.WebControls;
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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var categories = CatalogService.GetActiveCategories();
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

        protected string ResolveProductImage(object rawUrl)
        {
            return CatalogService.ResolveImageUrl(Convert.ToString(rawUrl), ResolveUrl);
        }
    }
}
