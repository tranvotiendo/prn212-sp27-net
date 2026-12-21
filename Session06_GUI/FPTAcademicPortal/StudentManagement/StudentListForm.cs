using GPACalculator;
using StudentManagement.Entities;

namespace StudentManagement
{
    //Class StudentList chính là class extends (kế thừa)
    //class gốc mà Windows cung cấp để render ra cửa sổ tương tác

    //Form là class parent, class gốc có khả năng render một cửa số để
    //cung cấp giao diện tương tác với User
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

        private void btnUploadImg_Click(object sender, EventArgs e)
        {
            // Bước 1: Đưa ảnh vào RAM
            Image img = Image.FromFile("avt.jpg");
            //Đường dẫn ảnh dùng dấu \ với Windows
            //Mà \ là ký tự đặt biệt, nên cần phải \\

            // Bước 2: Show ảnh ra GUI
            picAvatar.Image = img;

        }

        private void CalculateGPA(object sender, EventArgs e)
        {
            double tc1 = double.Parse(txtPRJ301.Text);
            double tc2 = double.Parse(txtJPD123.Text);

            double result = GPA.Calculate(tc1, tc2);

            lblGrade.Text = "Your grade: " + result;

        }

    
    }
}
