using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentManagementApp
{
    public partial class DepartmentForm : Form
    {
        private SqlDataAdapter _adapter;
        private DataTable _table;
        private string connectionString;

        public DepartmentForm()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["MyConn"].ConnectionString;
        }

        private void DepartmentForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                _adapter = new SqlDataAdapter(
                    "SELECT DepartmentID, DepartmentName FROM tblDepartments", conn);

                SqlCommandBuilder builder = new SqlCommandBuilder(_adapter);

                _table = new DataTable();
                _adapter.Fill(_table);

                dgvDepartments.DataSource = _table;
                dgvDepartments.Columns["DepartmentID"].ReadOnly = true;
                dgvDepartments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"INSERT INTO tblDepartments (DepartmentName) VALUES (@DepartmentName);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@DepartmentName", "New Department");

                    int newId = Convert.ToInt32(cmd.ExecuteScalar());
                    
                    DataTable dt = (DataTable)dgvDepartments.DataSource;
                    DataRow r = dt.NewRow();
                    r["DepartmentID"] = newId;
                    r["DepartmentName"] = "New Department";
                    dt.Rows.Add(r);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDepartments.CurrentRow == null)
            {
                MessageBox.Show("Please select a department to DELETE.");
                return;
            }

            int departmentId = Convert.ToInt32(dgvDepartments.CurrentRow.Cells["DepartmentID"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM tblDepartments WHERE DepartmentID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", departmentId);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvDepartments.CurrentRow == null)
            {
                MessageBox.Show("Please select a department to UPDATE.");
                return;
            }
            
            dgvDepartments.EndEdit();

            DataGridViewRow row = dgvDepartments.CurrentRow;

            int departmentId = Convert.ToInt32(row.Cells["DepartmentID"].Value);
            string departmentName = row.Cells["DepartmentName"].Value?.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"UPDATE tblDepartments SET DepartmentName = @DepartmentName
                    WHERE DepartmentID = @DepartmentID;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@DepartmentID", departmentId);
                    cmd.Parameters.AddWithValue("@DepartmentName", departmentName);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Department updated successfully.");
            LoadData();
        }
    }
}
