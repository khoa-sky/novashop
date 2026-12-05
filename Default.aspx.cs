using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Services;

namespace NovaShop
{
    public partial class Default : Page
    {
        protected global::System.Web.UI.WebControls.Repeater rptCats;
        protected global::System.Web.UI.WebControls.Repeater rptFeatured;
        protected global::System.Web.UI.WebControls.Repeater rptLatest;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                rptCats.DataSource = CatalogService.GetActiveCategories();
                rptCats.DataBind();

                rptFeatured.DataSource = CatalogService.GetFeaturedProducts(8);
                rptFeatured.DataBind();

                rptLatest.DataSource = CatalogService.GetLatestProducts(8);
                rptLatest.DataBind();
            }
        }
    }
}
