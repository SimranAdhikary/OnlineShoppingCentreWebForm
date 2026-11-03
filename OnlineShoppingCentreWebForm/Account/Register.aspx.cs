
using System;
using System.Linq;
using System.Web;
using System.Web.UI;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using OnlineShoppingCentreWebForm.Models;

namespace OnlineShoppingCentreWebForm.Account
{
    public partial class Register : Page
    {
        protected void CreateUser_Click(object sender, EventArgs e)
        {
            // Stop if any validation fails.
            if (!Page.IsValid)
                return;

            var manager = Context.GetOwinContext()
                .GetUserManager<ApplicationUserManager>();

            var signInManager = Context.GetOwinContext()
                .Get<ApplicationSignInManager>();

            // Create the new application user.
            var user = new ApplicationUser
            {
                UserName = Email.Text.Trim(),
                Email = Email.Text.Trim(),

                FirstName = FirstName.Text.Trim(),
                LastName = LastName.Text.Trim()
            };

            // Create user and securely hash the password
            // using ASP.NET Identity.
            IdentityResult result = manager.Create(user, Password.Text);

            if (result.Succeeded)
            {
                // Sign in the newly registered user.
                signInManager.SignIn(
                    user,
                    isPersistent: false,
                    rememberBrowser: false
                );

                // Redirect to the requested page or default page.
                IdentityHelper.RedirectToReturnUrl(
                    Request.QueryString["ReturnUrl"],
                    Response
                );
            }
            else
            {
                // Display Identity registration errors.
                ErrorMessage.Text = Server.HtmlEncode(
                    string.Join(" ", result.Errors)
                );
            }
        }
    }
}
