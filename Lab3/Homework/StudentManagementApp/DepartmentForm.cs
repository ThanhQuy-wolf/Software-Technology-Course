using BAL.Exceptions;
using BLL;
using DAL;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentManagementApp
{
    public partial class DepartmentForm : Form
    {
        private readonly DepartmentService _service = new DepartmentService();

        public DepartmentForm()
        {
            InitializeComponent();
        }

        private void DepartmentForm_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            dgvDepartments.DataSource = _service.GetAll();
            dgvDepartments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDepartments.Columns["DepartmentID"].ReadOnly = true;
        }

        private Department ReadCurrentRowToDepartment()
        {
            if (dgvDepartments.CurrentRow == null) return null;

            var r = dgvDepartments.CurrentRow;
            return new Department
            {
                DepartmentID = Convert.ToInt32(r.Cells["DepartmentID"].Value),
                DepartmentName = r.Cells["DepartmentName"].Value?.ToString()
            };
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var d = new Department
                {
                    DepartmentName = "New Department"
                };

                _service.Add(d);
                LoadGrid();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add failed: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                dgvDepartments.EndEdit();

                var d = ReadCurrentRowToDepartment();
                if (d == null) { MessageBox.Show("Select a department."); return; }

                _service.Update(d);
                MessageBox.Show("Updated.");
                LoadGrid();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDepartments.CurrentRow == null) { MessageBox.Show("Select a department."); return; }

                int id = Convert.ToInt32(dgvDepartments.CurrentRow.Cells["DepartmentID"].Value);
                _service.Delete(id);
                LoadGrid();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message);
            }
        }
    }
}
