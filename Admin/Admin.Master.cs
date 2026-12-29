using System;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Models;
using NovaShop.Services;

namespace NovaShop.Admin
{
    public partial class AdminMaster : MasterPage
    {
        protected global::System.Web.UI.WebControls.HyperLink lnkDashboard;
        protected global::System.Web.UI.WebControls.HyperLink lnkCategories;
        protected global::System.Web.UI.WebControls.HyperLink lnkProducts;
        protected global::System.Web.UI.WebControls.HyperLink lnkVariants;
        protected global::System.Web.UI.WebControls.HyperLink lnkOrders;
        protected global::System.Web.UI.WebControls.Label lblPendingBadge;
        protected global::System.Web.UI.WebControls.Literal litAdminName;
        protected global::System.Web.UI.WebControls.LinkButton btnLogout;

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!AuthService.IsAdmin())
            {
                string returnUrl = HttpUtility.UrlEncode(Request.RawUrl ?? "~/Admin/Default.aspx");
                Response.Redirect("~/Login.aspx?returnUrl=" + returnUrl, true);
                return;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var user = AuthService.GetCurrentUser();
            litAdminName.Text = user != null ? Server.HtmlEncode(user.FullName ?? string.Empty) : string.Empty;
            HighlightActiveNav();
        }

        protected override void OnPreRender(EventArgs e)
        {
            BindPendingOrdersBadge();
            base.OnPreRender(e);
        }

        private void BindPendingOrdersBadge()
        {
            if (!AuthService.IsAdmin())
            {
                lblPendingBadge.Visible = false;
                return;
            }

            try
            {
                using (var db = new ShopDbContext())
                {
                    int pendingCount = db.Orders.Count(o => o.OrderStatus == "Pending");
                    lblPendingBadge.Visible = pendingCount > 0;
                    if (pendingCount > 0)
                    {
                        lblPendingBadge.Text = pendingCount > 99 ? "99+" : pendingCount.ToString();
                        lblPendingBadge.ToolTip = pendingCount + " đơn hàng đang chờ xử lý";
                    }
                }
            }
            catch
            {
                lblPendingBadge.Visible = false;
            }
        }

        private void HighlightActiveNav()
        {
            string currentPage = (VirtualPathUtility.GetFileName(Request.AppRelativeCurrentExecutionFilePath ?? string.Empty) ?? string.Empty).ToLowerInvariant();

            ApplyNav(lnkDashboard, currentPage == "default.aspx", false);
            ApplyNav(lnkCategories, currentPage == "categories.aspx", false);
            ApplyNav(lnkProducts, currentPage == "products.aspx", false);
            ApplyNav(lnkVariants, currentPage == "productvariants.aspx", false);
            ApplyNav(lnkOrders, currentPage == "orders.aspx", true);
        }

        private static void ApplyNav(HyperLink link, bool isActive, bool flexBetween)
        {
            if (isActive) link.Attributes["aria-current"] = "page";
            string layout = flexBetween ? "flex items-center gap-2" : "block";
            link.CssClass = isActive
                ? layout + " px-3 py-2 rounded-md bg-neutral-800 text-white font-medium focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-white"
                : layout + " px-3 py-2 rounded-md text-neutral-300 hover:bg-neutral-800 hover:text-white transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-white";
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            AuthService.Logout();
            Response.Redirect(ResolveUrl("~/Login.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
