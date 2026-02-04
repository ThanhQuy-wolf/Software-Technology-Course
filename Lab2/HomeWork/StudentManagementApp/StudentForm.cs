using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentManagementApp
{
    public partial class StudentForm : Form
    {
        private SqlDataAdapter _adapter;
        private DataTable _table;
        private string connectionString;

        public StudentForm()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["MyConn"].ConnectionString;
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"INSERT INTO tblStudents (StudentName, DateOfBirth, City, Age, YearOfEnroll, Major, GPA) VALUES
                    (@StudentName, @DateOfBirth, @City, @Age, @YearOfEnroll, @Major, @GPA);
                    SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(sql, conn);
                
                cmd.Parameters.AddWithValue("@StudentName", "New Student");
                cmd.Parameters.AddWithValue("@DateOfBirth", DateTime.Today);
                cmd.Parameters.AddWithValue("@City", "City");
                cmd.Parameters.AddWithValue("@Age", 18);
                cmd.Parameters.AddWithValue("@YearOfEnroll", DateTime.Today.Year);
                cmd.Parameters.AddWithValue("@Major", DBNull.Value);
                cmd.Parameters.AddWithValue("@GPA", 0.00m);
                
                int newId = Convert.ToInt32(cmd.ExecuteScalar());
                
                DataTable dt = (DataTable)dgvStudents.DataSource;
                DataRow r = dt.NewRow();

                r["StudentID"] = newId;
                r["StudentName"] = "New Student";
                r["DateOfBirth"] = DateTime.Today;
                r["City"] = "City";
                r["Age"] = 18;
                r["YearOfEnroll"] = DateTime.Today.Year;
                r["Major"] = DBNull.Value;
                r["GPA"] = 0.00m;

                LoadData();
                dt.Rows.Add(r);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("Please select a student to DELETE.");
                return;
            }

            int studentID = Convert.ToInt32(
                dgvStudents.CurrentRow.Cells["StudentID"].Value
            );

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM tblStudents WHERE StudentID = @id", conn
                );
                cmd.Parameters.AddWithValue("@id", studentID);
                cmd.ExecuteNonQuery();
            }

            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            dgvStudents.EndEdit();
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("Please select a student to UPDATE.");
                return;
            }

            DataGridViewRow row = dgvStudents.CurrentRow;

            int studentID = Convert.ToInt32(row.Cells["StudentID"].Value);
            string name = row.Cells["StudentName"].Value?.ToString();
            DateTime dob = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
            string city = row.Cells["City"].Value?.ToString();
            int age = Convert.ToInt32(row.Cells["Age"].Value);
            int year = Convert.ToInt32(row.Cells["YearOfEnroll"].Value);
            string major = row.Cells["Major"].Value == DBNull.Value
                            ? null
                            : row.Cells["Major"].Value.ToString();
            decimal gpa = Convert.ToDecimal(row.Cells["GPA"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE tblStudents SET
                        StudentName=@StudentName,
                        DateOfBirth=@DateOfBirth,
                        City=@City,
                        Age=@Age,
                        YearOfEnroll=@YearOfEnroll,
                        Major=@Major,
                        GPA=@GPA
                    WHERE StudentID=@StudentID";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@StudentID", studentID);
                cmd.Parameters.AddWithValue("@StudentName", name);
                cmd.Parameters.AddWithValue("@DateOfBirth", dob);
                cmd.Parameters.AddWithValue("@City", city);
                cmd.Parameters.AddWithValue("@Age", age);
                cmd.Parameters.AddWithValue("@YearOfEnroll", year);
                cmd.Parameters.AddWithValue("@Major", (object)major ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GPA", gpa);

                cmd.ExecuteNonQuery();
            }

            LoadData();
            MessageBox.Show("Student updated successfully.");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                _adapter = new SqlDataAdapter(
                    "SELECT StudentID, StudentName, DateOfBirth, City, Age, YearOfEnroll, Major, GPA FROM tblStudents", connection
                );

                SqlCommandBuilder builder = new SqlCommandBuilder(_adapter);

                _table = new DataTable();
                _adapter.Fill(_table);

                dgvStudents.DataSource = _table;

                dgvStudents.Columns["StudentID"].ReadOnly = true;

                dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }
    }
}
