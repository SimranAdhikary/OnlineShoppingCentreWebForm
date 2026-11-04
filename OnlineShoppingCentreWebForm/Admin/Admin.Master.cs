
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
    }
}
