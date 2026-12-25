using System;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NovaShop.Services;

namespace NovaShop
{
    public partial class Register : Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlFeedback;
        protected global::System.Web.UI.WebControls.Label lblMessage;
        protected global::System.Web.UI.WebControls.ValidationSummary vsRegister;
        protected global::System.Web.UI.WebControls.Panel pnlRegisterForm;
        protected global::System.Web.UI.WebControls.TextBox txtFullName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvFullName;
        protected global::System.Web.UI.WebControls.TextBox txtEmail;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvEmail;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revEmail;
        protected global::System.Web.UI.WebControls.TextBox txtPhone;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvPhone;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revPhone;
        protected global::System.Web.UI.WebControls.TextBox txtAddress;
        protected global::System.Web.UI.WebControls.TextBox txtPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvPassword;
        protected global::System.Web.UI.WebControls.TextBox txtConfirmPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvConfirmPassword;
        protected global::System.Web.UI.WebControls.CompareValidator cvConfirmPassword;
        protected global::System.Web.UI.WebControls.Button btnRegister;
        protected global::System.Web.UI.WebControls.HyperLink lnkLogin;

        private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        protected void Page_Init(object sender, EventArgs e)
        {
            UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string safeReturnUrl = GetSafeLocalReturnUrl(Request.QueryString["returnUrl"]);
            lnkLogin.NavigateUrl = !string.IsNullOrEmpty(safeReturnUrl)
                ? "~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode(safeReturnUrl)
                : "~/Login.aspx";

            if (!IsPostBack && AuthService.GetCurrentUser() != null)
            {
                string target = AuthService.IsAdmin() ? "~/Admin/Default.aspx" : "~/Default.aspx";
                Response.Redirect(ResolveUrl(target), false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Page.Validate("Register");
            if (!Page.IsValid)
            {
                return;
            }

            string fullName = (txtFullName.Text ?? string.Empty).Trim();
            string email = (txtEmail.Text ?? string.Empty).Trim();
            string phone = (txtPhone.Text ?? string.Empty).Trim();
            string address = (txtAddress.Text ?? string.Empty).Trim();
            string password = txtPassword.Text ?? string.Empty;
            string confirmPassword = txtConfirmPassword.Text ?? string.Empty;

            if (fullName.Length == 0)
            {
                ShowError("Vui lòng nhập họ và tên.");
                return;
            }

            if (!EmailPattern.IsMatch(email))
            {
                ShowError("Định dạng email không hợp lệ.");
                return;
            }

            int digitCount = CountDigits(phone);
            if (digitCount < 9 || digitCount > 15)
            {
                ShowError("Số điện thoại phải chứa từ 9 đến 15 chữ số.");
                return;
            }

            if (password.Length < 6)
            {
                ShowError("Mật khẩu phải có ít nhất 6 ký tự.");
                return;
            }

            if (password != confirmPassword)
            {
                ShowError("Mật khẩu xác nhận không khớp.");
                return;
            }

            string error;
            var user = AuthService.Register(fullName, email, phone, address, password, out error);
            if (user == null)
            {
                ShowError(error);
                return;
            }

            // AuthService.Register đã tự động đăng nhập Session["User"] -> điều hướng thẳng về trang đích
            string safeReturnUrl = GetSafeLocalReturnUrl(Request.QueryString["returnUrl"]);
            string target = (!string.IsNullOrEmpty(safeReturnUrl) && !IsAdminUrl(safeReturnUrl))
                ? safeReturnUrl
                : "~/Default.aspx";

            Response.Redirect(ResolveUrl(target), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void ShowError(string message)
        {
            pnlFeedback.Visible = true;
            lblMessage.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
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
