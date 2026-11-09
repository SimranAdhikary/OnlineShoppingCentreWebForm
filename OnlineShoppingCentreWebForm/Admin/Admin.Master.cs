
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using System;
using System.Web;

namespace OnlineShoppingCentreWebForm.Admin
{
    public partial class AdminMaster : System.Web.UI.MasterPage
    {
        public string AdminInitials { get; private set; }
        public string AdminFullName { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAdminInfo();
            }
        }

        private void LoadAdminInfo()
        {
            var userId = Context.User.Identity.GetUserId();

            if (string.IsNullOrEmpty(userId))
                return;

            var userManager = Context.GetOwinContext()
                .GetUserManager<ApplicationUserManager>();

            var user = userManager.FindById(userId);

            if (user == null)
                return;

            string firstName = user.FirstName ?? "";
            string lastName = user.LastName ?? "";

            AdminInitials =
                (firstName.Length > 0 ? firstName.Substring(0, 1) : "") +
                (lastName.Length > 0 ? lastName.Substring(0, 1) : "");

            AdminFullName = (firstName + " " + lastName).Trim();

            if (string.IsNullOrEmpty(AdminInitials))
                AdminInitials = "A";

            if (string.IsNullOrEmpty(AdminFullName))
                AdminFullName = "Administrator";
        }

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
