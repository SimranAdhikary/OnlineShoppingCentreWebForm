
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using OnlineShoppingCentreWebForm.Data;
using OnlineShoppingCentreWebForm.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineShoppingCentreWebForm.Admin
{
    public partial class Users : Page
    {
        private ApplicationUserManager UserManager
        {
            get
            {
                return Context.GetOwinContext()
                    .GetUserManager<ApplicationUserManager>();
            }
        }

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                await BindRolesAsync();
                await BindUsersAsync();
            }
        }

        private async Task BindRolesAsync()
        {
            using (var db = new ApplicationDbContext())
            {
                var roles = await db.Roles
                    .OrderBy(r => r.Name)
                    .ToListAsync();

                ddlRole.DataSource = roles;
                ddlRole.DataTextField = "Name";
                ddlRole.DataValueField = "Name";
                ddlRole.DataBind();
            }

            ddlRole.Items.Insert(0, new ListItem("-- Select Role --", ""));
        }

        private async Task BindUsersAsync()
        {
            string search = txtSearch.Text.Trim();

            var query = UserManager.Users;

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u =>
                    u.Email.Contains(search) ||
                    u.FirstName.Contains(search) ||
                    u.LastName.Contains(search));
            }

            var users = await query
                .OrderBy(u => u.Email)
                .ToListAsync();
            
            var userList = new List<UserListItem>();

            foreach (var user in users)
            {
                var roles = await UserManager.GetRolesAsync(user.Id);

                bool isSuperAdmin = string.Equals(
                    user.Email,
                    "admin@admin.com",
                    StringComparison.OrdinalIgnoreCase);

                userList.Add(new UserListItem
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Role = isSuperAdmin
                        ? "SuperAdmin"
                        : (roles.FirstOrDefault() ?? "No role"),
                    IsSuperAdmin = isSuperAdmin
                });
            }

            gvUsers.DataSource = userList;
            gvUsers.DataBind();
        }

        protected async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            await BindUsersAsync();
        }

        protected void btnCreateUser_Click(object sender, EventArgs e)
        {
            hfUserId.Value = string.Empty;

            txtEmail.Text = string.Empty;
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtTemporaryPassword.Text = string.Empty;

            txtEmail.Enabled = true;
            pnlPassword.Visible = true;

            SetPasswordValidation(true);

            ddlRole.ClearSelection();

            ListItem userRole = ddlRole.Items.FindByValue("User");

            if (userRole != null)
            {
                userRole.Selected = true;
            }

            litModalTitle.Text = "Create User";
            btnSaveUser.Text = "Create User";
            lblModalError.Text = string.Empty;

            ShowModal();
        }

        protected async void btnSaveUser_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowModal();
                return;
            }

            string email = txtEmail.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string selectedRole = ddlRole.SelectedValue;

            if (string.IsNullOrWhiteSpace(selectedRole))
            {
                lblModalError.Text = "Please select a role.";
                ShowModal();
                return;
            }

            if (string.IsNullOrEmpty(hfUserId.Value))
            {
                await CreateUserAsync(
                    email, firstName, lastName, selectedRole);
            }
            else
            {
                await UpdateUserAsync(
                    hfUserId.Value, firstName, lastName, selectedRole);
            }
        }

        private async Task CreateUserAsync(
            string email,
            string firstName,
            string lastName,
            string selectedRole)
        {
            // Confirm that the selected role still exists.
            if (!await RoleExistsAsync(selectedRole))
            {
                lblModalError.Text = "The selected role does not exist.";
                ShowModal();
                return;
            }

            var existingUser = await UserManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                lblModalError.Text = "A user with this email address already exists.";
                ShowModal();
                return;
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            string password = txtTemporaryPassword.Text;

            IdentityResult result =
                await UserManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                lblModalError.Text = string.Join(" ", result.Errors);
                ShowModal();
                return;
            }

            IdentityResult roleResult =
                await UserManager.AddToRoleAsync(user.Id, selectedRole);

            if (!roleResult.Succeeded)
            {
                // Remove the newly created account if role assignment fails.
                await UserManager.DeleteAsync(user);

                lblModalError.Text =
                    "User could not be assigned the selected role: " +
                    string.Join(" ", roleResult.Errors);

                ShowModal();
                return;
            }

            await BindUsersAsync();

            ShowSuccessMessage("User created successfully.");
        }

        private async Task UpdateUserAsync(
            string userId,
            string firstName,
            string lastName,
            string selectedRole)
        {
            if (!await RoleExistsAsync(selectedRole))
            {
                lblModalError.Text = "The selected role does not exist.";
                ShowModal();
                return;
            }

            var user = await UserManager.FindByIdAsync(userId);

            if (user == null)
            {
                lblModalError.Text = "User not found.";
                ShowModal();
                return;
            }

            // Email and username are deliberately not changed.
            user.FirstName = firstName;
            user.LastName = lastName;
            user.UpdatedAt = DateTime.UtcNow;

            IdentityResult updateResult =
                await UserManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                lblModalError.Text = string.Join(" ", updateResult.Errors);
                ShowModal();
                return;
            }

            // This page maintains one selected role per user.
            var existingRoles = await UserManager.GetRolesAsync(user.Id);

            if (existingRoles.Count > 0)
            {
                IdentityResult removeResult =
                    await UserManager.RemoveFromRolesAsync(
                        user.Id, existingRoles.ToArray());

                if (!removeResult.Succeeded)
                {
                    lblModalError.Text =
                        string.Join(" ", removeResult.Errors);
                    ShowModal();
                    return;
                }
            }

            IdentityResult addResult =
                await UserManager.AddToRoleAsync(user.Id, selectedRole);

            if (!addResult.Succeeded)
            {
                lblModalError.Text =
                    string.Join(" ", addResult.Errors);
                ShowModal();
                return;
            }

            await BindUsersAsync();

            ShowSuccessMessage("User updated successfully.");
        }

        protected async void gvUsers_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            string userId = Convert.ToString(e.CommandArgument);

            if (e.CommandName == "EditUser")
            {
                var user = await UserManager.FindByIdAsync(userId);

                if (user == null)
                {
                    ShowErrorMessage("User not found.");
                    return;
                }

                hfUserId.Value = user.Id;

                txtEmail.Text = user.Email;
                txtEmail.Enabled = false;

                txtFirstName.Text = user.FirstName;
                txtLastName.Text = user.LastName;

                txtTemporaryPassword.Text = string.Empty;
                pnlPassword.Visible = false;

                SetPasswordValidation(false);

                var roles = await UserManager.GetRolesAsync(user.Id);

                ddlRole.ClearSelection();

                if (roles.Count > 0)
                {
                    ListItem roleItem =
                        ddlRole.Items.FindByValue(roles[0]);

                    if (roleItem != null)
                    {
                        roleItem.Selected = true;
                    }
                }

                litModalTitle.Text = "Edit User";
                btnSaveUser.Text = "Update User";
                lblModalError.Text = string.Empty;

                ShowModal();
            }
            else if (e.CommandName == "DeleteUser")
            {
                string currentUserId = User.Identity.GetUserId();

                // Prevent the currently signed-in administrator
                // from deleting their own account.
                if (userId == currentUserId)
                {
                    ShowErrorMessage(
                        "You cannot delete your own account.");
                    return;
                }

                var user = await UserManager.FindByIdAsync(userId);

                if (user == null)
                {
                    ShowErrorMessage("User not found.");
                    return;
                }

                IdentityResult result =
                    await UserManager.DeleteAsync(user);

                if (result.Succeeded)
                {
                    await BindUsersAsync();
                    ShowSuccessMessage("User deleted successfully.");
                }
                else
                {
                    ShowErrorMessage(string.Join(" ", result.Errors));
                }
            }
        }

        private async Task<bool> RoleExistsAsync(string roleName)
        {
            using (var db = new ApplicationDbContext())
            {
                return await db.Roles.AnyAsync(
                    r => r.Name == roleName);
            }
        }

        private void SetPasswordValidation(bool enabled)
        {
            rfvPassword.Enabled = enabled;
        }

        private void ShowModal()
        {
            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "ShowUserModal",
                "showUserModal();",
                true
            );
        }

        private void ShowSuccessMessage(string message)
        {
            lblMessage.Text = message;
            lblMessage.CssClass =
                "alert alert-success d-block mb-3";
        }

        private void ShowErrorMessage(string message)
        {
            lblMessage.Text = message;
            lblMessage.CssClass =
                "alert alert-danger d-block mb-3";
        }

        public class UserListItem
        {
            public string Id { get; set; }
            public string Email { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Role { get; set; }

            public bool IsSuperAdmin { get; set; } = false;
        }
    }
}
