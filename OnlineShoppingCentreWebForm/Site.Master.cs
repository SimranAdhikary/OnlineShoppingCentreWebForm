
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Threading.Tasks;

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
            }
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
