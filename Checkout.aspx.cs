using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Models;
using NovaShop.Services;

namespace NovaShop
{
    public partial class Checkout : Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlSuccess;
        protected global::System.Web.UI.WebControls.Literal litOrderId;
        protected global::System.Web.UI.WebControls.Panel pnlOrderDetails;
        protected global::System.Web.UI.WebControls.Literal litSuccessCustomer;
        protected global::System.Web.UI.WebControls.Literal litSuccessPhone;
        protected global::System.Web.UI.WebControls.Literal litSuccessAddress;
        protected global::System.Web.UI.WebControls.Literal litSuccessTotal;
        protected global::System.Web.UI.WebControls.HyperLink lnkViewOrders;
        protected global::System.Web.UI.WebControls.Panel pnlCheckout;
        protected global::System.Web.UI.WebControls.Panel pnlMessage;
        protected global::System.Web.UI.WebControls.Literal litMessage;
        protected global::System.Web.UI.WebControls.Panel pnlCheckoutForm;
        protected global::System.Web.UI.WebControls.TextBox txtFullName;
        protected global::System.Web.UI.WebControls.TextBox txtPhone;
        protected global::System.Web.UI.WebControls.TextBox txtAddress;
        protected global::System.Web.UI.WebControls.TextBox txtNote;
        protected global::System.Web.UI.WebControls.Button btnPlaceOrder;
        protected global::System.Web.UI.WebControls.Repeater rptSummary;
        protected global::System.Web.UI.WebControls.Literal litItemCount;
        protected global::System.Web.UI.WebControls.Literal litSubtotal;
        protected global::System.Web.UI.WebControls.Literal litTotal;

        private const string SessionLastOrderKey = "LastPlacedOrderId";
        private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");
        private const string PlaceholderImageDataUri =
            "data:image/svg+xml;charset=UTF-8,%3Csvg%20xmlns%3D%27http%3A%2F%2Fwww.w3.org%2F2000%2Fsvg%27%20viewBox%3D%270%200%20300%20400%27%3E%3Crect%20width%3D%27300%27%20height%3D%27400%27%20fill%3D%27%23f5f5f5%27%2F%3E%3Ctext%20x%3D%27150%27%20y%3D%27205%27%20text-anchor%3D%27middle%27%20font-family%3D%27Georgia%2Cserif%27%20font-size%3D%2722%27%20fill%3D%27%23737373%27%3ENOVA.VN%3C%2Ftext%3E%3C%2Fsvg%3E";

        protected void Page_Load(object sender, EventArgs e)
        {
            string rawOrderId = Request.QueryString["order"];
            if (!string.IsNullOrEmpty(rawOrderId))
            {
                int parsedOrderId;
                if (int.TryParse(rawOrderId, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedOrderId) && parsedOrderId > 0)
                {
                    ShowSuccess(parsedOrderId);
                    return;
                }

                Response.Redirect(ResolveUrl("~/Cart.aspx"), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                if (CartService.GetCart().Count == 0)
                {
                    Response.Redirect(ResolveUrl("~/Cart.aspx"), false);
                    Context.ApplicationInstance.CompleteRequest();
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

            txtFullName.Text = user.FullName ?? string.Empty;
            txtPhone.Text = user.Phone ?? string.Empty;
            txtAddress.Text = user.Address ?? string.Empty;
        }

        private void BindSummary()
        {
            var cart = CartService.GetCart();

            rptSummary.DataSource = cart;
            rptSummary.DataBind();

            int quantity = CartService.GetTotalQuantity();
            decimal total = CartService.GetTotalAmount();

            litItemCount.Text = quantity.ToString("N0", VietnameseCulture) + " sản phẩm";
            litSubtotal.Text = FormatMoney(total);
            litTotal.Text = FormatMoney(total);
        }

        private void ShowMessage(string message, bool success)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = success
                ? "mb-6 border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm font-medium text-emerald-900"
                : "mb-6 border border-red-200 bg-red-50 px-4 py-3 text-sm font-medium text-red-800";
            litMessage.Text = Server.HtmlEncode(message ?? string.Empty);
        }

        private void ShowSuccess(int orderId)
        {
            pnlCheckout.Visible = false;
            pnlSuccess.Visible = true;
            litOrderId.Text = orderId.ToString(CultureInfo.InvariantCulture);

            var currentUser = AuthService.GetCurrentUser();
            lnkViewOrders.Visible = currentUser != null;

            bool isSessionOrder = Session[SessionLastOrderKey] is int && ((int)Session[SessionLastOrderKey]) == orderId;
            pnlOrderDetails.Visible = false;

            try
            {
                using (var db = new ShopDbContext())
                {
                    var order = db.Orders.Find(orderId);
                    if (order != null && (isSessionOrder || (currentUser != null && order.UserID == currentUser.UserID)))
                    {
                        litSuccessCustomer.Text = Server.HtmlEncode(order.CustomerName ?? string.Empty);
                        litSuccessPhone.Text = Server.HtmlEncode(order.CustomerPhone ?? string.Empty);
                        litSuccessAddress.Text = Server.HtmlEncode(order.ShippingAddress ?? string.Empty);
                        litSuccessTotal.Text = FormatMoney(order.TotalAmount);
                        pnlOrderDetails.Visible = true;
                    }
                }
            }
            catch
            {
                pnlOrderDetails.Visible = false;
            }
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

            if (name.Length > 100)
            {
                ShowMessage("Họ và tên tối đa 100 ký tự.", false);
                BindSummary();
                return;
            }

            int digitCount = CountDigits(phone);
            if (phone.Length > 20 || digitCount < 9 || digitCount > 15)
            {
                ShowMessage("Số điện thoại không hợp lệ (cần từ 9 đến 15 chữ số).", false);
                BindSummary();
                return;
            }

            if (address.Length > 300)
            {
                ShowMessage("Địa chỉ nhận hàng tối đa 300 ký tự.", false);
                BindSummary();
                return;
            }

            if (note.Length > 500)
            {
                ShowMessage("Ghi chú tối đa 500 ký tự.", false);
                BindSummary();
                return;
            }

            var cart = CartService.GetCart();
            if (cart.Count == 0)
            {
                Response.Redirect(ResolveUrl("~/Cart.aspx"), false);
                Context.ApplicationInstance.CompleteRequest();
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

            Session[SessionLastOrderKey] = order.OrderID;
            CartService.ClearCart();
            Response.Redirect(ResolveUrl("~/Checkout.aspx?order=" + order.OrderID), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private static int CountDigits(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return 0;
            }

            int count = 0;
            foreach (char c in text)
            {
                if (char.IsDigit(c))
                {
                    count++;
                }
            }
            return count;
        }

        protected string ResolveProductImage(object rawUrl)
        {
            string url = (Convert.ToString(rawUrl, CultureInfo.InvariantCulture) ?? string.Empty).Trim();
            if (url.Length == 0)
            {
                return PlaceholderImageDataUri;
            }

            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                return url;
            }

            if (url.StartsWith("~/", StringComparison.Ordinal))
            {
                return ResolveUrl(url);
            }

            if (url.StartsWith("/", StringComparison.Ordinal))
            {
                return url;
            }

            return ResolveUrl("~/" + url.TrimStart('/'));
        }

        protected string FormatMoney(object value)
        {
            decimal amount = 0m;
            if (value != null && value != DBNull.Value)
            {
                if (value is decimal)
                {
                    amount = (decimal)value;
                }
                else
                {
                    decimal.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
                }
            }

            return amount.ToString("N0", VietnameseCulture) + "₫";
        }

        protected string Encode(object value)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty);
        }
    }
}
