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
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            SuspendLayout();
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(48, 38);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(181, 72);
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
            btnLogout.Location = new Point(268, 38);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(173, 72);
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
            picAvatar.BorderStyle = BorderStyle.Fixed3D;
            picAvatar.Location = new Point(48, 189);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(595, 227);
            picAvatar.TabIndex = 3;
            picAvatar.TabStop = false;
            // 
            // lblFileName
            // 
            lblFileName.AutoSize = true;
            lblFileName.Location = new Point(244, 139);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(71, 25);
            lblFileName.TabIndex = 4;
            lblFileName.Text = "Image: ";
            // 
            // StudentListForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblFileName);
            Controls.Add(picAvatar);
            Controls.Add(btnLogout);
            Controls.Add(btnUpload);
            Controls.Add(btnLogin);
            Name = "StudentListForm";
            Text = "(FAP) Student List";
            Load += Student_Load;
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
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
    }
}
