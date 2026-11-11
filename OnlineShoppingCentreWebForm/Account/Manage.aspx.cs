using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Owin;
using OnlineShoppingCentreWebForm.Models;

namespace OnlineShoppingCentreWebForm.Account
{
    public partial class Manage : System.Web.UI.Page
    {
        protected string SuccessMessage
        {
            get;
            private set;
        }

        private bool HasPassword(ApplicationUserManager manager)
        {
            return manager.HasPassword(User.Identity.GetUserId());
        }

        public bool HasPhoneNumber { get; private set; }

        public bool TwoFactorEnabled { get; private set; }

        public bool TwoFactorBrowserRemembered { get; private set; }

        public int LoginsCount { get; set; }

        private ApplicationUserManager UserManager
        {
            get
            {
                return Context.GetOwinContext()
                              .GetUserManager<ApplicationUserManager>();
            }
        }

        private ApplicationUser GetCurrentUser()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return null;
            }

            string userId = User.Identity.GetUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }

            return UserManager.FindById(userId);
        }

        protected void Page_Load()
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect(
                    ResolveUrl("~/Default.aspx?showLogin=1"),
                    false
                );

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                BindProfile();
                SetProfileEditMode(false);
            }
        }

        private void BindProfile()
        {
            ApplicationUser user = GetCurrentUser();

            if (user == null)
            {
                Response.Redirect(
                    ResolveUrl("~/Default.aspx?showLogin=1"),
                    false
                );

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            // Read-only account information.
            lblProfileEmail.Text = Server.HtmlEncode(user.Email);

            var roles = UserManager.GetRoles(user.Id);

            lblProfileRole.Text = Server.HtmlEncode(
                roles.Count > 0
                    ? string.Join(", ", roles)
                    : "No role assigned"
            );

            // Editable personal information.
            txtProfileFirstName.Text = user.FirstName;
            txtProfileLastName.Text = user.LastName;
        }

        private void SetProfileEditMode(bool isEditing)
        {
            txtProfileFirstName.Enabled = isEditing;
            txtProfileLastName.Enabled = isEditing;

            pnlProfileActions.Visible = isEditing;

            // Hide the edit icon while editing.
            btnEditProfile.Visible = !isEditing;
        }

        protected void btnEditProfile_Click(object sender, EventArgs e)
        {
            lblProfileMessage.Visible = false;
            lblProfileError.Visible = false;

            SetProfileEditMode(true);
        }

        protected void btnCancelProfile_Click(object sender, EventArgs e)
        {
            BindProfile();

            lblProfileMessage.Visible = false;
            lblProfileError.Visible = false;

            SetProfileEditMode(false);
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            Page.Validate("ProfileDetails");

            if (!rfvProfileFirstName.IsValid ||
                !revProfileFirstName.IsValid ||
                !rfvProfileLastName.IsValid ||
                !revProfileLastName.IsValid)
            {
                SetProfileEditMode(true);
                return;
            }

            ApplicationUser user = GetCurrentUser();

            if (user == null)
            {
                return;
            }

            user.FirstName = txtProfileFirstName.Text.Trim();
            user.LastName = txtProfileLastName.Text.Trim();
            user.UpdatedAt = DateTime.UtcNow;

            IdentityResult result = UserManager.Update(user);

            if (result.Succeeded)
            {
                BindProfile();

                lblProfileMessage.Text =
                    "Your personal details have been updated successfully.";

                lblProfileMessage.Visible = true;
                lblProfileError.Visible = false;

                SetProfileEditMode(false);
            }
            else
            {
                lblProfileError.Text = Server.HtmlEncode(
                    string.Join(" ", result.Errors)
                );

                lblProfileError.Visible = true;
                lblProfileMessage.Visible = false;

                SetProfileEditMode(true);
            }
        }

        protected void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            Page.Validate("PasswordUpdate");

            if (!rfvCurrentPassword.IsValid ||
                !rfvNewPassword.IsValid ||
                !revNewPassword.IsValid ||
                !rfvConfirmPassword.IsValid ||
                !cvConfirmPassword.IsValid)
            {
                return;
            }

            ApplicationUser user = GetCurrentUser();

            if (user == null)
            {
                return;
            }

            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;

            // ChangePassword verifies the current password and
            // applies the configured ASP.NET Identity password policy.
            IdentityResult result = UserManager.ChangePassword(
                user.Id,
                currentPassword,
                newPassword
            );

            if (result.Succeeded)
            {
                // Clear all password fields after successful update.
                txtCurrentPassword.Text = string.Empty;
                txtNewPassword.Text = string.Empty;
                txtConfirmPassword.Text = string.Empty;

                lblPasswordMessage.Text =
                    "Your password has been updated successfully.";

                lblPasswordMessage.Visible = true;
                lblPasswordError.Visible = false;
            }
            else
            {
                lblPasswordError.Text = Server.HtmlEncode(
                    string.Join(" ", result.Errors)
                );

                lblPasswordError.Visible = true;
                lblPasswordMessage.Visible = false;
            }
        }


        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        // Remove phonenumber from user
        protected void RemovePhone_Click(object sender, EventArgs e)
        {
            var manager = Context.GetOwinContext().GetUserManager<ApplicationUserManager>();
            var signInManager = Context.GetOwinContext().Get<ApplicationSignInManager>();
            var result = manager.SetPhoneNumber(User.Identity.GetUserId(), null);
            if (!result.Succeeded)
            {
                return;
            }
            var user = manager.FindById(User.Identity.GetUserId());
            if (user != null)
            {
                signInManager.SignIn(user, isPersistent: false, rememberBrowser: false);
                Response.Redirect("/Account/Manage?m=RemovePhoneNumberSuccess");
            }
        }

        // DisableTwoFactorAuthentication
        protected void TwoFactorDisable_Click(object sender, EventArgs e)
        {
            var manager = Context.GetOwinContext().GetUserManager<ApplicationUserManager>();
            manager.SetTwoFactorEnabled(User.Identity.GetUserId(), false);

            Response.Redirect("/Account/Manage");
        }

        //EnableTwoFactorAuthentication 
        protected void TwoFactorEnable_Click(object sender, EventArgs e)
        {
            var manager = Context.GetOwinContext().GetUserManager<ApplicationUserManager>();
            manager.SetTwoFactorEnabled(User.Identity.GetUserId(), true);

            Response.Redirect("/Account/Manage");
        }
    }
}