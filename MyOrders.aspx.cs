using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Models;
using NovaShop.Services;

namespace NovaShop
{
    public partial class MyOrders : Page
    {
        protected global::System.Web.UI.WebControls.Literal litOrderSummary;
        protected global::System.Web.UI.WebControls.Literal litStatusTabs;
        protected global::System.Web.UI.WebControls.Panel pnlFeedback;
        protected global::System.Web.UI.WebControls.Label lblMessage;
        protected global::System.Web.UI.WebControls.Panel pnlEmptyOrders;
        protected global::System.Web.UI.WebControls.Literal litEmptyTitle;
        protected global::System.Web.UI.WebControls.Literal litEmptyDesc;
        protected global::System.Web.UI.WebControls.HyperLink lnkEmptyAction;
        protected global::System.Web.UI.WebControls.Repeater rptOrders;

        private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");
        private const string PlaceholderImageDataUri =
            "data:image/svg+xml;charset=UTF-8,%3Csvg%20xmlns%3D%27http%3A%2F%2Fwww.w3.org%2F2000%2Fsvg%27%20viewBox%3D%270%200%20300%20400%27%3E%3Crect%20width%3D%27300%27%20height%3D%27400%27%20fill%3D%27%23f5f5f5%27%2F%3E%3Ctext%20x%3D%27150%27%20y%3D%27205%27%20text-anchor%3D%27middle%27%20font-family%3D%27Georgia%2Cserif%27%20font-size%3D%2722%27%20fill%3D%27%23737373%27%3ENOVA.VN%3C%2Ftext%3E%3C%2Fsvg%3E";

