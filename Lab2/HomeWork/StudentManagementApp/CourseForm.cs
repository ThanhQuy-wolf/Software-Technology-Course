using System;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentManagementApp
{
    public partial class CourseForm : Form
    {
        private SqlDataAdapter _adapter;
        private DataTable _table;
        private string connectionString;

        public CourseForm()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["MyConn"].ConnectionString;
        }

        private void CourseForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                _adapter = new SqlDataAdapter(
                    "SELECT CourseID, CourseName, Credits, DepartmentID, InstructorID FROM tblCourses", conn);

                SqlCommandBuilder builder = new SqlCommandBuilder(_adapter);

                _table = new DataTable();
                _adapter.Fill(_table);

                dgvCourses.DataSource = _table;
                dgvCourses.Columns["CourseID"].ReadOnly = true;
                dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"INSERT INTO tblCourses (CourseName, Credits, DepartmentID, InstructorID) VALUES (@CourseName, @Credits, @DepartmentID, @InstructorID);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@CourseName", "New Course");
                    cmd.Parameters.AddWithValue("@Credits", 3);
                    cmd.Parameters.AddWithValue("@DepartmentID", 1);
                    cmd.Parameters.AddWithValue("@InstructorID", 1);

                    int newId = Convert.ToInt32(cmd.ExecuteScalar());
                    
                    DataTable dt = (DataTable)dgvCourses.DataSource;
                    DataRow r = dt.NewRow();
                    r["CourseID"] = newId;
                    r["CourseName"] = "New Course";
                    r["Credits"] = 3;
                    r["DepartmentID"] = 1;
                    r["InstructorID"] = 1;

                    LoadData();
                    dt.Rows.Add(r);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCourses.CurrentRow == null)
            {
                MessageBox.Show("Please select a course to DELETE.");
                return;
            }

            int courseId = Convert.ToInt32(dgvCourses.CurrentRow.Cells["CourseID"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM tblCourses WHERE CourseID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", courseId);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCourses.CurrentRow == null)
            {
                MessageBox.Show("Please select a course to UPDATE.");
                return;
            }
            
            dgvCourses.EndEdit();

            DataGridViewRow row = dgvCourses.CurrentRow;

            int courseId = Convert.ToInt32(row.Cells["CourseID"].Value);
            string courseName = row.Cells["CourseName"].Value?.ToString();
            int credits = Convert.ToInt32(row.Cells["Credits"].Value);
            int departmentId = Convert.ToInt32(row.Cells["DepartmentID"].Value);
            int instructorId = Convert.ToInt32(row.Cells["InstructorID"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @" UPDATE tblCourses SET CourseName = @CourseName, Credits = @Credits, DepartmentID = @DepartmentID, InstructorID = @InstructorID
                    WHERE CourseID = @CourseID;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@CourseID", courseId);
                    cmd.Parameters.AddWithValue("@CourseName", courseName);
                    cmd.Parameters.AddWithValue("@Credits", credits);
                    cmd.Parameters.AddWithValue("@DepartmentID", departmentId);
                    cmd.Parameters.AddWithValue("@InstructorID", instructorId);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Course updated successfully.");
            LoadData();
        }
    }
}
