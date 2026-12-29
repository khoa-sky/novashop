using System;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Services;

namespace NovaShop
{
    public partial class Cart : Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlMessage;
        protected global::System.Web.UI.WebControls.Literal litMessage;
        protected global::System.Web.UI.WebControls.Panel pnlEmpty;
        protected global::System.Web.UI.WebControls.Panel pnlCart;
        protected global::System.Web.UI.WebControls.Repeater rptItems;
        protected global::System.Web.UI.WebControls.Literal litItemCount;
        protected global::System.Web.UI.WebControls.Literal litSubtotal;
        protected global::System.Web.UI.WebControls.Literal litTotal;
        protected global::System.Web.UI.WebControls.Button btnCheckout;
        protected global::System.Web.UI.WebControls.Button btnClearCart;

        private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");
        private const string PlaceholderImageDataUri =
            "data:image/svg+xml;charset=UTF-8,%3Csvg%20xmlns%3D%27http%3A%2F%2Fwww.w3.org%2F2000%2Fsvg%27%20viewBox%3D%270%200%20300%20400%27%3E%3Crect%20width%3D%27300%27%20height%3D%27400%27%20fill%3D%27%23f5f5f5%27%2F%3E%3Ctext%20x%3D%27150%27%20y%3D%27205%27%20text-anchor%3D%27middle%27%20font-family%3D%27Georgia%2Cserif%27%20font-size%3D%2722%27%20fill%3D%27%23737373%27%3ENOVA.VN%3C%2Ftext%3E%3C%2Fsvg%3E";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCart();
            }
        }

        private void BindCart()
        {
            var cart = CartService.GetCart();

            rptItems.DataSource = cart;
            rptItems.DataBind();

            bool hasItems = cart.Count > 0;
            pnlCart.Visible = hasItems;
            pnlEmpty.Visible = !hasItems;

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
                : "mb-6 border border-amber-300 bg-amber-50 px-4 py-3 text-sm font-medium text-amber-900";
            litMessage.Text = Server.HtmlEncode(message ?? string.Empty);
        }

        protected void rptItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int variantId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out variantId))
                return;

            if (e.CommandName == "Remove")
            {
                CartService.RemoveItem(variantId);
                BindCart();
                ShowMessage("Đã xóa sản phẩm khỏi giỏ hàng.", true);
                return;
            }

            if (e.CommandName == "Decrease" || e.CommandName == "Increase")
            {
                var currentItem = CartService.GetCart().FirstOrDefault(c => c.VariantID == variantId);
                if (currentItem == null)
                {
                    BindCart();
                    return;
                }

                int nextQty = e.CommandName == "Increase" ? currentItem.Quantity + 1 : currentItem.Quantity - 1;
                string msg;
                bool ok = CartService.TryUpdateQuantity(variantId, nextQty, out msg);
                BindCart();
                ShowMessage(msg, ok);
                return;
            }

            if (e.CommandName == "Update")
            {
                var quantityBox = e.Item.FindControl("txtQty") as TextBox;
                int quantity;

                if (quantityBox != null && int.TryParse((quantityBox.Text ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out quantity))
                {
                    string msg;
                    bool ok = CartService.TryUpdateQuantity(variantId, quantity, out msg);
                    BindCart();
                    ShowMessage(msg, ok);
                }
                else
                {
                    ShowMessage("Số lượng không hợp lệ. Vui lòng nhập số nguyên dương.", false);
                }
            }
        }

        protected void btnClearCart_Click(object sender, EventArgs e)
        {
            CartService.ClearCart();
            BindCart();
            ShowMessage("Đã xóa toàn bộ giỏ hàng.", true);
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            if (CartService.GetCart().Count == 0)
            {
                ShowMessage("Giỏ hàng của bạn đang trống.", false);
                return;
            }

            Response.Redirect(ResolveUrl("~/Checkout.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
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
