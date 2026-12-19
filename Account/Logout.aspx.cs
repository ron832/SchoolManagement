using System;
using System.Web.UI;
using SchoolManagementSystem.Helpers;

namespace SchoolManagementSystem.Account
{
    public partial class Logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.SignOut();

            Response.Redirect(
                "~/Account/Login.aspx", false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}