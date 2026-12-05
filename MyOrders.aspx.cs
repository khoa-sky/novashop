using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Services;
using NovaShop.Models;

namespace NovaShop
{
    public partial class MyOrders : Page
    {
        // Control field declarations (no designer files)
        protected global::System.Web.UI.WebControls.Repeater rptOrders;
        protected global::System.Web.UI.WebControls.Repeater rptDetails;
        protected global::System.Web.UI.WebControls.LinkButton btnCancel;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (AuthService.GetCurrentUser() == null)
            {
                Response.Redirect("~/Login.aspx?returnUrl=MyOrders.aspx");
            }

            if (!IsPostBack)
            {
                var user = AuthService.GetCurrentUser();
                var orders = OrderService.GetOrdersByUser(user.UserID);
                rptOrders.DataSource = orders;
                rptOrders.DataBind();
            }
        }

        protected void rptOrders_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var order = (Order)e.Item.DataItem;

                var rpt = (Repeater)e.Item.FindControl("rptDetails");
                if (rpt != null)
                {
                    rpt.DataSource = order.OrderDetails;
                    rpt.DataBind();
                }

                var btn = (System.Web.UI.WebControls.LinkButton)e.Item.FindControl("btnCancel");
                if (btn != null)
                {
                    btn.Visible = order.OrderStatus != null && order.OrderStatus.Equals("Pending", StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        protected void rptOrders_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Cancel")
            {
                int orderId = Convert.ToInt32(e.CommandArgument);
                var user = AuthService.GetCurrentUser();
                string msg;
                OrderService.CancelOrderByCustomer(orderId, user.UserID, out msg);

                var user2 = AuthService.GetCurrentUser();
                var orders2 = OrderService.GetOrdersByUser(user2.UserID);
                rptOrders.DataSource = orders2;
                rptOrders.DataBind();
            }
        }
    }
}
