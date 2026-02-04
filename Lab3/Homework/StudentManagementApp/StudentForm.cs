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
    public partial class StudentForm : Form
    {
        private readonly StudentService _service = new StudentService();

        public StudentForm()
        {
            InitializeComponent();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            dgvStudents.DataSource = _service.GetAll();
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.Columns["StudentID"].ReadOnly = true;
        }

        private Student ReadCurrentRowToStudent()
        {
            if (dgvStudents.CurrentRow == null) return null;

            var r = dgvStudents.CurrentRow;
            return new Student
            {
                StudentID = Convert.ToInt32(r.Cells["StudentID"].Value),
                StudentName = r.Cells["StudentName"].Value?.ToString(),
                DateOfBirth = Convert.ToDateTime(r.Cells["DateOfBirth"].Value),
                City = r.Cells["City"].Value?.ToString(),
                Age = Convert.ToInt32(r.Cells["Age"].Value),
                YearOfEnroll = Convert.ToInt32(r.Cells["YearOfEnroll"].Value),
                Major = r.Cells["Major"].Value?.ToString(),
                GPA = Convert.ToDecimal(r.Cells["GPA"].Value)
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
                var s = new Student
                {
                    StudentName = "New Student",
                    DateOfBirth = DateTime.Today,
                    City = "City",
                    Age = 18,
                    YearOfEnroll = DateTime.Today.Year,
                    Major = null,
                    GPA = 0
                };

                _service.Add(s);
                LoadGrid();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                dgvStudents.EndEdit(); 

                var s = ReadCurrentRowToStudent();
                if (s == null) { MessageBox.Show("Select a student."); return; }

                _service.Update(s);
                MessageBox.Show("Updated.");
                LoadGrid();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvStudents.CurrentRow == null) { MessageBox.Show("Select a student."); return; }

                int id = Convert.ToInt32(dgvStudents.CurrentRow.Cells["StudentID"].Value);
                _service.Delete(id);
                LoadGrid();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
