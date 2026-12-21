using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace StudentManagement
{
    partial class StudentManager
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            picLogo = new PictureBox();
            lblTitle = new Label();
            pnlLogin = new Panel();
            lblUser = new Label();
            txtUsername = new TextBox();
            lblPass = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lblWelcome = new Label();
            btnLogout = new Button();
            pnlContent = new Panel();
            picAvatar = new PictureBox();
            btnUpload = new Button();
            lblFileName = new Label();
            btnLoadData = new Button();
            dgvStudentList = new DataGridView();
            lblSubject = new Label();
            txtSubjectCode = new TextBox();
            btnCheckSubject = new Button();
            lblSubjectInfo = new Label();
            dlgOpenFile = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlLogin.SuspendLayout();
            pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).BeginInit();
            SuspendLayout();
            // 
            // picLogo
            // 
            picLogo.BorderStyle = BorderStyle.FixedSingle;
            picLogo.Location = new Point(25, 19);
            picLogo.Margin = new Padding(4);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(74, 74);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(115, 44);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(230, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "FAP - Student Management";
            // 
            // pnlLogin
            // 
            pnlLogin.Controls.Add(lblUser);
            pnlLogin.Controls.Add(txtUsername);
            pnlLogin.Controls.Add(lblPass);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Location = new Point(450, 25);
            pnlLogin.Margin = new Padding(4);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(750, 62);
            pnlLogin.TabIndex = 2;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(6, 20);
            lblUser.Margin = new Padding(4, 0, 4, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(95, 25);
            lblUser.TabIndex = 0;
            lblUser.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(106, 16);
            txtUsername.Margin = new Padding(4);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(174, 31);
            txtUsername.TabIndex = 1;
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Location = new Point(300, 20);
            lblPass.Margin = new Padding(4, 0, 4, 0);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(91, 25);
            lblPass.TabIndex = 2;
            lblPass.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(394, 16);
            txtPassword.Margin = new Padding(4);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(174, 31);
            txtPassword.TabIndex = 3;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(588, 12);
            btnLogin.Margin = new Padding(4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(138, 40);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(850, 44);
            lblWelcome.Margin = new Padding(4, 0, 4, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(139, 25);
            lblWelcome.TabIndex = 3;
            lblWelcome.Text = "Xin chào, admin";
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(1050, 35);
            btnLogout.Margin = new Padding(4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(138, 40);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // pnlContent
            // 
            pnlContent.BorderStyle = BorderStyle.FixedSingle;
            pnlContent.Controls.Add(picAvatar);
            pnlContent.Controls.Add(btnUpload);
            pnlContent.Controls.Add(lblFileName);
            pnlContent.Controls.Add(btnLoadData);
            pnlContent.Controls.Add(dgvStudentList);
            pnlContent.Controls.Add(lblSubject);
            pnlContent.Controls.Add(txtSubjectCode);
            pnlContent.Controls.Add(btnCheckSubject);
            pnlContent.Controls.Add(lblSubjectInfo);
            pnlContent.Location = new Point(25, 119);
            pnlContent.Margin = new Padding(4);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1174, 600);
            pnlContent.TabIndex = 5;
            // 
            // picAvatar
            // 
            picAvatar.BorderStyle = BorderStyle.FixedSingle;
            picAvatar.Location = new Point(25, 25);
            picAvatar.Margin = new Padding(4);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(312, 312);
            picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar.TabIndex = 0;
            picAvatar.TabStop = false;
            // 
            // btnUpload
            // 
            btnUpload.Location = new Point(25, 362);
            btnUpload.Margin = new Padding(4);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(312, 44);
            btnUpload.TabIndex = 1;
            btnUpload.Text = "Upload giấy tờ";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // lblFileName
            // 
            lblFileName.Location = new Point(25, 419);
            lblFileName.Margin = new Padding(4, 0, 4, 0);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(312, 150);
            lblFileName.TabIndex = 2;
            lblFileName.Text = "Chưa nộp file nào";
            // 
            // btnLoadData
            // 
            btnLoadData.Location = new Point(375, 25);
            btnLoadData.Margin = new Padding(4);
            btnLoadData.Name = "btnLoadData";
            btnLoadData.Size = new Size(188, 44);
            btnLoadData.TabIndex = 3;
            btnLoadData.Text = "Load Data";
            btnLoadData.UseVisualStyleBackColor = true;
            btnLoadData.Click += btnLoadData_Click;
            // 
            // dgvStudentList
            // 
            dgvStudentList.AllowUserToAddRows = false;
            dgvStudentList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudentList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudentList.Location = new Point(375, 81);
            dgvStudentList.Margin = new Padding(4);
            dgvStudentList.Name = "dgvStudentList";
            dgvStudentList.ReadOnly = true;
            dgvStudentList.RowHeadersWidth = 62;
            dgvStudentList.Size = new Size(769, 256);
            dgvStudentList.TabIndex = 4;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(375, 372);
            lblSubject.Margin = new Padding(4, 0, 4, 0);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(117, 25);
            lblSubject.TabIndex = 5;
            lblSubject.Text = "Mã môn (SE):";
            // 
            // txtSubjectCode
            // 
            txtSubjectCode.Location = new Point(512, 368);
            txtSubjectCode.Margin = new Padding(4);
            txtSubjectCode.Name = "txtSubjectCode";
            txtSubjectCode.Size = new Size(199, 31);
            txtSubjectCode.TabIndex = 6;
            // 
            // btnCheckSubject
            // 
            btnCheckSubject.Location = new Point(731, 365);
            btnCheckSubject.Margin = new Padding(4);
            btnCheckSubject.Name = "btnCheckSubject";
            btnCheckSubject.Size = new Size(162, 40);
            btnCheckSubject.TabIndex = 7;
            btnCheckSubject.Text = "Kiểm tra môn";
            btnCheckSubject.UseVisualStyleBackColor = true;
            btnCheckSubject.Click += btnCheckSubject_Click;
            // 
            // lblSubjectInfo
            // 
            lblSubjectInfo.BackColor = Color.White;
            lblSubjectInfo.BorderStyle = BorderStyle.FixedSingle;
            lblSubjectInfo.Location = new Point(375, 419);
            lblSubjectInfo.Margin = new Padding(4, 0, 4, 0);
            lblSubjectInfo.Name = "lblSubjectInfo";
            lblSubjectInfo.Padding = new Padding(10);
            lblSubjectInfo.Size = new Size(768, 150);
            lblSubjectInfo.TabIndex = 8;
            lblSubjectInfo.Text = "Kết quả tra cứu sẽ hiện ở đây... (VD: PRJ301, DBI202, PRN212)";
            // 
            // dlgOpenFile
            // 
            dlgOpenFile.Filter = "All Files (*.*)|*.*|Images (*.jpg;*.png)|*.jpg;*.png|PDF (*.pdf)|*.pdf";
            // 
            // StudentManager
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1225, 750);
            Controls.Add(pnlContent);
            Controls.Add(btnLogout);
            Controls.Add(lblWelcome);
            Controls.Add(pnlLogin);
            Controls.Add(lblTitle);
            Controls.Add(picLogo);
            Margin = new Padding(4);
            Name = "StudentManager";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "(FAP) Student List";
            Load += StudentManager_Load;
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picLogo;
        private Label lblTitle;
        private Panel pnlLogin;
        private Label lblUser;
        private TextBox txtUsername;
        private Label lblPass;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblWelcome;
        private Button btnLogout;
        private Panel pnlContent;
        private PictureBox picAvatar;
        private Button btnUpload;
        private Label lblFileName;
        private Button btnLoadData;
        private DataGridView dgvStudentList;
        private Label lblSubject;
        private TextBox txtSubjectCode;
        private Button btnCheckSubject;
        private Label lblSubjectInfo;
        private OpenFileDialog dlgOpenFile;
    }
}