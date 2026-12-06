
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace SchoolManagementSystem.DataAccess
{
    public class StudentDAL
    {
        private readonly string connectionString;

        public StudentDAL()
        {
            connectionString =
                ConfigurationManager
                .ConnectionStrings["SchoolDBConnection"]
                .ConnectionString;
        }

        public DataTable GetAllStudents()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    StudentId,
                    AdmissionNo,
                    StudentName,
                    Class,
                    Division,
                    ContactNo
                FROM Students
                WHERE IsActive = 1
                ORDER BY StudentId DESC";

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }


        public DataTable GetStudentById(int studentId)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT *
            FROM Students
            WHERE StudentId = @StudentId
              AND IsActive = 1";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@StudentId", studentId);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }


        public bool InsertStudent(
            string admissionNo,
            string studentName,
            string studentClass,
            string division,
            DateTime dateOfBirth,
            string parentName,
            string contactNo,
            string address)
        {
            string query = @"
        INSERT INTO Students
        (
            AdmissionNo,
            StudentName,
            Class,
            Division,
            DateOfBirth,
            ParentName,
            ContactNo,
            Address
        )
        VALUES
        (
            @AdmissionNo,
            @StudentName,
            @Class,
            @Division,
            @DateOfBirth,
            @ParentName,
            @ContactNo,
            @Address
        )";

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@AdmissionNo",
                        SqlDbType.VarChar, 20
                    ).Value = admissionNo;

                    cmd.Parameters.Add(
                        "@StudentName",
                        SqlDbType.VarChar, 100
                    ).Value = studentName;

                    cmd.Parameters.Add(
                        "@Class",
                        SqlDbType.VarChar, 20
                    ).Value = studentClass;

                    cmd.Parameters.Add(
                        "@Division",
                        SqlDbType.VarChar, 10
                    ).Value = division;

                    cmd.Parameters.Add(
                        "@DateOfBirth",
                        SqlDbType.Date
                    ).Value = dateOfBirth.Date;

                    cmd.Parameters.Add(
                        "@ParentName",
                        SqlDbType.VarChar, 100
                    ).Value = string.IsNullOrWhiteSpace(parentName)
                        ? (object)DBNull.Value : parentName;

                    cmd.Parameters.Add(
                        "@ContactNo",
                        SqlDbType.VarChar, 15
                    ).Value = string.IsNullOrWhiteSpace(contactNo)
                        ? (object)DBNull.Value : contactNo;

                    cmd.Parameters.Add(
                        "@Address",
                        SqlDbType.VarChar, 250
                    ).Value = string.IsNullOrWhiteSpace(address)
                        ? (object)DBNull.Value : address;

                    con.Open();

                    int rowsAffected = cmd.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
        }


        public bool UpdateStudent(
            int studentId,
            string admissionNo,
            string studentName,
            string studentClass,
            string division,
            DateTime dateOfBirth,
            string parentName,
            string contactNo,
            string address)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            UPDATE Students
            SET AdmissionNo = @AdmissionNo,
                StudentName = @StudentName,
                Class = @Class,
                Division = @Division,
                DateOfBirth = @DateOfBirth,
                ParentName = @ParentName,
                ContactNo = @ContactNo,
                Address = @Address
            WHERE StudentId = @StudentId
              AND IsActive = 1";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@AdmissionNo", admissionNo);
                    cmd.Parameters.AddWithValue("@StudentName", studentName);
                    cmd.Parameters.AddWithValue("@Class", studentClass);
                    cmd.Parameters.AddWithValue("@Division", division);
                    cmd.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);

                    cmd.Parameters.AddWithValue(
                        "@ParentName",
                        string.IsNullOrWhiteSpace(parentName)
                            ? (object)DBNull.Value : parentName);

                    cmd.Parameters.AddWithValue(
                        "@ContactNo",
                        string.IsNullOrWhiteSpace(contactNo)
                            ? (object)DBNull.Value : contactNo);

                    cmd.Parameters.AddWithValue(
                        "@Address",
                        string.IsNullOrWhiteSpace(address)
                            ? (object)DBNull.Value : address);

                    con.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }


        public bool DeleteStudent(int studentId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            UPDATE Students
            SET IsActive = 0
            WHERE StudentId = @StudentId
              AND IsActive = 1";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@StudentId", studentId);

                    con.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataTable SearchStudents(string searchText, string studentClass)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT StudentId,
                   AdmissionNo,
                   StudentName,
                   Class,
                   Division,
                   ContactNo
            FROM Students
            WHERE IsActive = 1
            AND (
                AdmissionNo LIKE @SearchText
                OR StudentName LIKE @SearchText
            )
            AND (
                @Class = ''
                OR Class = @Class
            )
            ORDER BY StudentId DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@SearchText", "%" + searchText + "%");

                    cmd.Parameters.AddWithValue(
                        "@Class", studentClass);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

    }
}
