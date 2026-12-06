
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Globalization;

namespace SchoolManagementSystem
{
    public partial class PrincipalDashboard : System.Web.UI.Page
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["SchoolDBConnection"].ConnectionString;

        public string FeeChartLabelsJson { get; set; }
        public string FeeChartValuesJson { get; set; }

        public string SalaryChartLabelsJson { get; set; }
        public string SalaryChartValuesJson { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblDate.Text = DateTime.Now.ToString("dd MMMM yyyy");

                LoadDashboard();
                LoadRecentPayments();
                LoadCharts();
            }
        }

        private void LoadDashboard()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Total Active Students
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Students WHERE IsActive = 1", con))
                    {
                        lblTotalStudents.Text =
                            Convert.ToString(cmd.ExecuteScalar());
                    }

                    // Total Active Staff
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Staff WHERE IsActive = 1", con))
                    {
                        lblTotalStaff.Text =
                            Convert.ToString(cmd.ExecuteScalar());
                    }

                    // Total Fees Collected
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT ISNULL(SUM(Amount), 0) FROM FeePayments", con))
                    {
                        decimal collected =
                            Convert.ToDecimal(cmd.ExecuteScalar());

                        lblFeesCollected.Text =
                            "₹" + collected.ToString("N2", CultureInfo.GetCultureInfo("en-IN"));
                    }

                    // Pending Fees
                    string pendingQuery = @"
                        SELECT ISNULL(SUM(Balance), 0)
                        FROM
                        (
                            SELECT
                                A.StudentFeeId,
                                CASE
                                    WHEN A.TotalFees - ISNULL(P.PaidAmount, 0) > 0
                                    THEN A.TotalFees - ISNULL(P.PaidAmount, 0)
                                    ELSE 0
                                END AS Balance
                            FROM StudentFeeAccounts A
                            LEFT JOIN
                            (
                                SELECT StudentId, AcademicYear,
                                       SUM(Amount) AS PaidAmount
                                FROM FeePayments
                                GROUP BY StudentId, AcademicYear
                            ) P
                            ON A.StudentId = P.StudentId
                            AND A.AcademicYear = P.AcademicYear
                        ) X";

                    using (SqlCommand cmd = new SqlCommand(pendingQuery, con))
                    {
                        decimal pending =
                            Convert.ToDecimal(cmd.ExecuteScalar());

                        lblPendingFees.Text =
                            "₹" + pending.ToString("N2", CultureInfo.GetCultureInfo("en-IN"));
                    }

                    // Salary Paid in Current Month
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT ISNULL(SUM(Amount), 0)
                        FROM SalaryPayments
                        WHERE PaymentStatus = 'Paid'
                        AND SalaryMonth = @Month
                        AND SalaryYear = @Year", con))
                    {
                        cmd.Parameters.AddWithValue("@Month", DateTime.Now.Month);
                        cmd.Parameters.AddWithValue("@Year", DateTime.Now.Year);

                        decimal paid =
                            Convert.ToDecimal(cmd.ExecuteScalar());

                        lblSalaryPaid.Text =
                            "₹" + paid.ToString("N2", CultureInfo.GetCultureInfo("en-IN"));
                    }


                    // Salary Pending in Current Month
                    using (SqlCommand cmd = new SqlCommand(@"
    SELECT
        CASE
            WHEN
                (
                    SELECT ISNULL(SUM(BasicSalary), 0)
                    FROM Staff
                    WHERE IsActive = 1
                )
                -
                (
                    SELECT ISNULL(SUM(Amount), 0)
                    FROM SalaryPayments
                    WHERE PaymentStatus = 'Paid'
                    AND SalaryMonth = @Month
                    AND SalaryYear = @Year
                ) > 0
            THEN
                (
                    SELECT ISNULL(SUM(BasicSalary), 0)
                    FROM Staff
                    WHERE IsActive = 1
                )
                -
                (
                    SELECT ISNULL(SUM(Amount), 0)
                    FROM SalaryPayments
                    WHERE PaymentStatus = 'Paid'
                    AND SalaryMonth = @Month
                    AND SalaryYear = @Year
                )
            ELSE 0
        END", con))
                    {
                        cmd.Parameters.AddWithValue("@Month", DateTime.Now.Month);
                        cmd.Parameters.AddWithValue("@Year", DateTime.Now.Year);

                        decimal pending = Convert.ToDecimal(cmd.ExecuteScalar());

                        lblSalaryPending.Text =
                            "₹" + pending.ToString("N2",
                            CultureInfo.GetCultureInfo("en-IN"));
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text =
                    "Dashboard error: " + Server.HtmlEncode(ex.Message);
            }
        }

        private void LoadRecentPayments()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT TOP 10
                            P.ReceiptNumber,
                            S.AdmissionNo,
                            S.StudentName,
                            P.Amount,
                            P.PaymentMode,
                            P.PaymentDate
                        FROM FeePayments P
                        INNER JOIN Students S
                            ON P.StudentId = S.StudentId
                        ORDER BY P.PaymentDate DESC, P.PaymentId DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvRecentPayments.DataSource = dt;
                        gvRecentPayments.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text =
                    "Recent payments error: " + Server.HtmlEncode(ex.Message);
            }
        }

        private void LoadCharts()
        {
            try
            {
                List<string> feeLabels = new List<string>();
                List<decimal> feeValues = new List<decimal>();

                List<string> salaryLabels = new List<string>();
                List<decimal> salaryValues = new List<decimal>();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Last 6 months fee collection
                    string feeQuery = @"
                        SELECT
                            YEAR(PaymentDate) AS PayYear,
                            MONTH(PaymentDate) AS PayMonth,
                            ISNULL(SUM(Amount), 0) AS TotalAmount
                        FROM FeePayments
                        WHERE PaymentDate >= DATEADD(
                            MONTH, -5,
                            DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                        GROUP BY YEAR(PaymentDate), MONTH(PaymentDate)
                        ORDER BY PayYear, PayMonth";

                    using (SqlCommand cmd = new SqlCommand(feeQuery, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int year = Convert.ToInt32(reader["PayYear"]);
                            int month = Convert.ToInt32(reader["PayMonth"]);

                            feeLabels.Add(new DateTime(year, month, 1).ToString("MMM yyyy"));
                            feeValues.Add(Convert.ToDecimal(reader["TotalAmount"]));
                        }
                    }

                    // Last 6 months salary expenditure
                    string salaryQuery = @"
                        SELECT
                            SalaryYear,
                            SalaryMonth,
                            ISNULL(SUM(Amount), 0) AS TotalAmount
                        FROM SalaryPayments
                        WHERE PaymentStatus = 'Paid'
                        AND DATEFROMPARTS(SalaryYear, SalaryMonth, 1) >=
                            DATEADD(MONTH, -5,
                                DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                        GROUP BY SalaryYear, SalaryMonth
                        ORDER BY SalaryYear, SalaryMonth";

                    using (SqlCommand cmd = new SqlCommand(salaryQuery, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int year = Convert.ToInt32(reader["SalaryYear"]);
                            int month = Convert.ToInt32(reader["SalaryMonth"]);

                            salaryLabels.Add(new DateTime(year, month, 1).ToString("MMM yyyy"));
                            salaryValues.Add(Convert.ToDecimal(reader["TotalAmount"]));
                        }
                    }
                }

                JavaScriptSerializer serializer = new JavaScriptSerializer();

                FeeChartLabelsJson = serializer.Serialize(feeLabels);
                FeeChartValuesJson = serializer.Serialize(feeValues);

                SalaryChartLabelsJson = serializer.Serialize(salaryLabels);
                SalaryChartValuesJson = serializer.Serialize(salaryValues);
            }
            catch (Exception ex)
            {
                lblMessage.Text =
                    "Chart error: " + Server.HtmlEncode(ex.Message);

                FeeChartLabelsJson = "[]";
                FeeChartValuesJson = "[]";
                SalaryChartLabelsJson = "[]";
                SalaryChartValuesJson = "[]";
            }
        }
    }
}
