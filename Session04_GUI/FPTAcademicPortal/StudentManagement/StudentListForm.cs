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
                lblFileName.Text += dlgOpenFile.FileName;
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
    }
}
