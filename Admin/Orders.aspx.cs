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
        protected global::System.Web.UI.WebControls.Panel pnlOrderFilter;
        protected global::System.Web.UI.WebControls.Label lblSearchOrder;
        protected global::System.Web.UI.WebControls.TextBox txtSearchOrder;
        protected global::System.Web.UI.WebControls.Label lblOrderStatusFilter;
        protected global::System.Web.UI.WebControls.DropDownList ddlOrderStatusFilter;
        protected global::System.Web.UI.WebControls.Button btnFilterOrders;
        protected global::System.Web.UI.WebControls.Button btnClearOrderFilters;
        protected global::System.Web.UI.WebControls.Label lblOrderMessage;
        protected global::System.Web.UI.WebControls.Literal litOrderCount;
        protected global::System.Web.UI.WebControls.Repeater rptOrders;
        protected global::System.Web.UI.WebControls.Panel pnlEmptyOrders;
        protected global::System.Web.UI.WebControls.Panel pnlOrderPager;
        protected global::System.Web.UI.WebControls.Literal litOrderPageInfo;
        protected global::System.Web.UI.WebControls.Button btnOrderPrev;
        protected global::System.Web.UI.WebControls.Button btnOrderNext;

        private const int OrderPageSize = 10;
        private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");

        private int CurrentPage
        {
            get
            {
                object val = ViewState["OrderPage"];
                int page = val is int ? (int)val : 1;
                return page < 1 ? 1 : page;
            }
            set
            {
                ViewState["OrderPage"] = value < 1 ? 1 : value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string requestedStatus = (Request.QueryString["status"] ?? string.Empty).Trim();
                if (ValidOrderStatus(requestedStatus) && ddlOrderStatusFilter.Items.FindByValue(requestedStatus) != null)
                {
                    ddlOrderStatusFilter.SelectedValue = requestedStatus;
                }

                string kw = Request.QueryString["kw"];
                if (!string.IsNullOrWhiteSpace(kw))
                {
                    txtSearchOrder.Text = kw.Trim();
                }

                BindOrders();
            }
        }

        protected void ddlOrderStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblOrderMessage.Visible = false;
            CurrentPage = 1;
            BindOrders();
        }

        protected void btnFilterOrders_Click(object sender, EventArgs e)
        {
            lblOrderMessage.Visible = false;
            CurrentPage = 1;
            BindOrders();
        }

        protected void btnClearOrderFilters_Click(object sender, EventArgs e)
        {
            txtSearchOrder.Text = string.Empty;
            ddlOrderStatusFilter.SelectedIndex = 0;
            lblOrderMessage.Visible = false;
            CurrentPage = 1;
            BindOrders();
        }

        protected void btnOrderPrev_Click(object sender, EventArgs e)
        {
            lblOrderMessage.Visible = false;
            if (CurrentPage > 1)
            {
                CurrentPage = CurrentPage - 1;
            }

            BindOrders();
        }

        protected void btnOrderNext_Click(object sender, EventArgs e)
        {
            lblOrderMessage.Visible = false;
            CurrentPage = CurrentPage + 1;
            BindOrders();
        }

        protected void rptOrders_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            var order = e.Item.DataItem as Order;
            if (order == null)
            {
                return;
            }

            var ddl = e.Item.FindControl("ddlOrderStatusEdit") as DropDownList;
            if (ddl == null)
            {
                return;
            }

            string status = (order.OrderStatus ?? string.Empty).Trim();
            ListItem matched = ddl.Items.FindByValue(status);
            if (matched != null)
            {
                ddl.SelectedValue = matched.Value;
            }
            else if (status.Length > 0)
            {
                foreach (ListItem item in ddl.Items)
                {
                    if (string.Equals(item.Value, status, StringComparison.OrdinalIgnoreCase))
                    {
                        ddl.SelectedValue = item.Value;
                        break;
                    }
                }
            }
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

            string keyword = (txtSearchOrder.Text ?? string.Empty).Trim();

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

                if (keyword.Length > 0)
                {
                    string numericCandidate = keyword.TrimStart('#');
                    int parsedOrderId;
                    if (int.TryParse(numericCandidate, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedOrderId) && parsedOrderId > 0)
                    {
                        query = query.Where(o =>
                            o.OrderID == parsedOrderId ||
                            o.CustomerName.Contains(keyword) ||
                            o.CustomerPhone.Contains(keyword));
                    }
                    else
                    {
                        query = query.Where(o =>
                            o.CustomerName.Contains(keyword) ||
                            o.CustomerPhone.Contains(keyword));
                    }
                }

                int totalCount = query.Count();
                int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)OrderPageSize));
                int currentPage = CurrentPage;
                if (currentPage > totalPages)
                {
                    currentPage = totalPages;
                    CurrentPage = currentPage;
                }

                var orders = query
                    .OrderByDescending(o => o.OrderDate)
                    .ThenByDescending(o => o.OrderID)
                    .Skip((currentPage - 1) * OrderPageSize)
                    .Take(OrderPageSize)
                    .ToList();

                rptOrders.DataSource = orders;
                rptOrders.DataBind();
                litOrderCount.Text = totalCount.ToString("N0", VietnameseCulture);
                pnlEmptyOrders.Visible = totalCount == 0;

                pnlOrderPager.Visible = totalPages > 1;
                litOrderPageInfo.Text = string.Format(
                    VietnameseCulture,
                    "Trang {0} / {1} (tổng {2:N0} đơn hàng)",
                    currentPage,
                    totalPages,
                    totalCount);
                btnOrderPrev.Enabled = currentPage > 1;
                btnOrderNext.Enabled = currentPage < totalPages;
            }
        }

        private void SetOrderMessage(string message, bool success)
        {
            lblOrderMessage.Visible = true;
            lblOrderMessage.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
            lblOrderMessage.CssClass = success
                ? "mb-5 block border border-green-200 bg-green-50 p-3.5 text-sm font-medium text-green-900"
                : "mb-5 block border border-red-200 bg-red-50 p-3.5 text-sm font-medium text-red-800";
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
