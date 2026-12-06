using SchoolManagementSystem.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace SchoolManagementSystem
{
    public partial class StudentAdd : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && StudentId > 0)
            {
                LoadStudent();
                btnSave.Text = "Update Student";
            }
        }

        private int StudentId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id)
                    ? id : 0;
            }
        }

        private void LoadStudent()
        {
            StudentDAL dal = new StudentDAL();

            DataTable dt = dal.GetStudentById(StudentId);

            if (dt.Rows.Count == 0)
            {
                lblMessage.Text = "Student record not found.";
                btnSave.Enabled = false;
                return;
            }

            DataRow row = dt.Rows[0];

            txtAdmissionNo.Text = row["AdmissionNo"].ToString();
            txtStudentName.Text = row["StudentName"].ToString();
            ddlClass.SelectedValue = row["Class"].ToString();
            ddlDivision.SelectedValue = row["Division"].ToString();

            if (row["DateOfBirth"] != DBNull.Value)
            {
                txtDOB.Text = Convert.ToDateTime(row["DateOfBirth"])
                    .ToString("yyyy-MM-dd");
            }

            txtParentName.Text = row["ParentName"].ToString();
            txtContactNo.Text = row["ContactNo"].ToString();
            txtAddress.Text = row["Address"].ToString();
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            // Step 1: Validate required fields

            if (string.IsNullOrWhiteSpace(txtAdmissionNo.Text) ||
                string.IsNullOrWhiteSpace(txtStudentName.Text) ||
                string.IsNullOrWhiteSpace(ddlClass.SelectedValue) ||
                string.IsNullOrWhiteSpace(ddlDivision.SelectedValue) ||
                string.IsNullOrWhiteSpace(txtDOB.Text))
            {
                lblMessage.Text = "Please fill all required fields.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // Step 2: Validate date of birth

            DateTime dob;

            if (!DateTime.TryParse(txtDOB.Text, out dob))
            {
                lblMessage.Text = "Invalid date of birth.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (dob.Date >= DateTime.Today)
            {
                lblMessage.Text = "Date of birth must be in the past.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                // Step 3: Create DAL object

                StudentDAL dal = new StudentDAL();

                bool result;

                // Step 4: Check Insert or Update

                if (StudentId > 0)
                {
                    // UPDATE existing student

                    result = dal.UpdateStudent(
                        StudentId,
                        txtAdmissionNo.Text.Trim(),
                        txtStudentName.Text.Trim(),
                        ddlClass.SelectedValue,
                        ddlDivision.SelectedValue,
                        dob,
                        txtParentName.Text.Trim(),
                        txtContactNo.Text.Trim(),
                        txtAddress.Text.Trim()
                    );
                }
                else
                {
                    // INSERT new student

                    result = dal.InsertStudent(
                        txtAdmissionNo.Text.Trim(),
                        txtStudentName.Text.Trim(),
                        ddlClass.SelectedValue,
                        ddlDivision.SelectedValue,
                        dob,
                        txtParentName.Text.Trim(),
                        txtContactNo.Text.Trim(),
                        txtAddress.Text.Trim()
                    );
                }

                // Step 5: Display result

                if (result)
                {
                    // Redirect to student list after success

                    Response.Redirect("~/Default.aspx");
                }
                else
                {
                    lblMessage.Text =
                        "Unable to save student details. Record may not exist.";

                    lblMessage.ForeColor =
                        System.Drawing.Color.Red;
                }
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                // Step 6: Handle SQL errors

                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    lblMessage.Text =
                        "Admission number already exists.";
                }
                else
                {
                    lblMessage.Text =
                        "Database error occurred.";
                }

                lblMessage.ForeColor = System.Drawing.Color.Red;

                // Log exception securely during development.
            }
            catch (Exception)
            {
                // Step 7: Handle unexpected errors

                lblMessage.Text =
                    "Something went wrong. Please try again.";

                lblMessage.ForeColor =
                    System.Drawing.Color.Red;
            }
        }


    }
}