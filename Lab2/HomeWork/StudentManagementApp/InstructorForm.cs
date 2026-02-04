using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace StudentManagementApp
{
    public partial class InstructorForm : Form
    {
        private SqlDataAdapter _adapter;
        private DataTable _table;
        private string connectionString;

        public InstructorForm()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["MyConn"].ConnectionString;
        }

        private void InstructorForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                _adapter = new SqlDataAdapter(
                    "SELECT InstructorID, InstructorName, DepartmentID FROM tblInstructors", conn);

                SqlCommandBuilder builder = new SqlCommandBuilder(_adapter);

                _table = new DataTable();
                _adapter.Fill(_table);

                dgvInstructors.DataSource = _table;
                dgvInstructors.Columns["InstructorID"].ReadOnly = true;
                dgvInstructors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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

                string sql = @"INSERT INTO tblInstructors (InstructorName, DepartmentID) VALUES (@InstructorName, @DepartmentID);
                        SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@InstructorName", "New Instructor");
                    cmd.Parameters.AddWithValue("@DepartmentID", 1);

                    int newId = Convert.ToInt32(cmd.ExecuteScalar());
                    
                    DataTable dt = (DataTable)dgvInstructors.DataSource;
                    DataRow r = dt.NewRow();
                    r["InstructorID"] = newId;
                    r["InstructorName"] = "New Instructor";
                    r["DepartmentID"] = 1;

                    LoadData();
                    dt.Rows.Add(r);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvInstructors.CurrentRow == null)
            {
                MessageBox.Show("Please select an instructor to DELETE.");
                return;
            }

            int instructorId = Convert.ToInt32(dgvInstructors.CurrentRow.Cells["InstructorID"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM tblInstructors WHERE InstructorID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", instructorId);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvInstructors.CurrentRow == null)
            {
                MessageBox.Show("Please select an instructor to UPDATE.");
                return;
            }
            
            dgvInstructors.EndEdit();

            DataGridViewRow row = dgvInstructors.CurrentRow;

            int instructorId = Convert.ToInt32(row.Cells["InstructorID"].Value);
            string instructorName = row.Cells["InstructorName"].Value?.ToString();
            int departmentId = Convert.ToInt32(row.Cells["DepartmentID"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"UPDATE tblInstructors SET InstructorName = @InstructorName,DepartmentID = @DepartmentID WHERE InstructorID = @InstructorID;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@InstructorID", instructorId);
                    cmd.Parameters.AddWithValue("@InstructorName", instructorName);
                    cmd.Parameters.AddWithValue("@DepartmentID", departmentId);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Instructor updated successfully.");
            LoadData();
        }
    }
}
