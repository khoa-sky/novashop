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
        protected global::System.Web.UI.WebControls.Literal litAvatarInitials;
        protected global::System.Web.UI.WebControls.Literal litAccountFullName;
        protected global::System.Web.UI.WebControls.Literal litTierBadge;
        protected global::System.Web.UI.WebControls.Literal litAccountEmail;
        protected global::System.Web.UI.WebControls.Literal litAccountJoinDate;
        protected global::System.Web.UI.WebControls.Literal litTierProgressNote;
        protected global::System.Web.UI.WebControls.Literal litTierProgressBar;
        protected global::System.Web.UI.WebControls.Literal litStatTotalOrders;
        protected global::System.Web.UI.WebControls.Literal litStatActiveOrders;
        protected global::System.Web.UI.WebControls.Literal litStatCompletedOrders;
        protected global::System.Web.UI.WebControls.Literal litStatTotalSpend;
        protected global::System.Web.UI.WebControls.Literal litAccountTabs;

        protected global::System.Web.UI.WebControls.Panel pnlTabOrders;
        protected global::System.Web.UI.WebControls.Literal litStatusTabs;
        protected global::System.Web.UI.WebControls.Panel pnlOrderSearch;
        protected global::System.Web.UI.WebControls.TextBox txtOrderSearch;
        protected global::System.Web.UI.WebControls.Button btnSearchOrders;
        protected global::System.Web.UI.WebControls.LinkButton btnClearOrderSearch;
        protected global::System.Web.UI.WebControls.Panel pnlFeedback;
        protected global::System.Web.UI.WebControls.Literal litFeedback;
        protected global::System.Web.UI.WebControls.Panel pnlEmptyOrders;
        protected global::System.Web.UI.WebControls.Literal litEmptyTitle;
        protected global::System.Web.UI.WebControls.Literal litEmptyDesc;
        protected global::System.Web.UI.WebControls.HyperLink lnkEmptyAction;
        protected global::System.Web.UI.WebControls.Repeater rptOrders;

        protected global::System.Web.UI.WebControls.Panel pnlTabProfile;
        protected global::System.Web.UI.WebControls.Panel pnlProfileFeedback;
        protected global::System.Web.UI.WebControls.Label lblProfileMessage;
        protected global::System.Web.UI.WebControls.Literal litProfileEmail;
        protected global::System.Web.UI.WebControls.Literal litProfileRole;
        protected global::System.Web.UI.WebControls.Literal litProfileCreatedAt;
        protected global::System.Web.UI.WebControls.Panel pnlProfileForm;
        protected global::System.Web.UI.WebControls.TextBox txtProfileFullName;
        protected global::System.Web.UI.WebControls.TextBox txtProfilePhone;
        protected global::System.Web.UI.WebControls.TextBox txtProfileAddress;
        protected global::System.Web.UI.WebControls.Button btnSaveProfile;

        protected global::System.Web.UI.WebControls.Panel pnlTabPassword;
        protected global::System.Web.UI.WebControls.Panel pnlPasswordFeedback;
        protected global::System.Web.UI.WebControls.Label lblPasswordMessage;
        protected global::System.Web.UI.WebControls.Panel pnlPasswordForm;
        protected global::System.Web.UI.WebControls.TextBox txtCurrentPassword;
        protected global::System.Web.UI.WebControls.TextBox txtNewPassword;
        protected global::System.Web.UI.WebControls.TextBox txtConfirmNewPassword;
        protected global::System.Web.UI.WebControls.Button btnChangePassword;

        private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");
        private const decimal SilverThreshold = 1000000m;
        private const decimal GoldThreshold = 3000000m;

        private const string PlaceholderImageDataUri =
            "data:image/svg+xml;charset=UTF-8,%3Csvg%20xmlns%3D%27http%3A%2F%2Fwww.w3.org%2F2000%2Fsvg%27%20viewBox%3D%270%200%20300%20400%27%3E%3Crect%20width%3D%27300%27%20height%3D%27400%27%20fill%3D%27%23f5f5f5%27%2F%3E%3Ctext%20x%3D%27150%27%20y%3D%27205%27%20text-anchor%3D%27middle%27%20font-family%3D%27Georgia%2Cserif%27%20font-size%3D%2722%27%20fill%3D%27%23737373%27%3ENOVA.VN%3C%2Ftext%3E%3C%2Fsvg%3E";

        private string CurrentOrderSearch
        {
            get { return (ViewState["OrderSearch"] as string) ?? string.Empty; }
            set { ViewState["OrderSearch"] = value ?? string.Empty; }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var user = GetAuthenticatedFreshUser();
            if (user == null)
            {
                RedirectToLogin();
                return;
            }

            if (!IsPostBack)
            {
                CurrentOrderSearch = (Request.QueryString["q"] ?? string.Empty).Trim();
                txtOrderSearch.Text = CurrentOrderSearch;
                LoadAccountPortal(user, true);
            }
        }

        private User GetAuthenticatedFreshUser()
        {
            var sessionUser = AuthService.GetCurrentUser();
            if (sessionUser == null)
            {
                return null;
            }

            var freshUser = AuthService.GetUserById(sessionUser.UserID);
            return freshUser ?? sessionUser;
        }

        private void RedirectToLogin()
        {
            string returnUrl = HttpUtility.UrlEncode(Request.RawUrl ?? "~/MyOrders.aspx");
            Response.Redirect("~/Login.aspx?returnUrl=" + returnUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private string GetActiveTab()
        {
            string raw = (Request.QueryString["tab"] ?? string.Empty).Trim().ToLowerInvariant();
            if (raw == "profile") return "profile";
            if (raw == "password") return "password";
            return "orders";
        }

        private void LoadAccountPortal(User user, bool populateProfileInputs)
        {
            var allOrders = OrderService.GetOrdersByUser(user.UserID) ?? new List<Order>();
            string activeTab = GetActiveTab();

            BindAccountOverview(user, allOrders);
            BuildAccountNavTabs(activeTab, allOrders.Count);

            pnlTabOrders.Visible = (activeTab == "orders");
            pnlTabProfile.Visible = (activeTab == "profile");
            pnlTabPassword.Visible = (activeTab == "password");

            if (activeTab == "profile")
            {
                Page.Title = "Hồ sơ tài khoản";
                BindProfileSection(user, populateProfileInputs);
            }
            else if (activeTab == "password")
            {
                Page.Title = "Đổi mật khẩu & Bảo mật";
            }
            else
            {
                Page.Title = "Tài khoản & Đơn hàng của tôi";
                BindOrdersSection(allOrders);
            }
        }

        private void BindAccountOverview(User user, List<Order> allOrders)
        {
            string fullName = string.IsNullOrWhiteSpace(user.FullName) ? "Khách hàng NOVA" : user.FullName.Trim();
            litAvatarInitials.Text = HttpUtility.HtmlEncode(GetInitials(fullName));
            litAccountFullName.Text = HttpUtility.HtmlEncode(fullName);
            litAccountEmail.Text = HttpUtility.HtmlEncode(user.Email ?? string.Empty);
            litAccountJoinDate.Text = user.CreatedAt.ToString("dd/MM/yyyy", VietnameseCulture);

            int totalOrders = allOrders.Count;
            int activeOrders = allOrders.Count(o =>
                string.Equals(o.OrderStatus, "Pending", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(o.OrderStatus, "Shipping", StringComparison.OrdinalIgnoreCase));
            int completedOrders = allOrders.Count(o =>
                string.Equals(o.OrderStatus, "Completed", StringComparison.OrdinalIgnoreCase));
            decimal totalSpend = allOrders
                .Where(o => string.Equals(o.OrderStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                .Sum(o => o.TotalAmount);

            litStatTotalOrders.Text = totalOrders.ToString("N0", VietnameseCulture);
            litStatActiveOrders.Text = activeOrders.ToString("N0", VietnameseCulture);
            litStatCompletedOrders.Text = completedOrders.ToString("N0", VietnameseCulture);
            litStatTotalSpend.Text = FormatMoney(totalSpend);

            if (totalSpend >= GoldThreshold)
            {
                litTierBadge.Text = "<span class=\"inline-flex items-center border border-amber-300 bg-amber-50 px-2.5 py-0.5 text-[11px] font-semibold uppercase tracking-wider text-amber-900\">Hạng Vàng &middot; VIP Gold</span>";
                litTierProgressNote.Text = "Bạn đã đạt hạng thành viên cao nhất tại NOVA.VN.";
                litTierProgressBar.Text = "<div class=\"h-full bg-neutral-900\" style=\"width: 100%;\"></div>";
            }
            else if (totalSpend >= SilverThreshold)
            {
                decimal remaining = GoldThreshold - totalSpend;
                int percent = (int)Math.Min(100, Math.Round((totalSpend / GoldThreshold) * 100m));
                litTierBadge.Text = "<span class=\"inline-flex items-center border border-neutral-300 bg-neutral-100 px-2.5 py-0.5 text-[11px] font-semibold uppercase tracking-wider text-neutral-800\">Hạng Bạc &middot; Silver Member</span>";
                litTierProgressNote.Text = "Còn " + HttpUtility.HtmlEncode(FormatMoney(remaining)) + " chi tiêu hoàn thành để lên Hạng Vàng VIP.";
                litTierProgressBar.Text = "<div class=\"h-full bg-neutral-900\" style=\"width: " + percent + "%;\"></div>";
            }
            else
            {
                decimal remaining = SilverThreshold - totalSpend;
                int percent = (int)Math.Min(100, Math.Round((totalSpend / SilverThreshold) * 100m));
                litTierBadge.Text = "<span class=\"inline-flex items-center border border-neutral-200 bg-white px-2.5 py-0.5 text-[11px] font-semibold uppercase tracking-wider text-neutral-700\">Thành viên Mới &middot; Member</span>";
                litTierProgressNote.Text = "Còn " + HttpUtility.HtmlEncode(FormatMoney(remaining)) + " chi tiêu hoàn thành để lên Hạng Bạc.";
                litTierProgressBar.Text = "<div class=\"h-full bg-neutral-900\" style=\"width: " + percent + "%;\"></div>";
            }
        }

        private void BuildAccountNavTabs(string activeTab, int totalOrders)
        {
            var sb = new StringBuilder();
            sb.Append(RenderAccountNavTab("orders", "Lịch sử mua hàng", totalOrders, activeTab == "orders"));
            sb.Append(RenderAccountNavTab("profile", "Thông tin cá nhân & Địa chỉ", null, activeTab == "profile"));
            sb.Append(RenderAccountNavTab("password", "Đổi mật khẩu & Bảo mật", null, activeTab == "password"));
            litAccountTabs.Text = sb.ToString();
        }

        private string RenderAccountNavTab(string tabCode, string label, int? count, bool isActive)
        {
            string url = ResolveUrl("~/MyOrders.aspx?tab=" + HttpUtility.UrlEncode(tabCode));
            string cls = isActive
                ? "inline-flex items-center gap-2 border-b-2 border-neutral-900 pb-3.5 text-xs font-semibold uppercase tracking-widest text-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900"
                : "inline-flex items-center gap-2 border-b-2 border-transparent pb-3.5 text-xs font-medium uppercase tracking-widest text-neutral-500 hover:text-neutral-900 transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900";
            string currentAttr = isActive ? " aria-current=\"page\"" : string.Empty;

            string badgeHtml = string.Empty;
            if (count.HasValue)
            {
                string badgeCls = isActive
                    ? "inline-flex items-center justify-center rounded-full bg-neutral-900 px-1.5 min-w-[20px] h-5 text-[10px] font-semibold text-white tabular-nums"
                    : "inline-flex items-center justify-center rounded-full bg-neutral-100 px-1.5 min-w-[20px] h-5 text-[10px] font-medium text-neutral-600 tabular-nums";
                badgeHtml = "<span class=\"" + badgeCls + "\">" + count.Value.ToString("N0", VietnameseCulture) + "</span>";
            }

            return "<a href=\"" + HttpUtility.HtmlAttributeEncode(url) + "\" class=\"" + cls + "\"" + currentAttr + ">" +
                   "<span>" + HttpUtility.HtmlEncode(label) + "</span>" +
                   badgeHtml +
                   "</a>";
        }

        private void BindProfileSection(User user, bool populateInputs)
        {
            litProfileEmail.Text = HttpUtility.HtmlEncode(user.Email ?? string.Empty);
            litProfileRole.Text = string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase)
                ? "Quản trị viên hệ thống"
                : "Khách hàng thành viên";
            litProfileCreatedAt.Text = user.CreatedAt.ToString("dd/MM/yyyy HH:mm", VietnameseCulture);

            if (populateInputs)
            {
                txtProfileFullName.Text = user.FullName ?? string.Empty;
                txtProfilePhone.Text = user.Phone ?? string.Empty;
                txtProfileAddress.Text = user.Address ?? string.Empty;
            }
        }

        private void BindOrdersSection(List<Order> allOrders)
        {
            string activeStatus = GetSelectedStatus();
            string keyword = (CurrentOrderSearch ?? string.Empty).Trim();

            BuildStatusTabs(allOrders, activeStatus, keyword);
            btnClearOrderSearch.Visible = keyword.Length > 0;

            IEnumerable<Order> query = allOrders;
            if (!string.IsNullOrEmpty(activeStatus))
            {
                query = query.Where(o => string.Equals(o.OrderStatus, activeStatus, StringComparison.OrdinalIgnoreCase));
            }

            if (keyword.Length > 0)
            {
                string normalizedKw = keyword.TrimStart('#').Trim();
                query = query.Where(o => MatchesOrderSearch(o, normalizedKw));
            }

            var filteredOrders = query.ToList();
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
                else if (keyword.Length > 0)
                {
                    litEmptyTitle.Text = "Không tìm thấy đơn hàng phù hợp";
                    litEmptyDesc.Text = "Không có đơn hàng nào khớp với từ khóa “" + HttpUtility.HtmlEncode(keyword) + "”.";
                    lnkEmptyAction.Text = "Xem tất cả đơn hàng";
                    lnkEmptyAction.NavigateUrl = "~/MyOrders.aspx?tab=orders";
                }
                else
                {
                    litEmptyTitle.Text = "Không có đơn hàng ở trạng thái này";
                    litEmptyDesc.Text = "Bạn hiện chưa có đơn nào thuộc mục “" + HttpUtility.HtmlEncode(GetStatusLabel(activeStatus)) + "”.";
                    lnkEmptyAction.Text = "Xem tất cả đơn hàng";
                    lnkEmptyAction.NavigateUrl = "~/MyOrders.aspx?tab=orders";
                }
            }
        }

        private static bool MatchesOrderSearch(Order order, string keyword)
        {
            if (order == null || string.IsNullOrEmpty(keyword))
            {
                return true;
            }

            if (order.OrderID.ToString(CultureInfo.InvariantCulture).IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            if (order.OrderDetails != null)
            {
                foreach (var detail in order.OrderDetails)
                {
                    if (detail != null && detail.Variant != null && detail.Variant.Product != null)
                    {
                        string prodName = detail.Variant.Product.ProductName ?? string.Empty;
                        if (prodName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private void BuildStatusTabs(List<Order> allOrders, string activeStatus, string keyword)
        {
            int countAll = allOrders.Count;
            int countPending = allOrders.Count(o => string.Equals(o.OrderStatus, "Pending", StringComparison.OrdinalIgnoreCase));
            int countShipping = allOrders.Count(o => string.Equals(o.OrderStatus, "Shipping", StringComparison.OrdinalIgnoreCase));
            int countCompleted = allOrders.Count(o => string.Equals(o.OrderStatus, "Completed", StringComparison.OrdinalIgnoreCase));
            int countCancelled = allOrders.Count(o => string.Equals(o.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase));

            var sb = new StringBuilder();
            sb.Append(RenderStatusTab(string.Empty, "Tất cả", countAll, string.IsNullOrEmpty(activeStatus), keyword));
            sb.Append(RenderStatusTab("Pending", "Chờ xử lý", countPending, string.Equals(activeStatus, "Pending", StringComparison.OrdinalIgnoreCase), keyword));
            sb.Append(RenderStatusTab("Shipping", "Đang giao", countShipping, string.Equals(activeStatus, "Shipping", StringComparison.OrdinalIgnoreCase), keyword));
            sb.Append(RenderStatusTab("Completed", "Hoàn thành", countCompleted, string.Equals(activeStatus, "Completed", StringComparison.OrdinalIgnoreCase), keyword));
            sb.Append(RenderStatusTab("Cancelled", "Đã hủy", countCancelled, string.Equals(activeStatus, "Cancelled", StringComparison.OrdinalIgnoreCase), keyword));

            litStatusTabs.Text = sb.ToString();
        }

        private string RenderStatusTab(string statusCode, string label, int count, bool isActive, string keyword)
        {
            var queryParts = new List<string>();
            queryParts.Add("tab=orders");
            if (!string.IsNullOrEmpty(statusCode))
            {
                queryParts.Add("status=" + HttpUtility.UrlEncode(statusCode));
            }
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                queryParts.Add("q=" + HttpUtility.UrlEncode(keyword));
            }

            string url = ResolveUrl("~/MyOrders.aspx") + "?" + string.Join("&", queryParts);

            string cls = isActive
                ? "inline-flex items-center gap-1.5 border border-neutral-900 bg-neutral-900 text-white px-3 py-1.5 text-xs font-medium focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900"
                : "inline-flex items-center gap-1.5 border border-neutral-200 bg-white text-neutral-600 hover:border-neutral-900 hover:text-neutral-900 px-3 py-1.5 text-xs font-medium transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900";

            string badgeCls = isActive
                ? "inline-flex items-center justify-center rounded-full bg-white/20 px-1.5 min-w-[18px] h-4 text-[10px] font-semibold text-white tabular-nums"
                : "inline-flex items-center justify-center rounded-full bg-neutral-100 px-1.5 min-w-[18px] h-4 text-[10px] font-medium text-neutral-600 tabular-nums";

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

        protected void btnSearchOrders_Click(object sender, EventArgs e)
        {
            var user = GetAuthenticatedFreshUser();
            if (user == null)
            {
                RedirectToLogin();
                return;
            }

            pnlFeedback.Visible = false;
            CurrentOrderSearch = (txtOrderSearch.Text ?? string.Empty).Trim();
            LoadAccountPortal(user, false);
        }

        protected void btnClearOrderSearch_Click(object sender, EventArgs e)
        {
            var user = GetAuthenticatedFreshUser();
            if (user == null)
            {
                RedirectToLogin();
                return;
            }

            pnlFeedback.Visible = false;
            CurrentOrderSearch = string.Empty;
            txtOrderSearch.Text = string.Empty;
            LoadAccountPortal(user, false);
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            var user = GetAuthenticatedFreshUser();
            if (user == null)
            {
                RedirectToLogin();
                return;
            }

            string errorMessage;
            bool updated = AuthService.UpdateProfile(
                user.UserID,
                txtProfileFullName.Text,
                txtProfilePhone.Text,
                txtProfileAddress.Text,
                out errorMessage);

            if (updated)
            {
                var latestUser = AuthService.GetCurrentUser() ?? user;
                ShowProfileFeedback("Đã lưu thông tin cá nhân và địa chỉ giao hàng mặc định thành công.", true);
                LoadAccountPortal(latestUser, true);
            }
            else
            {
                ShowProfileFeedback(errorMessage, false);
                LoadAccountPortal(user, false);
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            var user = GetAuthenticatedFreshUser();
            if (user == null)
            {
                RedirectToLogin();
                return;
            }

            string currentPwd = txtCurrentPassword.Text ?? string.Empty;
            string newPwd = txtNewPassword.Text ?? string.Empty;
            string confirmPwd = txtConfirmNewPassword.Text ?? string.Empty;

            if (!string.Equals(newPwd, confirmPwd, StringComparison.Ordinal))
            {
                ShowPasswordFeedback("Mật khẩu xác nhận không khớp với mật khẩu mới.", false);
                LoadAccountPortal(user, false);
                return;
            }

            string errorMessage;
            bool changed = AuthService.ChangePassword(user.UserID, currentPwd, newPwd, out errorMessage);
            if (changed)
            {
                txtCurrentPassword.Text = string.Empty;
                txtNewPassword.Text = string.Empty;
                txtConfirmNewPassword.Text = string.Empty;
                ShowPasswordFeedback("Đổi mật khẩu thành công. Tài khoản của bạn đã được bảo vệ với mật khẩu mới.", true);
            }
            else
            {
                ShowPasswordFeedback(errorMessage, false);
            }

            LoadAccountPortal(user, false);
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
            if (e.CommandName != "Cancel" && e.CommandName != "Reorder")
            {
                return;
            }

            var user = GetAuthenticatedFreshUser();
            if (user == null)
            {
                RedirectToLogin();
                return;
            }

            int orderId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out orderId) || orderId <= 0)
            {
                ShowOrderFeedback("Mã đơn hàng không hợp lệ.", false, false);
                LoadAccountPortal(user, false);
                return;
            }

            if (e.CommandName == "Cancel")
            {
                string msg;
                bool cancelled = OrderService.CancelOrderByCustomer(orderId, user.UserID, out msg);
                ShowOrderFeedback(msg, cancelled, false);
                LoadAccountPortal(user, false);
                return;
            }

            if (e.CommandName == "Reorder")
            {
                HandleReorder(user, orderId);
                LoadAccountPortal(user, false);
            }
        }

        private void HandleReorder(User user, int orderId)
        {
            var allOrders = OrderService.GetOrdersByUser(user.UserID) ?? new List<Order>();
            var targetOrder = allOrders.FirstOrDefault(o => o.OrderID == orderId);
            if (targetOrder == null || targetOrder.OrderDetails == null || targetOrder.OrderDetails.Count == 0)
            {
                ShowOrderFeedback("Không tìm thấy sản phẩm trong đơn hàng #" + orderId + " để mua lại.", false, false);
                return;
            }

            int addedLines = 0;
            int totalQtyAdded = 0;
            var unavailableNames = new List<string>();

            foreach (var detail in targetOrder.OrderDetails)
            {
                if (detail == null) continue;

                string itemMsg;
                bool added = CartService.AddToCart(detail.VariantID, detail.Quantity, out itemMsg);
                if (added)
                {
                    addedLines++;
                    totalQtyAdded += detail.Quantity;
                }
                else
                {
                    string prodName = (detail.Variant != null && detail.Variant.Product != null && !string.IsNullOrWhiteSpace(detail.Variant.Product.ProductName))
                        ? detail.Variant.Product.ProductName
                        : ("Biến thể #" + detail.VariantID);
                    string variantMeta = detail.Variant != null
                        ? string.Format(" ({0} / {1})", detail.Variant.ColorName, detail.Variant.SizeName)
                        : string.Empty;
                    unavailableNames.Add(prodName + variantMeta);
                }
            }

            if (addedLines == 0)
            {
                ShowOrderFeedback(
                    "Các sản phẩm trong đơn #" + orderId + " hiện đã hết hàng hoặc vượt tồn kho cho phép trong giỏ.",
                    false,
                    false);
                return;
            }

            string summary = string.Format(
                VietnameseCulture,
                "Đã thêm lại {0:N0} sản phẩm từ đơn #{1} vào giỏ hàng.",
                totalQtyAdded,
                orderId);

            if (unavailableNames.Count > 0)
            {
                summary += " Một số mục tạm hết hàng hoặc vượt tồn kho: " + string.Join(", ", unavailableNames) + ".";
            }

            ShowOrderFeedback(summary, true, true);
        }

        private void ShowOrderFeedback(string message, bool success, bool includeCartLink)
        {
            pnlFeedback.Visible = true;
            string html = "<span>" + HttpUtility.HtmlEncode(message ?? string.Empty) + "</span>";
            if (includeCartLink)
            {
                string cartUrl = HttpUtility.HtmlAttributeEncode(ResolveUrl("~/Cart.aspx"));
                html += " <a href=\"" + cartUrl + "\" class=\"ml-2 inline-flex items-center font-semibold underline underline-offset-4 hover:text-neutral-900\">Xem giỏ hàng &rarr;</a>";
            }
            litFeedback.Text = html;
            pnlFeedback.CssClass = success
                ? "mb-6 border border-emerald-200 bg-emerald-50 px-4 py-3.5 text-sm font-medium text-emerald-900"
                : "mb-6 border border-red-200 bg-red-50 px-4 py-3.5 text-sm font-medium text-red-800";
        }

        private void ShowProfileFeedback(string message, bool success)
        {
            pnlProfileFeedback.Visible = true;
            lblProfileMessage.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
            pnlProfileFeedback.CssClass = success
                ? "mb-6 border border-emerald-200 bg-emerald-50 px-4 py-3.5 text-sm font-medium text-emerald-900"
                : "mb-6 border border-red-200 bg-red-50 px-4 py-3.5 text-sm font-medium text-red-800";
        }

        private void ShowPasswordFeedback(string message, bool success)
        {
            pnlPasswordFeedback.Visible = true;
            lblPasswordMessage.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
            pnlPasswordFeedback.CssClass = success
                ? "mb-6 border border-emerald-200 bg-emerald-50 px-4 py-3.5 text-sm font-medium text-emerald-900"
                : "mb-6 border border-red-200 bg-red-50 px-4 py-3.5 text-sm font-medium text-red-800";
        }

        protected string RenderOrderProgress(object value)
        {
            string status = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;

            if (string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                return "<div class=\"flex items-center gap-2 text-xs font-medium text-red-700\">" +
                       "<span class=\"inline-block w-2 h-2 rounded-full bg-red-600\" aria-hidden=\"true\"></span>" +
                       "<span>Đơn hàng đã được hủy &mdash; tồn kho sản phẩm đã hoàn lại hệ thống.</span>" +
                       "</div>";
            }

            int currentStep = 1;
            if (string.Equals(status, "Shipping", StringComparison.OrdinalIgnoreCase)) currentStep = 2;
            else if (string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase)) currentStep = 3;

            string step1Dot = "bg-neutral-900 text-white border-neutral-900";
            string step2Dot = currentStep >= 2 ? "bg-neutral-900 text-white border-neutral-900" : "bg-white text-neutral-400 border-neutral-300";
            string step3Dot = currentStep >= 3 ? "bg-emerald-600 text-white border-emerald-600" : "bg-white text-neutral-400 border-neutral-300";

            string line1 = currentStep >= 2 ? "bg-neutral-900" : "bg-neutral-200";
            string line2 = currentStep >= 3 ? "bg-emerald-600" : "bg-neutral-200";

            string step1Text = "text-neutral-900 font-medium";
            string step2Text = currentStep >= 2 ? "text-neutral-900 font-medium" : "text-neutral-400";
            string step3Text = currentStep >= 3 ? "text-emerald-700 font-semibold" : "text-neutral-400";

            var sb = new StringBuilder();
            sb.Append("<ol class=\"grid grid-cols-3 gap-2 items-center text-[11px] sm:text-xs\" aria-label=\"Tiến trình giao hàng\">");

            sb.Append("<li class=\"flex items-center gap-2\">");
            sb.Append("<span class=\"w-5 h-5 shrink-0 rounded-full border flex items-center justify-center text-[10px] font-semibold ").Append(step1Dot).Append("\">1</span>");
            sb.Append("<span class=\"truncate ").Append(step1Text).Append("\">Chờ xác nhận</span>");
            sb.Append("<span class=\"hidden sm:block flex-1 h-px ").Append(line1).Append("\" aria-hidden=\"true\"></span>");
            sb.Append("</li>");

            sb.Append("<li class=\"flex items-center gap-2\">");
            sb.Append("<span class=\"w-5 h-5 shrink-0 rounded-full border flex items-center justify-center text-[10px] font-semibold ").Append(step2Dot).Append("\">2</span>");
            sb.Append("<span class=\"truncate ").Append(step2Text).Append("\">Đang giao hàng</span>");
            sb.Append("<span class=\"hidden sm:block flex-1 h-px ").Append(line2).Append("\" aria-hidden=\"true\"></span>");
            sb.Append("</li>");

            sb.Append("<li class=\"flex items-center gap-2\">");
            sb.Append("<span class=\"w-5 h-5 shrink-0 rounded-full border flex items-center justify-center text-[10px] font-semibold ").Append(step3Dot).Append("\">3</span>");
            sb.Append("<span class=\"truncate ").Append(step3Text).Append("\">Giao thành công</span>");
            sb.Append("</li>");

            sb.Append("</ol>");
            return sb.ToString();
        }

        private static string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                return "NV";
            }

            string[] parts = fullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
            {
                return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper(VietnameseCulture);
            }

            string first = parts[0].Substring(0, 1);
            string last = parts[parts.Length - 1].Substring(0, 1);
            return (first + last).ToUpper(VietnameseCulture);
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
