using System;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Models;
using NovaShop.Services;

namespace NovaShop.Admin
{
    public partial class Orders : Page
    {
        protected global::System.Web.UI.WebControls.DropDownList ddlOrderStatusFilter;
        protected global::System.Web.UI.WebControls.Repeater rptOrders;
        protected global::System.Web.UI.WebControls.Literal litOrderCount;
        protected global::System.Web.UI.WebControls.Panel pnlEmptyOrders;
        protected global::System.Web.UI.WebControls.Label lblOrderMessage;

        private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string requestedStatus = Request.QueryString["status"] ?? string.Empty;
                if (ValidOrderStatus(requestedStatus))
                {
                    ddlOrderStatusFilter.SelectedValue = requestedStatus;
                }

                BindOrders();
            }
        }

        protected void ddlOrderStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindOrders();
        }

        protected void btnFilterOrders_Click(object sender, EventArgs e)
        {
            BindOrders();
        }

        protected void btnClearOrderFilters_Click(object sender, EventArgs e)
        {
            ddlOrderStatusFilter.SelectedIndex = 0;
            BindOrders();
        }

        protected void rptOrders_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "UpdateStatus")
            {
                return;
            }

            int orderId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out orderId))
            {
                SetOrderMessage("Mã đơn hàng không hợp lệ.", false);
                return;
            }

            var statusDropDown = e.Item.FindControl("ddlOrderStatusEdit") as DropDownList;
            if (statusDropDown == null)
            {
                SetOrderMessage("Không tìm thấy ô trạng thái đơn hàng.", false);
                return;
            }

            string newStatus = statusDropDown.SelectedValue ?? string.Empty;
            if (!ValidOrderStatus(newStatus) || newStatus.Length == 0)
            {
                SetOrderMessage("Trạng thái đơn hàng không hợp lệ.", false);
                return;
            }

            string message;
            bool updated = OrderService.UpdateOrderStatusByAdmin(orderId, newStatus, out message);
            SetOrderMessage(message, updated);
            BindOrders();
        }

        private void BindOrders()
        {
            string orderStatus = ddlOrderStatusFilter.SelectedValue ?? string.Empty;
            if (!ValidOrderStatus(orderStatus))
            {
                orderStatus = string.Empty;
            }

            using (var db = new ShopDbContext())
            {
                var query = db.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderDetails.Select(od => od.Variant.Product))
                    .AsQueryable();

                if (orderStatus.Length > 0)
                {
                    query = query.Where(o => o.OrderStatus == orderStatus);
                }

                var orders = query
                    .OrderByDescending(o => o.OrderDate)
                    .ThenByDescending(o => o.OrderID)
                    .ToList();

                rptOrders.DataSource = orders;
                rptOrders.DataBind();
                litOrderCount.Text = orders.Count.ToString(VietnameseCulture);
                pnlEmptyOrders.Visible = orders.Count == 0;
            }
        }

        private void SetOrderMessage(string message, bool success)
        {
            lblOrderMessage.Text = message;
            lblOrderMessage.CssClass = success ? "mb-4 block text-sm font-medium text-green-800" : "mb-4 block text-sm font-medium text-red-700";
        }

        protected string OrderStatusBadgeClass(object value)
        {
            string status = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
            switch (status)
            {
                case "Pending":
                    return "inline-flex border border-amber-300 bg-amber-50 px-2 py-1 text-xs font-semibold text-amber-800";
                case "Shipping":
                    return "inline-flex border border-blue-300 bg-blue-50 px-2 py-1 text-xs font-semibold text-blue-800";
                case "Completed":
                    return "inline-flex border border-green-300 bg-green-50 px-2 py-1 text-xs font-semibold text-green-800";
                case "Cancelled":
                    return "inline-flex border border-red-300 bg-red-50 px-2 py-1 text-xs font-semibold text-red-800";
                default:
                    return "inline-flex border border-neutral-300 bg-neutral-50 px-2 py-1 text-xs font-semibold text-neutral-700";
            }
        }

        protected string FormatMoney(object value)
        {
            decimal amount = ConvertMoney(value);
            return amount.ToString("N0", VietnameseCulture) + " ₫";
        }

        protected string FormatDateTime(object value)
        {
            DateTime dateTime;
            if (value == null || value == DBNull.Value)
            {
                return string.Empty;
            }

            if (value is DateTime)
            {
                dateTime = (DateTime)value;
            }
            else if (!DateTime.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
            {
                return string.Empty;
            }

            return dateTime.ToString("dd/MM/yyyy HH:mm", VietnameseCulture);
        }

        protected string Encode(object value)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty);
        }

        private bool ValidOrderStatus(string status)
        {
            if (string.IsNullOrEmpty(status))
            {
                return true;
            }

            return status == "Pending" || status == "Shipping" || status == "Completed" || status == "Cancelled";
        }

        private static decimal ConvertMoney(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return 0m;
            }

            if (value is decimal)
            {
                return (decimal)value;
            }

            decimal amount;
            if (decimal.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            {
                return amount;
            }

            return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
        }
    }
}
