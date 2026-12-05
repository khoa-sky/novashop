using System;
using System.Web.UI;
using NovaShop.Services;

namespace NovaShop
{
    public partial class Register : Page
    {
        // Control field declarations (no .designer.cs files)
        protected global::System.Web.UI.WebControls.TextBox txtFullName;
        protected global::System.Web.UI.WebControls.TextBox txtEmail;
        protected global::System.Web.UI.WebControls.TextBox txtPhone;
        protected global::System.Web.UI.WebControls.TextBox txtAddress;
        protected global::System.Web.UI.WebControls.TextBox txtPassword;
        protected global::System.Web.UI.WebControls.TextBox txtConfirmPassword;
        protected global::System.Web.UI.WebControls.Button btnRegister;
        protected global::System.Web.UI.WebControls.LinkButton lnkLogin;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl divError;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl spnErrorMessage;
        protected string ErrorMessage { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                ErrorMessage = "Mật khẩu xác nhận không khớp.";
                divError.Style["display"] = "block";
                spnErrorMessage.InnerHtml = Server.HtmlEncode(ErrorMessage);
                return;
            }

            string error;
            var user = AuthService.Register(txtFullName.Text, txtEmail.Text, txtPhone.Text, txtAddress.Text, txtPassword.Text, out error);
            if (user != null)
            {
                Response.Redirect("~/Login.aspx");
            }
            else
            {
                ErrorMessage = error;
                divError.Style["display"] = "block";
                spnErrorMessage.InnerHtml = Server.HtmlEncode(error);
            }
        }

        protected void lnkLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Login.aspx");
        }
    }
}
