
using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using OnlineShoppingCentreWebForm.Models;

namespace OnlineShoppingCentreWebForm
{
    public partial class SiteMaster : MasterPage
    {
        private const string AntiXsrfTokenKey = "__AntiXsrfToken";
        private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

        private string _antiXsrfTokenValue;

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
        }

        // Display the user's first name in the navigation bar.
        public string CurrentUserDisplayName
        {
            get
            {
                if (Context.User == null ||
                    Context.User.Identity == null ||
                    !Context.User.Identity.IsAuthenticated)
                {
                    return "Account";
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
                        return user.FirstName;
                    }
                }
                catch
                {
                    // Fall back to the username if the user lookup fails.
                }

                return Context.User.Identity.GetUserName();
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
