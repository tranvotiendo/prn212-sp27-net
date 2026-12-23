namespace ITAssetManagement
{
    partial class AssetAddUpdate
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblHeader = new Label();
            lblAssetCode = new Label();
            txtAssetCode = new TextBox();
            lblDeviceName = new Label();
            txtDeviceName = new TextBox();
            lblIpAddress = new Label();
            txtIpAddress = new TextBox();
            lblDeviceType = new Label();
            cboDeviceType = new ComboBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblLocation = new Label();
            txtLocation = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeader.Location = new Point(28, 20);
            lblHeader.Margin = new Padding(4, 0, 4, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(243, 25);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "ADD NEW | UPDATE ASSET";
            // 
            // lblAssetCode
            // 
            lblAssetCode.AutoSize = true;
            lblAssetCode.Location = new Point(28, 70);
            lblAssetCode.Margin = new Padding(4, 0, 4, 0);
            lblAssetCode.Name = "lblAssetCode";
            lblAssetCode.Size = new Size(106, 25);
            lblAssetCode.TabIndex = 1;
            lblAssetCode.Text = "Asset Code:";
            // 
            // txtAssetCode
            // 
            txtAssetCode.Location = new Point(160, 66);
            txtAssetCode.Margin = new Padding(4);
            txtAssetCode.Name = "txtAssetCode";
            txtAssetCode.Size = new Size(270, 31);
            txtAssetCode.TabIndex = 2;
            // 
            // lblDeviceName
            // 
            lblDeviceName.AutoSize = true;
            lblDeviceName.Location = new Point(28, 120);
            lblDeviceName.Margin = new Padding(4, 0, 4, 0);
            lblDeviceName.Name = "lblDeviceName";
            lblDeviceName.Size = new Size(120, 25);
            lblDeviceName.TabIndex = 3;
            lblDeviceName.Text = "Device Name:";
            // 
            // txtDeviceName
            // 
            txtDeviceName.Location = new Point(160, 116);
            txtDeviceName.Margin = new Padding(4);
            txtDeviceName.Name = "txtDeviceName";
            txtDeviceName.Size = new Size(270, 31);
            txtDeviceName.TabIndex = 4;
            // 
            // lblIpAddress
            // 
            lblIpAddress.AutoSize = true;
            lblIpAddress.Location = new Point(28, 170);
            lblIpAddress.Margin = new Padding(4, 0, 4, 0);
            lblIpAddress.Name = "lblIpAddress";
            lblIpAddress.Size = new Size(101, 25);
            lblIpAddress.TabIndex = 5;
            lblIpAddress.Text = "IP Address:";
            // 
            // txtIpAddress
            // 
            txtIpAddress.Location = new Point(160, 166);
            txtIpAddress.Margin = new Padding(4);
            txtIpAddress.Name = "txtIpAddress";
            txtIpAddress.Size = new Size(270, 31);
            txtIpAddress.TabIndex = 6;
            // 
            // lblDeviceType
            // 
            lblDeviceType.AutoSize = true;
            lblDeviceType.Location = new Point(28, 220);
            lblDeviceType.Margin = new Padding(4, 0, 4, 0);
            lblDeviceType.Name = "lblDeviceType";
            lblDeviceType.Size = new Size(110, 25);
            lblDeviceType.TabIndex = 7;
            lblDeviceType.Text = "Device Type:";
            // 
            // cboDeviceType
            // 
            cboDeviceType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDeviceType.FormattingEnabled = true;
            cboDeviceType.Location = new Point(160, 216);
            cboDeviceType.Margin = new Padding(4);
            cboDeviceType.Name = "cboDeviceType";
            cboDeviceType.Size = new Size(270, 33);
            cboDeviceType.TabIndex = 8;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(28, 270);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(64, 25);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Status:";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(160, 266);
            cboStatus.Margin = new Padding(4);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(270, 33);
            cboStatus.TabIndex = 10;
            cboStatus.Items.AddRange(new object[] { "In Use", "Available", "Maintenance", "Broken" });
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(28, 320);
            lblLocation.Margin = new Padding(4, 0, 4, 0);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(83, 25);
            lblLocation.TabIndex = 11;
            lblLocation.Text = "Location:";
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(160, 316);
            txtLocation.Margin = new Padding(4);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(270, 31);
            txtLocation.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(160, 375);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(128, 42);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(302, 375);
            btnCancel.Margin = new Padding(4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(128, 42);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // AssetForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(465, 445);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtLocation);
            Controls.Add(lblLocation);
            Controls.Add(cboStatus);
            Controls.Add(lblStatus);
            Controls.Add(cboDeviceType);
            Controls.Add(lblDeviceType);
            Controls.Add(txtIpAddress);
            Controls.Add(lblIpAddress);
            Controls.Add(txtDeviceName);
            Controls.Add(lblDeviceName);
            Controls.Add(txtAssetCode);
            Controls.Add(lblAssetCode);
            Controls.Add(lblHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AssetForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add | Update Asset";
            Load += AssetForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeader;
        private Label lblAssetCode;
        private TextBox txtAssetCode;
        private Label lblDeviceName;
        private TextBox txtDeviceName;
        private Label lblIpAddress;
        private TextBox txtIpAddress;
        private Label lblDeviceType;
        private ComboBox cboDeviceType;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Label lblLocation;
        private TextBox txtLocation;
        private Button btnSave;
        private Button btnCancel;
    }


}