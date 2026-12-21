using Extensions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using UniversityManager.Entities;

namespace StudentManagement
{
    public partial class StudentManager : Form
    {
        // Danh sách môn học
        private readonly List<Subject> subjectList = new List<Subject>
        {
            new Subject { Code = "PRF192", NameEng = "Programming Fundamentals", NameVie = "Cơ sở lập trình", Credits = 3, Description = "Nhập môn lập trình C, biến, hàm, mảng, con trỏ." },
            new Subject { Code = "PRO192", NameEng = "Object-Oriented Programming", NameVie = "Lập trình hướng đối tượng", Credits = 3, Description = "OOP với Java: Encapsulation, Inheritance, Polymorphism, Abstraction." },
            new Subject { Code = "DBI202", NameEng = "Introduction to Databases", NameVie = "Cơ sở dữ liệu", Credits = 3, Description = "Thiết kế ERD, chuẩn hóa dữ liệu và truy vấn SQL Server." },
            new Subject { Code = "PRJ301", NameEng = "Java Web Application Development", NameVie = "Phát triển ứng dụng Web Java", Credits = 3, Description = "Servlet, JSP, JSTL, mô hình MVC và JDBC." },
            new Subject { Code = "PRN212", NameEng = "Basis Cross-Platform Application Programming", NameVie = "Lập trình ứng dụng đa nền tảng (.NET)", Credits = 3, Description = "C#, WinForms/WPF, LINQ, Entity Framework Core." },
            new Subject { Code = "SWR302", NameEng = "Software Requirements", NameVie = "Yêu cầu phần mềm", Credits = 3, Description = "Phân tích nghiệp vụ, Use Case, viết tài liệu SRS." },
            new Subject { Code = "SWT301", NameEng = "Software Testing", NameVie = "Kiểm thử phần mềm", Credits = 3, Description = "Unit test, Black-box, White-box và viết Test Case." },
            new Subject { Code = "JPD123", NameEng = "Elementary Japanese 1-A1.2", NameVie = "Tiếng Nhật sơ cấp 1-A1.2", Credits = 3, Description = "Ngữ pháp, từ vựng và Kanji tiếng Nhật cơ bản." }
        };

        public StudentManager()
        {
            InitializeComponent();
        }

        private void StudentManager_Load(object sender, EventArgs e)
        {
            // Load logo ở góc trái
            if (File.Exists("img\\fpt.jpg"))
            {
                picLogo.Image = Image.FromFile("img\\fpt.jpg");
            }

            // Ban đầu chưa đăng nhập thì ẩn phần chức năng bên dưới
            pnlContent.Visible = false;
            lblWelcome.Visible = false;
            btnLogout.Visible = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            if (Session.CheckLogin(user, pass))
            {
                MessageBox.Show("Xin chào " + user + ", đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Hiện lời chào + nút Logout, ẩn ô nhập login
                lblWelcome.Text = "Xin chào, " + user;
                lblWelcome.Visible = true;
                btnLogout.Visible = true;
                pnlLogin.Visible = false;

                // Hiện phần làm việc bên dưới
                pnlContent.Visible = true;

                // Tự động load ảnh admin.jpg
                string imgPath = "img\\" + user + ".jpg";
                if (File.Exists(imgPath))
                {
                    picAvatar.Image = Image.FromFile(imgPath);
                }
                else
                {
                    picAvatar.Image = null;
                }
            }
            else
            {
                MessageBox.Show("Sai username hoặc password! (admin / 123456)", "Lỗi đăng nhập");
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Hand);
            if (result == DialogResult.Yes)
            {
                pnlContent.Visible = false;
                lblWelcome.Visible = false;
                btnLogout.Visible = false;
                pnlLogin.Visible = true;

                txtUsername.Text = "";
                txtPassword.Text = "";
                lblFileName.Text = "Chưa nộp file nào";
                lblSubjectInfo.Text = "Kết quả tra cứu sẽ hiện ở đây...";
                dgvStudentList.DataSource = null;

                if (picAvatar.Image != null)
                {
                    picAvatar.Image.Dispose();
                    picAvatar.Image = null;
                }
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (dlgOpenFile.ShowDialog() == DialogResult.OK)
            {
                lblFileName.Text = "Đã nộp: " + dlgOpenFile.FileName;
            }
        }

        private void btnLoadData_Click(object sender, EventArgs e)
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

        private void btnCheckSubject_Click(object sender, EventArgs e)
        {
            string code = txtSubjectCode.Text.Trim().ToUpper();
            Subject found = null;

            foreach (Subject s in subjectList)
            {
                if (s.Code == code)
                {
                    found = s;
                    break;
                }
            }

            if (found != null)
            {
                lblSubjectInfo.Text =
                    "Mã môn: " + found.Code + "\n" +
                    "Tên EN: " + found.NameEng + "\n" +
                    "Tên VI: " + found.NameVie + "\n" +
                    "Số tín chỉ: " + found.Credits;
            }
            else
            {
                lblSubjectInfo.Text = "Không tìm thấy mã môn: " + code + "\n(Thử: PRF192, PRO192, DBI202, PRJ301, PRN212, JPD123)";
            }
        }
    }
}