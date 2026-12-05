using System;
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

        protected void rptItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int variantId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out variantId))
                return;

            if (e.CommandName == "Remove")
            {
                CartService.RemoveItem(variantId);
                BindCart();
                ShowMessage("Đã xóa sản phẩm khỏi giỏ hàng.", true);
            }
            else if (e.CommandName == "Update")
            {
                var quantityBox = e.Item.FindControl("txtQty") as TextBox;
                int quantity;

                if (quantityBox != null && int.TryParse(quantityBox.Text.Trim(), out quantity))
                {
                    CartService.UpdateQuantity(variantId, quantity);
                    BindCart();
                    ShowMessage(quantity <= 0 ? "Đã xóa sản phẩm khỏi giỏ hàng." : "Đã cập nhật số lượng.", true);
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

            Response.Redirect("~/Checkout.aspx");
        }
    }
}
