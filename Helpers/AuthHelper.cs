
using System;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace SchoolManagementSystem.Helpers
{
    public static class AuthHelper
    {
        public static string CurrentRole
        {
            get
            {
                if (!HttpContext.Current.Request.IsAuthenticated)
                    return null;

                var identity =
                    HttpContext.Current.User.Identity as FormsIdentity;

                return identity == null
                    ? null
                    : identity.Ticket.UserData;
            }
        }

        public static int CurrentUserId
        {
            get
            {
                int userId;

                if (HttpContext.Current.Session == null ||
                    HttpContext.Current.Session["UserId"] == null)
                    return 0;

                return int.TryParse(
                    HttpContext.Current.Session["UserId"].ToString(),
                    out userId) ? userId : 0;
            }
        }

        public static void RequireLogin(Page page)
        {
            if (!page.Request.IsAuthenticated)
            {
                FormsAuthentication.RedirectToLoginPage();

                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }


        public static bool RequireRoles(Page page, params string[] allowedRoles)
        {
            if (HttpContext.Current == null ||
                HttpContext.Current.User == null ||
                !HttpContext.Current.User.Identity.IsAuthenticated)
            {
                FormsAuthentication.RedirectToLoginPage();
                return false;
            }

            string currentRole = CurrentRole;

            if (string.IsNullOrEmpty(currentRole) ||
                !allowedRoles.Any(role =>
                    role.Equals(currentRole, StringComparison.OrdinalIgnoreCase)))
            {
                page.Response.Redirect(
                    VirtualPathUtility.ToAbsolute("~/AccessDenied.aspx"),
                    false
                );

                HttpContext.Current.ApplicationInstance.CompleteRequest();
                return false;
            }

            return true;
        }

        public static void SignOut()
        {
            FormsAuthentication.SignOut();

            if (HttpContext.Current.Session != null)
            {
                HttpContext.Current.Session.Clear();
                HttpContext.Current.Session.Abandon();
            }
        }
    }
}
