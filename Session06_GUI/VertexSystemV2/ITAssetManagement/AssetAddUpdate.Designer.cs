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
            lblLocation = new Label();
            txtLocation = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeader.Location = new Point(25, 18);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(345, 36);
            lblHeader.TabIndex = 13;
            lblHeader.Text = "ADD NEW | UPDATE ASSET";
            // 
            // lblAssetCode
            // 
            lblAssetCode.AutoSize = true;
            lblAssetCode.Font = new Font("Segoe UI", 10F);
            lblAssetCode.Location = new Point(25, 68);
            lblAssetCode.Name = "lblAssetCode";
            lblAssetCode.Size = new Size(113, 28);
            lblAssetCode.TabIndex = 12;
            lblAssetCode.Text = "Asset Code:";
            // 
            // txtAssetCode
            // 
            txtAssetCode.Font = new Font("Segoe UI", 10F);
            txtAssetCode.Location = new Point(150, 64);
            txtAssetCode.Name = "txtAssetCode";
            txtAssetCode.Size = new Size(220, 34);
            txtAssetCode.TabIndex = 1;
            // 
            // lblDeviceName
            // 
            lblDeviceName.AutoSize = true;
            lblDeviceName.Font = new Font("Segoe UI", 10F);
            lblDeviceName.Location = new Point(25, 114);
            lblDeviceName.Name = "lblDeviceName";
            lblDeviceName.Size = new Size(131, 28);
            lblDeviceName.TabIndex = 11;
            lblDeviceName.Text = "Device Name:";
            // 
            // txtDeviceName
            // 
            txtDeviceName.Font = new Font("Segoe UI", 10F);
            txtDeviceName.Location = new Point(150, 110);
            txtDeviceName.Name = "txtDeviceName";
            txtDeviceName.Size = new Size(220, 34);
            txtDeviceName.TabIndex = 2;
            // 
            // lblIpAddress
            // 
            lblIpAddress.AutoSize = true;
            lblIpAddress.Font = new Font("Segoe UI", 10F);
            lblIpAddress.Location = new Point(25, 160);
            lblIpAddress.Name = "lblIpAddress";
            lblIpAddress.Size = new Size(107, 28);
            lblIpAddress.TabIndex = 10;
            lblIpAddress.Text = "IP Address:";
            // 
            // txtIpAddress
            // 
            txtIpAddress.Font = new Font("Segoe UI", 10F);
            txtIpAddress.Location = new Point(150, 156);
            txtIpAddress.Name = "txtIpAddress";
            txtIpAddress.Size = new Size(220, 34);
            txtIpAddress.TabIndex = 3;
            // 
            // lblDeviceType
            // 
            lblDeviceType.AutoSize = true;
            lblDeviceType.Font = new Font("Segoe UI", 10F);
            lblDeviceType.Location = new Point(410, 68);
            lblDeviceType.Name = "lblDeviceType";
            lblDeviceType.Size = new Size(120, 28);
            lblDeviceType.TabIndex = 9;
            lblDeviceType.Text = "Device Type:";
            // 
            // cboDeviceType
            // 
            cboDeviceType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDeviceType.Font = new Font("Segoe UI", 10F);
            cboDeviceType.FormattingEnabled = true;
            cboDeviceType.Location = new Point(530, 64);
            cboDeviceType.Name = "cboDeviceType";
            cboDeviceType.Size = new Size(220, 36);
            cboDeviceType.TabIndex = 4;
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Font = new Font("Segoe UI", 10F);
            lblLocation.Location = new Point(410, 114);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(91, 28);
            lblLocation.TabIndex = 8;
            lblLocation.Text = "Location:";
            // 
            // txtLocation
            // 
            txtLocation.Font = new Font("Segoe UI", 10F);
            txtLocation.Location = new Point(530, 110);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(220, 34);
            txtLocation.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.Location = new Point(530, 162);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(104, 38);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.Location = new Point(646, 162);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(104, 38);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // AssetAddUpdate
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(775, 228);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtLocation);
            Controls.Add(lblLocation);
            Controls.Add(cboDeviceType);
            Controls.Add(lblDeviceType);
            Controls.Add(txtIpAddress);
            Controls.Add(lblIpAddress);
            Controls.Add(txtDeviceName);
            Controls.Add(lblDeviceName);
            Controls.Add(txtAssetCode);
            Controls.Add(lblAssetCode);
            Controls.Add(lblHeader);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AssetAddUpdate";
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
        private Label lblLocation;
        private TextBox txtLocation;
        private Button btnSave;
        private Button btnCancel;
    }
}