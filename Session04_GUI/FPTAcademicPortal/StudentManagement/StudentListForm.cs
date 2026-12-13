namespace StudentManagement
{
    public partial class StudentListForm : Form
    {
        public StudentListForm()
        {
            InitializeComponent();
        }

        private void Student_Load(object sender, EventArgs e)
        {

        }

        private void Login(object sender, EventArgs e)
        {
            MessageBox.Show("Login successful! Welcome to the FPT Academic Portal (FAP) System.",
                "Authentication Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void UploadImg(object sender, EventArgs e)
        {
            DialogResult result = dlgOpenFile.ShowDialog();

            if (result == DialogResult.OK)
            {
                //MessageBox.Show("Selected File: " + dlgOpenFile.FileName, "Upload Confirmation");
                lblFileName.Text = "Image: " + dlgOpenFile.FileName;
                picAvatar.Image = new Bitmap(dlgOpenFile.FileName);
            }
        }

        private void Logout(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out and exit the system?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void LoadData(object sender, EventArgs e)
        {
            List<Student> students = new List<Student>
            {
                new Student { ID = "SE180001", Name = "Nguyen Van An", Address = "Thu Duc City, HCMC" },
                new Student { ID = "SE180002", Name = "Tran Thi Binh", Address = "District 1, HCMC" },
                new Student { ID = "SE180003", Name = "Le Hoang Cuong", Address = "Bien Hoa, Dong Nai" },
                new Student { ID = "SE180004", Name = "Pham Minh Dung", Address = "Tan An, Long An" }
            };

            dgvStudentList.DataSource = students;
        }
    }
}
