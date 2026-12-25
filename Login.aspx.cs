using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Services;

namespace NovaShop
{
    public partial class Login : Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlFeedback;
        protected global::System.Web.UI.WebControls.Label lblMessage;
        protected global::System.Web.UI.WebControls.ValidationSummary vsLogin;
        protected global::System.Web.UI.WebControls.Panel pnlLoginForm;
        protected global::System.Web.UI.WebControls.TextBox txtEmail;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvEmail;
        protected global::System.Web.UI.WebControls.TextBox txtPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvPassword;
        protected global::System.Web.UI.WebControls.Button btnLogin;
        protected global::System.Web.UI.WebControls.HyperLink lnkRegister;

        protected void Page_Init(object sender, EventArgs e)
        {
            UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string safeReturnUrl = GetSafeLocalReturnUrl(Request.QueryString["returnUrl"]);
            lnkRegister.NavigateUrl = !string.IsNullOrEmpty(safeReturnUrl)
                ? "~/Register.aspx?returnUrl=" + HttpUtility.UrlEncode(safeReturnUrl)
                : "~/Register.aspx";

            if (!IsPostBack)
            {
                var currentUser = AuthService.GetCurrentUser();
                if (currentUser != null)
                {
                    if (IsAdminUrl(safeReturnUrl) && !AuthService.IsAdmin())
                    {
                        ShowFeedback(
                            "Tài khoản của bạn không có quyền Quản trị. Vui lòng đăng nhập bằng tài khoản Quản trị viên hoặc quay lại cửa hàng.",
                            false);
                        return;
                    }

                    RedirectAfterLogin(safeReturnUrl);
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Page.Validate("Login");
            if (!Page.IsValid)
            {
                return;
            }

            string error;
            var user = AuthService.Login(txtEmail.Text, txtPassword.Text, out error);
            if (user == null)
            {
                ShowFeedback(error, true);
                return;
            }

            string safeReturnUrl = GetSafeLocalReturnUrl(Request.QueryString["returnUrl"]);
            RedirectAfterLogin(safeReturnUrl);
        }

        private void RedirectAfterLogin(string safeReturnUrl)
        {
            string target;
            if (!string.IsNullOrEmpty(safeReturnUrl))
            {
                if (IsAdminUrl(safeReturnUrl) && !AuthService.IsAdmin())
                {
                    target = "~/Default.aspx";
                }
                else
                {
                    target = safeReturnUrl;
                }
            }
            else if (AuthService.IsAdmin())
            {
                target = "~/Admin/Default.aspx";
            }
            else
            {
                target = "~/Default.aspx";
            }

            Response.Redirect(ResolveUrl(target), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void ShowFeedback(string message, bool isError)
        {
            pnlFeedback.Visible = true;
            lblMessage.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
            pnlFeedback.CssClass = isError
                ? "mb-5 border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800"
                : "mb-5 border border-amber-300 bg-amber-50 px-4 py-3 text-sm text-amber-900";
        }

        private static string GetSafeLocalReturnUrl(string rawUrl)
        {
            if (string.IsNullOrWhiteSpace(rawUrl))
            {
                return string.Empty;
            }

            string url = rawUrl.Trim();
            if (url.IndexOf('\r') >= 0 || url.IndexOf('\n') >= 0 || url.IndexOf("://", StringComparison.Ordinal) >= 0)
            {
                return string.Empty;
            }

            if (url.StartsWith("//", StringComparison.Ordinal) || url.StartsWith("/\\", StringComparison.Ordinal))
            {
                return string.Empty;
            }

            if (url.StartsWith("~/", StringComparison.Ordinal))
            {
                if (url.Length > 2 && (url[2] == '/' || url[2] == '\\'))
                {
                    return string.Empty;
                }
                return url;
            }

            if (url.StartsWith("/", StringComparison.Ordinal))
            {
                return url;
            }

            // Hỗ trợ trường hợp truyền tên trang tương đối an toàn như "MyOrders.aspx"
            if (url.IndexOf('\\') < 0 && url.IndexOf(':') < 0 && url.IndexOf("..", StringComparison.Ordinal) < 0)
            {
                return "~/" + url;
            }

            return string.Empty;
        }

        private static bool IsAdminUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }

            string normalized = url.Trim();
            return normalized.StartsWith("~/Admin", StringComparison.OrdinalIgnoreCase) ||
                   normalized.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase);
        }
    }
}
