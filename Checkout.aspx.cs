using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Services;

namespace NovaShop
{
    public partial class Checkout : Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlSuccess;
        protected global::System.Web.UI.WebControls.Literal litOrderId;
        protected global::System.Web.UI.WebControls.HyperLink lnkViewOrders;
        protected global::System.Web.UI.WebControls.Panel pnlCheckout;
        protected global::System.Web.UI.WebControls.Panel pnlMessage;
        protected global::System.Web.UI.WebControls.Literal litMessage;
        protected global::System.Web.UI.WebControls.TextBox txtFullName;
        protected global::System.Web.UI.WebControls.TextBox txtPhone;
        protected global::System.Web.UI.WebControls.TextBox txtAddress;
        protected global::System.Web.UI.WebControls.TextBox txtNote;
        protected global::System.Web.UI.WebControls.Button btnPlaceOrder;
        protected global::System.Web.UI.WebControls.Repeater rptSummary;
        protected global::System.Web.UI.WebControls.Literal litItemCount;
        protected global::System.Web.UI.WebControls.Literal litSubtotal;
        protected global::System.Web.UI.WebControls.Literal litTotal;

        protected void Page_Load(object sender, EventArgs e)
        {
            string orderId = Request.QueryString["order"];
            if (!string.IsNullOrEmpty(orderId))
            {
                ShowSuccess(orderId);
                return;
            }

            if (!IsPostBack)
            {
                if (CartService.GetCart().Count == 0)
                {
                    Response.Redirect("~/Cart.aspx");
                    return;
                }

                PrefillCustomer();
                BindSummary();
            }
        }

        private void PrefillCustomer()
        {
            var user = AuthService.GetCurrentUser();
            if (user == null) return;

            txtFullName.Text = user.FullName;
            txtPhone.Text = user.Phone;
            txtAddress.Text = user.Address;
        }

        private void BindSummary()
        {
            var cart = CartService.GetCart();

            rptSummary.DataSource = cart;
            rptSummary.DataBind();

            int quantity = CartService.GetTotalQuantity();
            decimal total = CartService.GetTotalAmount();

            litItemCount.Text = quantity + " sản phẩm";
            litSubtotal.Text = string.Format("{0:N0}₫", total);
            litTotal.Text = string.Format("{0:N0}₫", total);
        }

        private void ShowMessage(string message, bool success)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = success
                ? "mb-6 border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm text-emerald-800"
                : "mb-6 border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700";
            litMessage.Text = Server.HtmlEncode(message);
        }

        private void ShowSuccess(string orderId)
        {
            pnlCheckout.Visible = false;
            pnlSuccess.Visible = true;
            litOrderId.Text = Server.HtmlEncode(orderId);
            lnkViewOrders.Visible = AuthService.GetCurrentUser() != null;
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            string name = (txtFullName.Text ?? string.Empty).Trim();
            string phone = (txtPhone.Text ?? string.Empty).Trim();
            string address = (txtAddress.Text ?? string.Empty).Trim();
            string note = (txtNote.Text ?? string.Empty).Trim();

            if (name.Length == 0 || phone.Length == 0 || address.Length == 0)
            {
                ShowMessage("Vui lòng nhập đầy đủ Họ tên, Số điện thoại và Địa chỉ nhận hàng.", false);
                BindSummary();
                return;
            }

            if (phone.Length < 8)
            {
                ShowMessage("Số điện thoại không hợp lệ. Vui lòng kiểm tra lại.", false);
                BindSummary();
                return;
            }

            var cart = CartService.GetCart();
            if (cart.Count == 0)
            {
                Response.Redirect("~/Cart.aspx");
                return;
            }

            var user = AuthService.GetCurrentUser();
            int? userId = user != null ? (int?)user.UserID : null;

            string error;
            var order = OrderService.CreateOrderFromCart(userId, name, phone, address, note, cart, out error);

            if (order == null)
            {
                ShowMessage(error, false);
                BindSummary();
                return;
            }

            CartService.ClearCart();
            Response.Redirect("~/Checkout.aspx?order=" + order.OrderID);
        }
    }
}
