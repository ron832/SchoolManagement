
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using SchoolManagementSystem.Helpers;

namespace SchoolManagementSystem.Admin
{
    public partial class UserManagement : Page
    {
        private string CS
        {
            get
            {
                return ConfigurationManager
                    .ConnectionStrings["SchoolDB"]
                    .ConnectionString;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireRoles(this, "Admin"))
                return;

            if (!IsPostBack)
            {
                LoadRoles();
                LoadUsers();
            }
        }

        private void LoadRoles()
        {
            using (SqlConnection con = new SqlConnection(CS))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT RoleId, RoleName FROM Roles ORDER BY RoleName",
                con))
            {
                con.Open();

                ddlRole.DataSource = cmd.ExecuteReader();
                ddlRole.DataTextField = "RoleName";
                ddlRole.DataValueField = "RoleId";
                ddlRole.DataBind();
            }
        }

        private void LoadUsers()
        {
            using (SqlConnection con = new SqlConnection(CS))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT U.UserId,
                       U.Username,
                       R.RoleName,
                       U.IsActive,
                       U.CreatedDate
                FROM Users U
                INNER JOIN Roles R
                    ON U.RoleId = R.RoleId
                ORDER BY U.UserId DESC", con))
            {
                DataTable dt = new DataTable();

                using (SqlDataAdapter da =
                    new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                password.Length < 12)
            {
                ShowMessage(
                    "Enter username and a password of at least 12 characters.",
                    false);
                return;
            }

            string hash;
            string salt;

            PasswordHasher.CreateHash(
                password, out hash, out salt);

            using (SqlConnection con = new SqlConnection(CS))
            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO Users
                (
                    Username,
                    PasswordHash,
                    PasswordSalt,
                    RoleId,
                    IsActive
                )
                VALUES
                (
                    @Username,
                    @Hash,
                    @Salt,
                    @RoleId,
                    1
                )", con))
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

                cmd.Parameters.Add(
                    "@RoleId", SqlDbType.Int)
                    .Value = Convert.ToInt32(ddlRole.SelectedValue);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();

                    txtUsername.Text = "";
                    txtPassword.Text = "";

                    ShowMessage(
                        "User created successfully.", true);

                    LoadUsers();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2601 ||
                        ex.Number == 2627)
                    {
                        ShowMessage(
                            "Username already exists.", false);
                    }
                    else
                    {
                        ShowMessage(
                            "Unable to create user.", false);
                    }
                }
            }
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;

            lblMessage.CssClass = success
                ? "d-block mt-3 text-success"
                : "d-block mt-3 text-danger";
        }
    }
}
