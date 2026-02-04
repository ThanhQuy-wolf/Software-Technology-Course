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
    public partial class CourseForm : Form
    {
        private readonly CourseService _service = new CourseService();

        public CourseForm()
        {
            InitializeComponent();
        }

        private void CourseForm_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            dgvCourses.DataSource = _service.GetAll();
            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.Columns["CourseID"].ReadOnly = true;
        }

        private Course ReadCurrentRowToCourse()
        {
            if (dgvCourses.CurrentRow == null) return null;

            var r = dgvCourses.CurrentRow;
            return new Course
            {
                CourseID = Convert.ToInt32(r.Cells["CourseID"].Value),
                CourseName = r.Cells["CourseName"].Value?.ToString(),
                Credits = Convert.ToInt32(r.Cells["Credits"].Value),
                DepartmentID = Convert.ToInt32(r.Cells["DepartmentID"].Value),
                InstructorID = Convert.ToInt32(r.Cells["InstructorID"].Value)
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
                var c = new Course
                {
                    CourseName = "New Course",
                    Credits = 3,
                    DepartmentID = 1,
                    InstructorID = 1
                };

                _service.Add(c);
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
                dgvCourses.EndEdit();

                var c = ReadCurrentRowToCourse();
                if (c == null) { MessageBox.Show("Select a course."); return; }

                _service.Update(c);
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
                if (dgvCourses.CurrentRow == null) { MessageBox.Show("Select a course."); return; }

                int id = Convert.ToInt32(dgvCourses.CurrentRow.Cells["CourseID"].Value);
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