        protected void Page_Load(object sender, EventArgs e)
        {
            var user = AuthService.GetCurrentUser();
            if (user == null)
            {
                string returnUrl = HttpUtility.UrlEncode(Request.RawUrl ?? "~/MyOrders.aspx");
                Response.Redirect("~/Login.aspx?returnUrl=" + returnUrl, false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                BindOrders(user);
            }
        }

        private void BindOrders(User user)
        {
            var allOrders = OrderService.GetOrdersByUser(user.UserID) ?? new List<Order>();
            string activeStatus = GetSelectedStatus();

            BuildStatusTabs(allOrders, activeStatus);

            var filteredOrders = string.IsNullOrEmpty(activeStatus)
                ? allOrders
                : allOrders.Where(o => string.Equals(o.OrderStatus, activeStatus, StringComparison.OrdinalIgnoreCase)).ToList();

            bool hasFiltered = filteredOrders.Count > 0;
            pnlEmptyOrders.Visible = !hasFiltered;
            rptOrders.Visible = hasFiltered;
            rptOrders.DataSource = filteredOrders;
            rptOrders.DataBind();

            if (!hasFiltered)
            {
                if (allOrders.Count == 0)
                {
                    litEmptyTitle.Text = "Bạn chưa có đơn hàng nào";
                    litEmptyDesc.Text = "Hãy khám phá bộ sưu tập mới nhất của NOVA.VN và đặt đơn hàng đầu tiên của bạn.";
                    lnkEmptyAction.Text = "Khám phá sản phẩm";
                    lnkEmptyAction.NavigateUrl = "~/Products.aspx";
                }
                else
                {
                    litEmptyTitle.Text = "Không có đơn hàng ở trạng thái này";
                    litEmptyDesc.Text = "Bạn hiện chưa có đơn nào thuộc mục “" + HttpUtility.HtmlEncode(GetStatusLabel(activeStatus)) + "”.";
                    lnkEmptyAction.Text = "Xem tất cả đơn hàng";
                    lnkEmptyAction.NavigateUrl = "~/MyOrders.aspx";
                }
            }

            litOrderSummary.Text = string.Format(
                VietnameseCulture,
                "Xin chào {0} — bạn hiện có {1:N0} đơn hàng.",
                HttpUtility.HtmlEncode(user.FullName ?? string.Empty),
                allOrders.Count);
        }

        private void BuildStatusTabs(List<Order> allOrders, string activeStatus)
        {
            int countAll = allOrders.Count;
            int countPending = allOrders.Count(o => string.Equals(o.OrderStatus, "Pending", StringComparison.OrdinalIgnoreCase));
            int countShipping = allOrders.Count(o => string.Equals(o.OrderStatus, "Shipping", StringComparison.OrdinalIgnoreCase));
            int countCompleted = allOrders.Count(o => string.Equals(o.OrderStatus, "Completed", StringComparison.OrdinalIgnoreCase));
            int countCancelled = allOrders.Count(o => string.Equals(o.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase));

            var sb = new StringBuilder();
            sb.Append(RenderStatusTab(string.Empty, "Tất cả", countAll, string.IsNullOrEmpty(activeStatus)));
            sb.Append(RenderStatusTab("Pending", "Chờ xử lý", countPending, string.Equals(activeStatus, "Pending", StringComparison.OrdinalIgnoreCase)));
            sb.Append(RenderStatusTab("Shipping", "Đang giao", countShipping, string.Equals(activeStatus, "Shipping", StringComparison.OrdinalIgnoreCase)));
            sb.Append(RenderStatusTab("Completed", "Hoàn thành", countCompleted, string.Equals(activeStatus, "Completed", StringComparison.OrdinalIgnoreCase)));
            sb.Append(RenderStatusTab("Cancelled", "Đã hủy", countCancelled, string.Equals(activeStatus, "Cancelled", StringComparison.OrdinalIgnoreCase)));

            litStatusTabs.Text = sb.ToString();
        }

        private string RenderStatusTab(string statusCode, string label, int count, bool isActive)
        {
            string url = string.IsNullOrEmpty(statusCode)
                ? ResolveUrl("~/MyOrders.aspx")
                : ResolveUrl("~/MyOrders.aspx?status=" + HttpUtility.UrlEncode(statusCode));

            string cls = isActive
                ? "inline-flex items-center gap-1.5 border-b-2 border-neutral-900 pb-3 text-xs uppercase tracking-wider font-semibold text-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900"
                : "inline-flex items-center gap-1.5 border-b-2 border-transparent pb-3 text-xs uppercase tracking-wider font-medium text-neutral-500 hover:text-neutral-900 transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900";

            string badgeCls = isActive
                ? "inline-flex items-center justify-center rounded-full bg-neutral-900 px-1.5 min-w-[20px] h-5 text-[10px] font-semibold text-white tabular-nums"
                : "inline-flex items-center justify-center rounded-full bg-neutral-100 px-1.5 min-w-[20px] h-5 text-[10px] font-medium text-neutral-600 tabular-nums";

            string currentAttr = isActive ? " aria-current=\"page\"" : string.Empty;

            return "<a href=\"" + HttpUtility.HtmlAttributeEncode(url) + "\" class=\"" + cls + "\"" + currentAttr + ">" +
                   "<span>" + HttpUtility.HtmlEncode(label) + "</span>" +
                   "<span class=\"" + badgeCls + "\">" + count.ToString("N0", VietnameseCulture) + "</span>" +
                   "</a>";
        }

        private string GetSelectedStatus()
        {
            string raw = (Request.QueryString["status"] ?? string.Empty).Trim();
            if (string.Equals(raw, "Pending", StringComparison.OrdinalIgnoreCase)) return "Pending";
            if (string.Equals(raw, "Shipping", StringComparison.OrdinalIgnoreCase)) return "Shipping";
            if (string.Equals(raw, "Completed", StringComparison.OrdinalIgnoreCase)) return "Completed";
            if (string.Equals(raw, "Cancelled", StringComparison.OrdinalIgnoreCase)) return "Cancelled";
            return string.Empty;
        }

        private static string GetStatusLabel(string status)
        {
            switch (status)
            {
                case "Pending": return "Chờ xử lý";
                case "Shipping": return "Đang giao";
                case "Completed": return "Hoàn thành";
                case "Cancelled": return "Đã hủy";
                default: return "Tất cả";
            }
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

            var rptDetails = e.Item.FindControl("rptDetails") as Repeater;
            if (rptDetails != null)
            {
                rptDetails.DataSource = order.OrderDetails;
                rptDetails.DataBind();
            }

            var btnCancel = e.Item.FindControl("btnCancel") as LinkButton;
            if (btnCancel != null)
            {
                btnCancel.Visible = string.Equals(order.OrderStatus, "Pending", StringComparison.OrdinalIgnoreCase);
            }
        }

        protected void rptOrders_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Cancel")
            {
                return;
            }

            var user = AuthService.GetCurrentUser();
            if (user == null)
            {
                Response.Redirect("~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode(Request.RawUrl ?? "~/MyOrders.aspx"), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            int orderId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out orderId) || orderId <= 0)
            {
                ShowFeedback("Mã đơn hàng không hợp lệ.", false);
                return;
            }

            string msg;
            bool cancelled = OrderService.CancelOrderByCustomer(orderId, user.UserID, out msg);
            ShowFeedback(msg, cancelled);
            BindOrders(user);
        }

        private void ShowFeedback(string message, bool success)
        {
            pnlFeedback.Visible = true;
            lblMessage.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
            pnlFeedback.CssClass = success
                ? "mb-6 border border-emerald-200 bg-emerald-50 px-4 py-3.5 text-sm font-medium text-emerald-900"
                : "mb-6 border border-red-200 bg-red-50 px-4 py-3.5 text-sm font-medium text-red-800";
        }

        protected string OrderStatusBadgeClass(object value)
        {
            string status = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
            switch (status)
            {
                case "Pending":
                    return "inline-flex border border-amber-300 bg-amber-50 px-2.5 py-1 text-xs font-semibold text-amber-800";
                case "Shipping":
                    return "inline-flex border border-blue-300 bg-blue-50 px-2.5 py-1 text-xs font-semibold text-blue-800";
                case "Completed":
                    return "inline-flex border border-green-300 bg-green-50 px-2.5 py-1 text-xs font-semibold text-green-800";
                case "Cancelled":
                    return "inline-flex border border-red-300 bg-red-50 px-2.5 py-1 text-xs font-semibold text-red-800";
                default:
                    return "inline-flex border border-neutral-300 bg-neutral-100 px-2.5 py-1 text-xs font-semibold text-neutral-700";
            }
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

        protected string FormatDateTime(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return string.Empty;
            }

            DateTime dt;
            if (value is DateTime)
            {
                dt = (DateTime)value;
            }
            else if (!DateTime.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            {
                return string.Empty;
            }

            return dt.ToString("dd/MM/yyyy HH:mm", VietnameseCulture);
        }

        protected string Encode(object value)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty);
        }
    }
}
