
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using OnlineShoppingCentreWebForm.Account;
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace OnlineShoppingCentreWebForm
{
    public partial class SiteMaster : MasterPage
    {
        private const string AntiXsrfTokenKey = "__AntiXsrfToken";
        private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

        private string _antiXsrfTokenValue;
        private string _currentUserDisplayName;
        private bool _userDisplayNameLoaded = false;

        public IRepository<Category> CategoryRepository { get; set; }
        public ICartRepository CartRepository { get; set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            // Protect the page against XSRF attacks.
            var requestCookie = Request.Cookies[AntiXsrfTokenKey];

            Guid requestCookieGuidValue;

            if (requestCookie != null &&
                Guid.TryParse(requestCookie.Value, out requestCookieGuidValue))
            {
                _antiXsrfTokenValue = requestCookie.Value;
                Page.ViewStateUserKey = _antiXsrfTokenValue;
            }
            else
            {
                _antiXsrfTokenValue = Guid.NewGuid().ToString("N");

                Page.ViewStateUserKey = _antiXsrfTokenValue;

                var responseCookie = new HttpCookie(AntiXsrfTokenKey)
                {
                    HttpOnly = true,
                    Value = _antiXsrfTokenValue
                };

                if (FormsAuthentication.RequireSSL && Request.IsSecureConnection)
                {
                    responseCookie.Secure = true;
                }

                Response.Cookies.Set(responseCookie);
            }

            Page.PreLoad += master_Page_PreLoad;
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!Context.User.Identity.IsAuthenticated &&
                Request.QueryString["showLogin"] == "1")
            {
                string script =
                    "window.addEventListener('load', function () {" +
                    "    var modalElement = document.getElementById('guestAccountModal');" +
                    "    if (!modalElement) return;" +
                    "    if (typeof bootstrap === 'undefined') return;" +
                    "    var modal = bootstrap.Modal.getOrCreateInstance(modalElement);" +
                    "    modal.show();" +
                    "    var loginTab = document.getElementById('login-tab');" +
                    "    if (loginTab) {" +
                    "        bootstrap.Tab.getOrCreateInstance(loginTab).show();" +
                    "    }" +
                    "});";

                ScriptManager.RegisterStartupScript(
                    Page,
                    Page.GetType(),
                    "OpenGuestLoginModal",
                    script,
                    true
                );
            }
        }

        protected void master_Page_PreLoad(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState[AntiXsrfTokenKey] = Page.ViewStateUserKey;

                ViewState[AntiXsrfUserNameKey] =
                    Context.User.Identity.Name ?? String.Empty;
            }
            else
            {
                if ((string)ViewState[AntiXsrfTokenKey] != _antiXsrfTokenValue ||
                    (string)ViewState[AntiXsrfUserNameKey] !=
                    (Context.User.Identity.Name ?? String.Empty))
                {
                    throw new InvalidOperationException(
                        "Validation of Anti-XSRF token failed.");
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCategories();

                // Keep the current search term in the navigation search field.
                string search = Request.QueryString["search"];

                if (!String.IsNullOrWhiteSpace(search))
                {
                    txtProductSearch.Text = search;
                }
            }
            RefreshCartCount();
        }

        private void BindCategories()
        {
            if (CategoryRepository == null)
            {
                throw new InvalidOperationException(
                    "CategoryRepository has not been injected into SiteMaster.");
            }

            var categories = CategoryRepository.GetAll()
                .OrderBy(c => c.Name)
                .ToList();

            rptCategories.DataSource = categories;
            rptCategories.DataBind();

            phNoCategories.Visible = categories.Count == 0;
        }

        // Display the user's first name in the navigation bar.
        public string CurrentUserDisplayName
        {
            get
            {
                if (_userDisplayNameLoaded)
                    return _currentUserDisplayName;

                _userDisplayNameLoaded = true;
                _currentUserDisplayName = "Account";

                if (Context.User == null ||
                    Context.User.Identity == null ||
                    !Context.User.Identity.IsAuthenticated)
                {
                    return _currentUserDisplayName;
                }

                try
                {
                    var userManager = Context.GetOwinContext()
                        .GetUserManager<ApplicationUserManager>();

                    var userId = Context.User.Identity.GetUserId();

                    var user = userManager.FindById(userId);

                    if (user != null &&
                        !String.IsNullOrWhiteSpace(user.FirstName))
                    {
                        _currentUserDisplayName = user.FirstName;
                    }
                    else
                    {
                        _currentUserDisplayName =
                            Context.User.Identity.GetUserName();
                    }
                }
                catch
                {
                    _currentUserDisplayName =
                        Context.User.Identity.GetUserName();
                }

                return _currentUserDisplayName;
            }
        }

        public void RefreshCartCount()
        {
            lblCartCount.Visible = false;
            lblCartCount.Text = String.Empty;

            // Do not display a cart count for anonymous users.
            if (Context.User == null ||
                !Context.User.Identity.IsAuthenticated)
            {
                return;
            }

            if (CartRepository == null)
            {
                throw new InvalidOperationException(
                    "CartRepository has not been injected into Site.Master."
                );
            }

            string userId = Context.User.Identity.GetUserId();

            if (String.IsNullOrWhiteSpace(userId))
                return;

            int cartCount = CartRepository.GetCartItemCount(userId);

            if (cartCount > 0)
            {
                lblCartCount.Text = cartCount > 99
                    ? "99+"
                    : cartCount.ToString();

                lblCartCount.Visible = true;
            }
        }

        protected void ModalLogin_Click(object sender, EventArgs e)
        {
            // Run validation for the login form only.
            Page.Validate("LoginModal");

            if (!rfvLoginEmail.IsValid ||
                !revLoginEmail.IsValid ||
                !rfvLoginPassword.IsValid)
            {
                ShowGuestAccountModal("login");
                return;
            }

            string email = txtModalLoginEmail.Text.Trim();
            string password = txtModalLoginPassword.Text;

            // Get the existing ASP.NET Identity managers from OWIN.
            ApplicationUserManager userManager =
                Context.GetOwinContext()
                       .GetUserManager<ApplicationUserManager>();

            ApplicationSignInManager signInManager =
                Context.GetOwinContext()
                       .Get<ApplicationSignInManager>();

            // Find the account using its email address.
            ApplicationUser user = userManager.FindByEmail(email);

            // Use a generic message so we do not reveal whether
            // an email address is registered.
            if (user == null || !userManager.CheckPassword(user, password))
            {
                lblLoginError.Text = "Invalid email address or password.";
                lblLoginError.Visible = true;

                ShowGuestAccountModal("login");
                return;
            }

            // Sign in using the existing ASP.NET Identity configuration.
            signInManager.SignIn(user, false, false);

            // Reload the current page so LoginView displays the
            // authenticated user's account menu.
            string returnUrl = Request.Url.GetLeftPart(UriPartial.Path);
            Response.Redirect(returnUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }


        private void ShowGuestAccountModal(string activeTab)
        {
            string script =
                "var modalElement = document.getElementById('guestAccountModal');" +
                "var modal = bootstrap.Modal.getOrCreateInstance(modalElement);" +
                "modal.show();" +
                "var tabElement = document.getElementById('" + activeTab + "-tab');" +
                "if (tabElement) {" +
                "   bootstrap.Tab.getOrCreateInstance(tabElement).show();" +
                "}";

            ScriptManager.RegisterStartupScript(
                Page,
                Page.GetType(),
                "ShowGuestAccountModal",
                script,
                true
            );
        }



        protected void ModalRegister_Click(object sender, EventArgs e)
        {
            // Validate only the registration form.
            Page.Validate("RegisterModal");

            if (!rfvRegisterFirstName.IsValid ||
                !rfvRegisterLastName.IsValid ||
                !rfvRegisterEmail.IsValid ||
                !revRegisterEmail.IsValid ||
                !rfvRegisterPassword.IsValid ||
                !revRegisterPassword.IsValid ||
                !rfvRegisterConfirmPassword.IsValid ||
                !cvRegisterConfirmPassword.IsValid)
            {
                ShowGuestAccountModal("register");
                return;
            }

            string firstName = txtRegisterFirstName.Text.Trim();
            string lastName = txtRegisterLastName.Text.Trim();
            string email = txtRegisterEmail.Text.Trim();
            string password = txtRegisterPassword.Text;

            // Get the existing ASP.NET Identity managers.
            ApplicationUserManager userManager =
                Context.GetOwinContext()
                       .GetUserManager<ApplicationUserManager>();

            ApplicationSignInManager signInManager =
                Context.GetOwinContext()
                       .Get<ApplicationSignInManager>();

            // Create the new user.
            ApplicationUser user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // ASP.NET Identity validates the password and creates the account.
            IdentityResult result = userManager.Create(user, password);

            if (result.Succeeded)
            {
                // Assign the default User role.
                IdentityResult roleResult = userManager.AddToRole(user.Id, "User");

                if (roleResult.Succeeded)
                {
                    // Sign in the newly registered user.
                    signInManager.SignIn(user, false, false);

                    // Reload the current page to update the navigation bar.
                    Response.Redirect(Request.RawUrl, false);
                    Context.ApplicationInstance.CompleteRequest();

                    return;
                } else
                {
                    // Remove the newly created account if role assignment fails.
                    userManager.Delete(user);
                    lblRegisterError.Text = Server.HtmlEncode(
                        string.Join(" ", roleResult.Errors)
                    );

                    lblRegisterError.Visible = true;

                    ShowGuestAccountModal("register");
                    return;
                }
            }

            // Display Identity errors, such as an existing email
            // address or a password that does not meet Identity policy.
            lblRegisterError.Text = Server.HtmlEncode(
                string.Join(" ", result.Errors)
            );

            lblRegisterError.Visible = true;

            ShowGuestAccountModal("register");
        }



        // Log out the current user using ASP.NET Identity and OWIN.
        protected void Logout_Click(object sender, EventArgs e)
        {
            Context.GetOwinContext().Authentication.SignOut(
                DefaultAuthenticationTypes.ApplicationCookie);

            Session.Clear();
            Session.Abandon();

            Response.Redirect(ResolveUrl("~/Default.aspx"), false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
