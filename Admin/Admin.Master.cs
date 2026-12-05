using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Services;

namespace NovaShop.Admin
{
    public partial class AdminMaster : MasterPage
    {
        protected global::System.Web.UI.WebControls.Literal litAdminName;
        protected global::System.Web.UI.WebControls.LinkButton btnLogout;
        protected global::System.Web.UI.WebControls.HyperLink lnkDashboard;
        protected global::System.Web.UI.WebControls.HyperLink lnkCategories;
        protected global::System.Web.UI.WebControls.HyperLink lnkProducts;
        protected global::System.Web.UI.WebControls.HyperLink lnkVariants;
        protected global::System.Web.UI.WebControls.HyperLink lnkOrders;

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!AuthService.IsAdmin())
            {
                string returnUrl = HttpUtility.UrlEncode(Request.RawUrl);
                Response.Redirect("~/Login.aspx?returnUrl=" + returnUrl);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var user = AuthService.GetCurrentUser();
            litAdminName.Text = user != null ? Server.HtmlEncode(user.FullName) : string.Empty;
            HighlightActiveNav();
        }

        private void HighlightActiveNav()
        {
            string currentPage = VirtualPathUtility.GetFileName(Request.AppRelativeCurrentExecutionFilePath).ToLowerInvariant();

            ApplyNav(lnkDashboard, currentPage == "default.aspx");
            ApplyNav(lnkCategories, currentPage == "categories.aspx");
            ApplyNav(lnkProducts, currentPage == "products.aspx");
            ApplyNav(lnkVariants, currentPage == "productvariants.aspx");
            ApplyNav(lnkOrders, currentPage == "orders.aspx");
        }

        private static void ApplyNav(HyperLink link, bool isActive)
        {
            link.CssClass = isActive
                ? "block px-3 py-2 rounded-md bg-neutral-800 text-white font-medium"
                : "block px-3 py-2 rounded-md text-neutral-300 hover:bg-neutral-800 hover:text-white transition";
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            AuthService.Logout();
            Response.Redirect(ResolveUrl("~/Login.aspx"));
        }
    }
}
