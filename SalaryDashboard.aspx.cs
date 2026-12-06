
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Globalization;

namespace SchoolManagementSystem
{
    public partial class SalaryDashboard : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["SchoolDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMonths();
                LoadYears();

                LoadDashboard();
                LoadSalaryRecords();
            }
        }

        // Load month dropdown
        private void LoadMonths()
        {
            ddlMonth.Items.Clear();

            for (int i = 1; i <= 12; i++)
            {
                ddlMonth.Items.Add(
                    new System.Web.UI.WebControls.ListItem(
                        CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(i),
                        i.ToString()
                    )
                );
            }

            ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
        }

        // Load year dropdown
        private void LoadYears()
        {
            ddlYear.Items.Clear();

            int currentYear = DateTime.Now.Year;

            for (int i = currentYear - 5; i <= currentYear + 1; i++)
            {
                ddlYear.Items.Add(i.ToString());
            }

            ddlYear.SelectedValue = currentYear.ToString();
        }

        // Get selected month
        private int SelectedMonth
        {
            get
            {
                return Convert.ToInt32(ddlMonth.SelectedValue);
            }
        }

        // Get selected year
        private int SelectedYear
        {
            get
            {
                return Convert.ToInt32(ddlYear.SelectedValue);
            }
        }

        // Load dashboard summary
        private void LoadDashboard()
        {
            string query = @"
                SELECT
                    COUNT(*) AS TotalEmployees,

                    ISNULL(SUM(s.BasicSalary), 0) AS TotalSalary,

                    ISNULL(SUM(p.PaidAmount), 0) AS PaidSalary

                FROM Staff s

                LEFT JOIN
                (
                    SELECT
                        StaffId,
                        SUM(Amount) AS PaidAmount

                    FROM SalaryPayments

                    WHERE SalaryMonth = @Month
                    AND SalaryYear = @Year
                    AND PaymentStatus = 'Paid'

                    GROUP BY StaffId

                ) p ON s.StaffId = p.StaffId

                WHERE s.IsActive = 1";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Month", SelectedMonth);
                cmd.Parameters.AddWithValue("@Year", SelectedYear);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        int employees = Convert.ToInt32(
                            dr["TotalEmployees"]);

                        decimal totalSalary = Convert.ToDecimal(
                            dr["TotalSalary"]);

                        decimal paidSalary = Convert.ToDecimal(
                            dr["PaidSalary"]);

                        decimal pendingSalary = Math.Max(
                            0, totalSalary - paidSalary);

                        lblTotalEmployees.Text =
                            employees.ToString();

                        lblTotalSalary.Text =
                            "₹" + totalSalary.ToString("N2");

                        lblPaidSalary.Text =
                            "₹" + paidSalary.ToString("N2");

                        lblPendingSalary.Text =
                            "₹" + pendingSalary.ToString("N2");
                    }
                }
            }
        }

        // Load employee salary records
        private void LoadSalaryRecords()
        {
            string query = @"
                SELECT
                    s.StaffId,
                    s.StaffName,
                    s.Designation,
                    s.BasicSalary,

                    ISNULL(p.PaidAmount, 0) AS PaidAmount,

                    CASE
                        WHEN s.BasicSalary - ISNULL(p.PaidAmount, 0) > 0
                        THEN s.BasicSalary - ISNULL(p.PaidAmount, 0)
                        ELSE 0
                    END AS PendingAmount,

                    CASE
                        WHEN ISNULL(p.PaidAmount, 0) >= s.BasicSalary
                        THEN 'Paid'
                        ELSE 'Pending'
                    END AS PaymentStatus,

                    p.LastPaymentDate

                FROM Staff s

                LEFT JOIN
                (
                    SELECT
                        StaffId,
                        SUM(Amount) AS PaidAmount,
                        MAX(PaymentDate) AS LastPaymentDate

                    FROM SalaryPayments

                    WHERE SalaryMonth = @Month
                    AND SalaryYear = @Year
                    AND PaymentStatus = 'Paid'

                    GROUP BY StaffId

                ) p ON s.StaffId = p.StaffId

                WHERE s.IsActive = 1

                AND (
                    @Search = ''
                    OR s.StaffName LIKE @Search
                )

                ORDER BY s.StaffId DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Month", SelectedMonth);
                cmd.Parameters.AddWithValue("@Year", SelectedYear);

                cmd.Parameters.AddWithValue(
                    "@Search",
                    "%" + txtSearch.Text.Trim() + "%"
                );

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    gvSalary.DataSource = dt;
                    gvSalary.DataBind();
                }
            }
        }

        // Filter month/year
        protected void FilterChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            LoadDashboard();
            LoadSalaryRecords();
        }

        // Search employee
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadDashboard();
            LoadSalaryRecords();
        }

        // GridView row command
        protected void gvSalary_RowCommand(
            object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "PaySalary")
            {
                int staffId = Convert.ToInt32(e.CommandArgument);

                PaySalary(staffId);
            }
        }

        // Pay salary
        private void PaySalary(int staffId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        string selectQuery = @"
                            SELECT
                                s.BasicSalary,

                                ISNULL(
                                    (
                                        SELECT SUM(sp.Amount)
                                        FROM SalaryPayments sp
                                        WHERE sp.StaffId = s.StaffId
                                        AND sp.SalaryMonth = @Month
                                        AND sp.SalaryYear = @Year
                                        AND sp.PaymentStatus = 'Paid'
                                    ), 0
                                ) AS PaidAmount

                            FROM Staff s WITH (UPDLOCK, HOLDLOCK)

                            WHERE s.StaffId = @StaffId
                            AND s.IsActive = 1";

                        decimal basicSalary;
                        decimal paidAmount;

                        using (SqlCommand cmd =
                            new SqlCommand(selectQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@Month", SelectedMonth);

                            cmd.Parameters.AddWithValue(
                                "@Year", SelectedYear);

                            cmd.Parameters.AddWithValue(
                                "@StaffId", staffId);

                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (!dr.Read())
                                {
                                    throw new Exception(
                                        "Employee not found or inactive.");
                                }

                                basicSalary = Convert.ToDecimal(
                                    dr["BasicSalary"]);

                                paidAmount = Convert.ToDecimal(
                                    dr["PaidAmount"]);
                            }
                        }

                        decimal pendingAmount = basicSalary - paidAmount;

                        if (pendingAmount <= 0)
                        {
                            throw new Exception(
                                "Salary is already fully paid.");
                        }

                        string insertQuery = @"
                            INSERT INTO SalaryPayments
                            (
                                StaffId,
                                SalaryMonth,
                                SalaryYear,
                                Amount,
                                PaymentDate,
                                PaymentStatus,
                                TransactionReference
                            )
                            VALUES
                            (
                                @StaffId,
                                @Month,
                                @Year,
                                @Amount,
                                GETDATE(),
                                'Paid',
                                @Reference
                            )";

                        using (SqlCommand cmd =
                            new SqlCommand(insertQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@StaffId", staffId);

                            cmd.Parameters.AddWithValue(
                                "@Month", SelectedMonth);

                            cmd.Parameters.AddWithValue(
                                "@Year", SelectedYear);

                            cmd.Parameters.AddWithValue(
                                "@Amount", pendingAmount);

                            cmd.Parameters.AddWithValue(
                                "@Reference",
                                "MANUAL-" + Guid.NewGuid().ToString("N")
                                    .Substring(0, 12));

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        lblMessage.Text =
                            "Salary payment recorded successfully!";

                        lblMessage.CssClass =
                            "text-success d-block mb-3";
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        lblMessage.Text =
                            "Error: " + Server.HtmlEncode(ex.Message);

                        lblMessage.CssClass =
                            "text-danger d-block mb-3";
                    }
                }
            }

            LoadDashboard();
            LoadSalaryRecords();
        }
    }
}
