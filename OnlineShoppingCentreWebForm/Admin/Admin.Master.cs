
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using System;
using System.Web;

namespace OnlineShoppingCentreWebForm.Admin
{
    public partial class AdminMaster : System.Web.UI.MasterPage
    {
        protected void LogoutButton_Click(object sender, EventArgs e)
        {
            Context.GetOwinContext().Authentication.SignOut(
                DefaultAuthenticationTypes.ApplicationCookie
            );

            Session.Clear();
            Session.Abandon();

            Response.Redirect(
                ResolveUrl("~/Account/Login.aspx"),
                false
            );

            Context.ApplicationInstance.CompleteRequest();
        }

        protected string GetActiveClass(string pageName)
        {
            string currentPage = System.IO.Path.GetFileName(
                Request.Url.AbsolutePath
            );

            if (string.IsNullOrEmpty(currentPage))
            {
                currentPage = "Default.aspx";
            }

            return string.Equals(
                currentPage,
                pageName,
                StringComparison.OrdinalIgnoreCase
            )
                ? "admin-nav-link active"
                : "admin-nav-link";
        }
    }
}
