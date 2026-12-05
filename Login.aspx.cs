using System;
using System.Web.UI;
using NovaShop.Services;

namespace NovaShop
{
    public partial class Login : Page
    {
        // Control field declarations (no .designer.cs files)
        protected global::System.Web.UI.WebControls.TextBox txtEmail;
        protected global::System.Web.UI.WebControls.TextBox txtPassword;
        protected global::System.Web.UI.WebControls.Button btnLogin;
        protected global::System.Web.UI.WebControls.LinkButton lnkRegister;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl divError;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl spnErrorMessage;
        protected string ErrorMessage { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string error;
            var user = AuthService.Login(txtEmail.Text, txtPassword.Text, out error);
            if (user != null)
            {
                string redirectUrl = Request.QueryString["returnUrl"];
                if (string.IsNullOrEmpty(redirectUrl))
                {
                    if (AuthService.IsAdmin())
                    {
                        redirectUrl = "~/Admin/Default.aspx";
                    }
                    else
                    {
                        redirectUrl = "~/Default.aspx";
                    }
                }
                Response.Redirect(redirectUrl);
            }
            else
            {
                ErrorMessage = error;
                divError.Style["display"] = "block";
                spnErrorMessage.InnerHtml = Server.HtmlEncode(error);
            }
        }

        protected void lnkRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Register.aspx");
        }
    }
}
