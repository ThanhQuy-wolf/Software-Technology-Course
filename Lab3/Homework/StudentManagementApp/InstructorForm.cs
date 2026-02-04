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
    public partial class InstructorForm : Form
    {
        private readonly InstructorService _service = new InstructorService();

        public InstructorForm()
        {
            InitializeComponent();
        }

        private void InstructorForm_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            dgvInstructors.DataSource = _service.GetAll();
            dgvInstructors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInstructors.Columns["InstructorID"].ReadOnly = true;
        }

        private Instructor ReadCurrentRowToInstructor()
        {
            if (dgvInstructors.CurrentRow == null) return null;

            var r = dgvInstructors.CurrentRow;
            return new Instructor
            {
                InstructorID = Convert.ToInt32(r.Cells["InstructorID"].Value),
                InstructorName = r.Cells["InstructorName"].Value?.ToString(),
                DepartmentID = Convert.ToInt32(r.Cells["DepartmentID"].Value)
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
                var i = new Instructor
                {
                    InstructorName = "New Instructor",
                    DepartmentID = 1
                };

                _service.Add(i);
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
                dgvInstructors.EndEdit(); // commit cell đang edit

                var i = ReadCurrentRowToInstructor();
                if (i == null) { MessageBox.Show("Select an instructor."); return; }

                _service.Update(i);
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
                if (dgvInstructors.CurrentRow == null) { MessageBox.Show("Select an instructor."); return; }

                int id = Convert.ToInt32(dgvInstructors.CurrentRow.Cells["InstructorID"].Value);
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
