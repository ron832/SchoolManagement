
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using SchoolManagementSystem.Helpers;

namespace SchoolManagementSystem.Account
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Request.IsAuthenticated)
            {
                RedirectByRole(AuthHelper.CurrentRole);
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text =
                    "Please enter username and password.";
                return;
            }

            string cs = ConfigurationManager
                .ConnectionStrings["SchoolDB"]
                .ConnectionString;

            try
            {
                using (SqlConnection con =
                    new SqlConnection(cs))
                {
                    string query = @"
                        SELECT U.UserId,
                               U.Username,
                               U.PasswordHash,
                               U.PasswordSalt,
                               R.RoleName
                        FROM Users U
                        INNER JOIN Roles R
                            ON U.RoleId = R.RoleId
                        WHERE U.Username = @Username
                          AND U.IsActive = 1";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@Username", username);

                        con.Open();

                        using (SqlDataReader dr =
                            cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                lblMessage.Text =
                                    "Invalid username or password.";
                                return;
                            }

                            string storedHash =
                                dr["PasswordHash"].ToString();

                            string storedSalt =
                                dr["PasswordSalt"].ToString();

                            if (!PasswordHasher.Verify(
                                password,
                                storedHash,
                                storedSalt))
                            {
                                lblMessage.Text =
                                    "Invalid username or password.";
                                return;
                            }

                            int userId =
                                Convert.ToInt32(dr["UserId"]);

                            string role =
                                dr["RoleName"].ToString();

                            string dbUsername =
                                dr["Username"].ToString();

                            CreateAuthenticationTicket(
                                dbUsername,
                                role,
                                userId);
                        }
                    }
                }
            }
            catch (Exception)
            {
                lblMessage.Text =
                    "Unable to process login. Please try again.";
            }
        }

        private void CreateAuthenticationTicket(
            string username,
            string role,
            int userId)
        {
            FormsAuthenticationTicket ticket =
                new FormsAuthenticationTicket(
                    1,
                    username,
                    DateTime.Now,
                    DateTime.Now.AddMinutes(30),
                    false,
                    role,
                    FormsAuthentication.FormsCookiePath);

            string encryptedTicket =
                FormsAuthentication.Encrypt(ticket);

            HttpCookie cookie =
                new HttpCookie(
                    FormsAuthentication.FormsCookieName,
                    encryptedTicket);

            cookie.HttpOnly = true;
            cookie.Secure = Request.IsSecureConnection;
            cookie.Path = FormsAuthentication.FormsCookiePath;

            Response.Cookies.Add(cookie);

            Session["UserId"] = userId;
            Session["Username"] = username;
            Session["Role"] = role;

            RedirectByRole(role);
        }

        private void RedirectByRole(string role)
        {
            switch (role)
            {
                case "Admin":
                    Response.Redirect(
                        "~/Admin/UserManagement.aspx", false);
                    break;

                case "Principal":
                    Response.Redirect(
                        "~/Dashboard/PrincipalDashboard.aspx", false);
                    break;

                case "Teacher":
                    Response.Redirect(
                        "~/Dashboard/TeacherDashboard.aspx", false);
                    break;

                case "Accountant":
                    Response.Redirect(
                        "~/Dashboard/AccountantDashboard.aspx", false);
                    break;

                case "Student":
                    Response.Redirect(
                        "~/Dashboard/StudentDashboard.aspx", false);
                    break;

                default:
                    AuthHelper.SignOut();
                    Response.Redirect(
                        "~/Account/Login.aspx", false);
                    break;
            }

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
