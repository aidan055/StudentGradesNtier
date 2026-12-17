namespace StudentGrades.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblStudent = new System.Windows.Forms.Label();
            this.cmbStudent = new System.Windows.Forms.ComboBox();
            this.lblCourse = new System.Windows.Forms.Label();
            this.cmbCourse = new System.Windows.Forms.ComboBox();
            this.lblScore = new System.Windows.Forms.Label();
            this.txtScore = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblAverage = new System.Windows.Forms.Label();
            this.dgvGrades = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).BeginInit();
            this.SuspendLayout();

            this.lblStudent.Location = new System.Drawing.Point(20, 22);
            this.lblStudent.Text = "Tələbə:";
            this.lblStudent.AutoSize = true;

            this.cmbStudent.Location = new System.Drawing.Point(80, 19);
            this.cmbStudent.Size = new System.Drawing.Size(180, 24);
            this.cmbStudent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudent.SelectedIndexChanged += new System.EventHandler(this.cmbStudent_SelectedIndexChanged);

            this.lblCourse.Location = new System.Drawing.Point(280, 22);
            this.lblCourse.Text = "Fənn:";
            this.lblCourse.AutoSize = true;

            this.cmbCourse.Location = new System.Drawing.Point(325, 19);
            this.cmbCourse.Size = new System.Drawing.Size(180, 24);
            this.cmbCourse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblScore.Location = new System.Drawing.Point(525, 22);
            this.lblScore.Text = "Qiymət:";
            this.lblScore.AutoSize = true;

            this.txtScore.Location = new System.Drawing.Point(580, 19);
            this.txtScore.Size = new System.Drawing.Size(70, 22);

            this.btnAdd.Location = new System.Drawing.Point(20, 60);
            this.btnAdd.Size = new System.Drawing.Size(100, 28);
            this.btnAdd.Text = "Əlavə et";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Location = new System.Drawing.Point(130, 60);
            this.btnUpdate.Size = new System.Drawing.Size(100, 28);
            this.btnUpdate.Text = "Yenilə";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new System.Drawing.Point(240, 60);
            this.btnDelete.Size = new System.Drawing.Size(100, 28);
            this.btnDelete.Text = "Sil";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.lblAverage.Location = new System.Drawing.Point(370, 66);
            this.lblAverage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAverage.Text = "Orta bal: -";
            this.lblAverage.AutoSize = true;

            this.dgvGrades.Location = new System.Drawing.Point(20, 105);
            this.dgvGrades.Size = new System.Drawing.Size(740, 300);
            this.dgvGrades.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGrades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGrades.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGrades_CellClick);

            this.ClientSize = new System.Drawing.Size(780, 425);
            this.Controls.Add(this.dgvGrades);
            this.Controls.Add(this.lblAverage);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtScore);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.cmbCourse);
            this.Controls.Add(this.lblCourse);
            this.Controls.Add(this.cmbStudent);
            this.Controls.Add(this.lblStudent);
            this.Name = "Form1";
            this.Text = "Qiymət İdarəetmə Sistemi (N-Tier)";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblStudent;
        private System.Windows.Forms.ComboBox cmbStudent;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.ComboBox cmbCourse;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.TextBox txtScore;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.DataGridView dgvGrades;
    }
}