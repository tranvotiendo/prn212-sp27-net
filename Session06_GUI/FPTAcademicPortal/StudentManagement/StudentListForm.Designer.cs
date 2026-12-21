namespace StudentManagement
{
    partial class StudentListForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnLogin = new Button();
            btnUpload = new Button();
            btnLogout = new Button();
            dlgOpenFile = new OpenFileDialog();
            picAvatar = new PictureBox();
            lblFileName = new Label();
            pnlImage = new Panel();
            btnLoadData = new Button();
            dgvStudentList = new DataGridView();
            btnUploadImg = new Button();
            btnCalculate = new Button();
            lblSubject1 = new Label();
            lblSubject2 = new Label();
            txtPRJ301 = new TextBox();
            txtJPD123 = new TextBox();
            lblGrade = new Label();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            pnlImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).BeginInit();
            SuspendLayout();
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(48, 38);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(160, 43);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += Login;
            // 
            // btnUpload
            // 
            btnUpload.Location = new Point(48, 130);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(170, 42);
            btnUpload.TabIndex = 1;
            btnUpload.Text = "Upload Image";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += UploadImg;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(228, 38);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(160, 43);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += Logout;
            // 
            // dlgOpenFile
            // 
            dlgOpenFile.Filter = "JPEG Files|*.jpg;*.jpeg|PNG Files|*.png|All Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            // 
            // picAvatar
            // 
            picAvatar.AccessibleRole = AccessibleRole.None;
            picAvatar.BorderStyle = BorderStyle.Fixed3D;
            picAvatar.Location = new Point(12, 11);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(882, 668);
            picAvatar.SizeMode = PictureBoxSizeMode.AutoSize;
            picAvatar.TabIndex = 3;
            picAvatar.TabStop = false;
            // 
            // lblFileName
            // 
            lblFileName.AutoSize = true;
            lblFileName.Location = new Point(244, 139);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(0, 25);
            lblFileName.TabIndex = 4;
            // 
            // pnlImage
            // 
            pnlImage.AutoScroll = true;
            pnlImage.Controls.Add(picAvatar);
            pnlImage.Location = new Point(51, 208);
            pnlImage.Name = "pnlImage";
            pnlImage.Size = new Size(915, 697);
            pnlImage.TabIndex = 5;
            // 
            // btnLoadData
            // 
            btnLoadData.Location = new Point(1101, 38);
            btnLoadData.Name = "btnLoadData";
            btnLoadData.Size = new Size(160, 43);
            btnLoadData.TabIndex = 6;
            btnLoadData.Text = "Load data";
            btnLoadData.UseVisualStyleBackColor = true;
            btnLoadData.Click += LoadData;
            // 
            // dgvStudentList
            // 
            dgvStudentList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudentList.Location = new Point(1101, 208);
            dgvStudentList.Name = "dgvStudentList";
            dgvStudentList.RowHeadersWidth = 62;
            dgvStudentList.Size = new Size(559, 239);
            dgvStudentList.TabIndex = 7;
            // 
            // btnUploadImg
            // 
            btnUploadImg.Location = new Point(228, 130);
            btnUploadImg.Name = "btnUploadImg";
            btnUploadImg.Size = new Size(160, 42);
            btnUploadImg.TabIndex = 8;
            btnUploadImg.Text = "Show Image";
            btnUploadImg.UseVisualStyleBackColor = true;
            btnUploadImg.Click += btnUploadImg_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(1304, 680);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(160, 43);
            btnCalculate.TabIndex = 2;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += CalculateGPA;
            // 
            // lblSubject1
            // 
            lblSubject1.AutoSize = true;
            lblSubject1.Location = new Point(1108, 525);
            lblSubject1.Name = "lblSubject1";
            lblSubject1.Size = new Size(171, 25);
            lblSubject1.TabIndex = 10;
            lblSubject1.Text = "Enter PRJ301 Grade:";
            // 
            // lblSubject2
            // 
            lblSubject2.AutoSize = true;
            lblSubject2.Location = new Point(1108, 599);
            lblSubject2.Name = "lblSubject2";
            lblSubject2.Size = new Size(172, 25);
            lblSubject2.TabIndex = 11;
            lblSubject2.Text = "Enter JPD123 Grade:";
            // 
            // txtPRJ301
            // 
            txtPRJ301.Location = new Point(1304, 522);
            txtPRJ301.Name = "txtPRJ301";
            txtPRJ301.Size = new Size(150, 31);
            txtPRJ301.TabIndex = 0;
            // 
            // txtJPD123
            // 
            txtJPD123.Location = new Point(1304, 599);
            txtJPD123.Name = "txtJPD123";
            txtJPD123.Size = new Size(150, 31);
            txtJPD123.TabIndex = 1;
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.BackColor = SystemColors.ActiveCaption;
            lblGrade.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGrade.Location = new Point(1125, 762);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(0, 25);
            lblGrade.TabIndex = 14;
            // 
            // StudentListForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1737, 969);
            Controls.Add(lblGrade);
            Controls.Add(txtJPD123);
            Controls.Add(txtPRJ301);
            Controls.Add(lblSubject2);
            Controls.Add(lblSubject1);
            Controls.Add(btnCalculate);
            Controls.Add(btnUploadImg);
            Controls.Add(dgvStudentList);
            Controls.Add(btnLoadData);
            Controls.Add(pnlImage);
            Controls.Add(lblFileName);
            Controls.Add(btnLogout);
            Controls.Add(btnUpload);
            Controls.Add(btnLogin);
            Name = "StudentListForm";
            Text = "(FAP) Student List";
            Load += Student_Load;
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            pnlImage.ResumeLayout(false);
            pnlImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogin;
        private Button btnUpload;
        private Button btnLogout;
        private OpenFileDialog dlgOpenFile;
        private PictureBox picAvatar;
        private Label lblFileName;
        private Panel pnlImage;
        private Button btnLoadData;
        private DataGridView dgvStudentList;
        private Button btnUploadImg;
        private Button btnCalculate;
        private Label lblSubject1;
        private Label lblSubject2;
        private TextBox txtPRJ301;
        private TextBox txtJPD123;
        private Label lblGrade;
    }
}
