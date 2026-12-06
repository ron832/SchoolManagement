using SchoolManagementSystem.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SchoolManagementSystem
{
    public partial class _Default : Page
    {
        //protected void Page_Load(object sender, EventArgs e)
        //{
        //    lblMessage.Text = "Welcome Principal!";

        //}

        //protected void btnWelcome_Click(object sender, EventArgs e)
        //{
        //    lblMessage.Text = "Welcome Principal!";

        //    lblMessage.ForeColor =
        //        System.Drawing.Color.Green;
        //}


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindStudents();
            }
        }

        //private void BindStudents()
        //{
        //    try
        //    {
        //        StudentDAL dal = new StudentDAL();

        //        DataTable dt = dal.GetAllStudents();

        //        gvStudents.DataSource = dt;

        //        gvStudents.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        lblError.Text = "Error loading students: "
        //                        + ex.Message;
        //    }
        //}

        private void BindStudents()
        {
            try
            {
                StudentDAL dal = new StudentDAL();

                DataTable dt = dal.GetAllStudents();

                gvStudents.DataSource = dt;

                gvStudents.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error loading students: "
                                + ex.Message;
            }
        }

        private void LoadStudents()
        {
            string connectionString = ConfigurationManager
                .ConnectionStrings["SchoolDBConnection"]
                .ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students";

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvStudents.DataSource = dt;
                    gvStudents.DataBind();
                }
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            int studentId = Convert.ToInt32(btn.CommandArgument);

            string connectionString = ConfigurationManager
                .ConnectionStrings["SchoolDBConnection"]
                .ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Students WHERE StudentId = @StudentId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@StudentId", studentId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            // Refresh student records
            LoadStudents();
        }
    }
}