
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using SchoolManagementSystem.Helpers;

namespace SchoolManagementSystem.Account
{
    public partial class SetupAdmin : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CheckSetupStatus();
        }

        private void CheckSetupStatus()
        {
            string cs = ConfigurationManager
                .ConnectionStrings["SchoolDB"]
                .ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Users", con))
            {
                con.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count > 0)
                {
                    btnCreate.Enabled = false;
                    lblMessage.Text =
                        "Admin setup has already been completed.";
                }
            }
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                password.Length < 12 ||
                password != txtConfirmPassword.Text)
            {
                lblMessage.Text =
                    "Enter a username, matching passwords and a password of at least 12 characters.";
                return;
            }

            string hash;
            string salt;

            PasswordHasher.CreateHash(
                password, out hash, out salt);

            string cs = ConfigurationManager
                .ConnectionStrings["SchoolDB"]
                .ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlTransaction tx =
                    con.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        string check = @"
                            SELECT COUNT(*)
                            FROM dbo.Users WITH (UPDLOCK, HOLDLOCK)";

                        using (SqlCommand cmd =
                            new SqlCommand(check, con, tx))
                        {
                            if (Convert.ToInt32(
                                cmd.ExecuteScalar()) > 0)
                            {
                                throw new Exception(
                                    "Admin setup already completed.");
                            }
                        }

                        string insert = @"
                            INSERT INTO dbo.Users
                            (
                                Username,
                                PasswordHash,
                                PasswordSalt,
                                RoleId,
                                IsActive
                            )
                            SELECT
                                @Username,
                                @Hash,
                                @Salt,
                                RoleId,
                                1
                            FROM dbo.Roles
                            WHERE RoleName = 'Admin'";

                        using (SqlCommand cmd =
                            new SqlCommand(insert, con, tx))
                        {
                            cmd.Parameters.Add(
                                "@Username", SqlDbType.NVarChar, 100)
                                .Value = username;

                            cmd.Parameters.Add(
                                "@Hash", SqlDbType.NVarChar, 500)
                                .Value = hash;

                            cmd.Parameters.Add(
                                "@Salt", SqlDbType.NVarChar, 200)
                                .Value = salt;

                            if (cmd.ExecuteNonQuery() != 1)
                                throw new Exception(
                                    "Admin role was not found.");
                        }

                        tx.Commit();

                        btnCreate.Enabled = false;

                        lblMessage.CssClass =
                            "d-block mt-3 text-success";

                        lblMessage.Text =
                            "Admin account created successfully. Remove this setup page before deployment.";
                    }
                    catch (Exception)
                    {
                        tx.Rollback();

                        lblMessage.CssClass =
                            "d-block mt-3 text-danger";

                        lblMessage.Text =
                            "Unable to create Admin. Check the database and try again.";
                    }
                }
            }
        }
    }
}
