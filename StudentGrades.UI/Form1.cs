using StudentGrades.Business;
using StudentGrades.Entities;
using System;
using System.Windows.Forms;

namespace StudentGrades.UI
{
    public partial class Form1 : Form
    {
        private readonly GradeService _gradeService = new GradeService();
        private int _selectedGradeId = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbStudent.DataSource = _gradeService.GetStudents();
            cmbStudent.DisplayMember = "FullName";
            cmbStudent.ValueMember = "Id";

            cmbCourse.DataSource = _gradeService.GetCourses();
            cmbCourse.DisplayMember = "Title";
            cmbCourse.ValueMember = "Id";

            RefreshGridAndAverage();
        }

        private void RefreshGridAndAverage()
        {
            dgvGrades.DataSource = _gradeService.GetAllWithDetails();
            if (cmbStudent.SelectedValue is int studentId)
            {
                double? avg = _gradeService.GetAverageByStudent(studentId);
                lblAverage.Text = avg.HasValue ? $"Orta bal: {avg.Value:F2}" : "Orta bal: Qiymət yoxdur";
            }
        }

        private void cmbStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGridAndAverage();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _gradeService.AddGrade(new Grade
                {
                    StudentId = (int)cmbStudent.SelectedValue,
                    CourseId = (int)cmbCourse.SelectedValue,
                    Score = int.Parse(txtScore.Text.Trim())
                });
                txtScore.Clear();
                RefreshGridAndAverage();
                MessageBox.Show("Qiymət əlavə olundu!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedGradeId == 0) return;
                _gradeService.UpdateGrade(new Grade
                {
                    Id = _selectedGradeId,
                    Score = int.Parse(txtScore.Text.Trim())
                });
                RefreshGridAndAverage();
                MessageBox.Show("Qiymət yeniləndi!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedGradeId == 0) return;
                _gradeService.DeleteGrade(_selectedGradeId);
                _selectedGradeId = 0;
                txtScore.Clear();
                RefreshGridAndAverage();
                MessageBox.Show("Qiymət silindi!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void dgvGrades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedGradeId = Convert.ToInt32(dgvGrades.Rows[e.RowIndex].Cells["Id"].Value);
                cmbStudent.SelectedValue = Convert.ToInt32(dgvGrades.Rows[e.RowIndex].Cells["StudentId"].Value);
                cmbCourse.SelectedValue = Convert.ToInt32(dgvGrades.Rows[e.RowIndex].Cells["CourseId"].Value);
                txtScore.Text = dgvGrades.Rows[e.RowIndex].Cells["Score"].Value.ToString();
            }
        }
    }
}