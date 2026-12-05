using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Models;
using NovaShop.Services;

namespace NovaShop
{
    public partial class SiteMaster : MasterPage
    {
        protected global::System.Web.UI.WebControls.Repeater rptCategories;
        protected global::System.Web.UI.WebControls.PlaceHolder phGuest;
        protected global::System.Web.UI.WebControls.PlaceHolder phUser;
        protected global::System.Web.UI.WebControls.Literal litUserName;
        protected global::System.Web.UI.WebControls.HyperLink lnkAdmin;
        protected global::System.Web.UI.WebControls.LinkButton btnLogout;
        protected global::System.Web.UI.WebControls.Literal litCartCount;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCategories();
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            BindAccountState();
            litCartCount.Text = CartService.GetTotalQuantity().ToString();
            base.OnPreRender(e);
        }

        private void BindCategories()
        {
            rptCategories.DataSource = CatalogService.GetActiveCategories();
            rptCategories.DataBind();
        }

        private void BindAccountState()
        {
            var user = AuthService.GetCurrentUser();
            bool loggedIn = user != null;

            phGuest.Visible = !loggedIn;
            phUser.Visible = loggedIn;

            if (!loggedIn) return;

            litUserName.Text = Server.HtmlEncode(user.FullName);
            lnkAdmin.Visible = string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        protected void rptCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            var category = e.Item.DataItem as Category;
            var link = e.Item.FindControl("lnkCategory") as HyperLink;
            if (category == null || link == null) return;

            link.Text = category.CategoryName;
            link.NavigateUrl = ResolveUrl("~/Products.aspx") + "?cat=" + category.CategoryID;

            string currentCategory = Request.QueryString["cat"];
            bool isActive = string.Equals(currentCategory, category.CategoryID.ToString(), StringComparison.OrdinalIgnoreCase);
            link.CssClass = isActive
                ? "nav-link-nova text-neutral-900 font-semibold"
                : "nav-link-nova text-neutral-600 hover:text-neutral-900 transition";
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            AuthService.Logout();
            Response.Redirect(ResolveUrl("~/Default.aspx"));
        }
    }
}
