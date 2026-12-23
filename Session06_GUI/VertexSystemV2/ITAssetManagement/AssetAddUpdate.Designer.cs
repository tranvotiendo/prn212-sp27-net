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
            Font baseFont = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);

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
            lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            lblHeader.Location = new Point(25, 18);
            lblHeader.Name = "lblHeader";
            lblHeader.Text = "ADD NEW | UPDATE ASSET";

            // 
            // Left Column: Asset Code, Device Name, IP Address
            // 
            lblAssetCode.AutoSize = true;
            lblAssetCode.Font = baseFont;
            lblAssetCode.Location = new Point(25, 68);
            lblAssetCode.Name = "lblAssetCode";
            lblAssetCode.Text = "Asset Code:";

            txtAssetCode.Font = baseFont;
            txtAssetCode.Location = new Point(150, 64);
            txtAssetCode.Name = "txtAssetCode";
            txtAssetCode.Size = new Size(220, 29);
            txtAssetCode.TabIndex = 1;

            lblDeviceName.AutoSize = true;
            lblDeviceName.Font = baseFont;
            lblDeviceName.Location = new Point(25, 114);
            lblDeviceName.Name = "lblDeviceName";
            lblDeviceName.Text = "Device Name:";

            txtDeviceName.Font = baseFont;
            txtDeviceName.Location = new Point(150, 110);
            txtDeviceName.Name = "txtDeviceName";
            txtDeviceName.Size = new Size(220, 29);
            txtDeviceName.TabIndex = 2;

            lblIpAddress.AutoSize = true;
            lblIpAddress.Font = baseFont;
            lblIpAddress.Location = new Point(25, 160);
            lblIpAddress.Name = "lblIpAddress";
            lblIpAddress.Text = "IP Address:";

            txtIpAddress.Font = baseFont;
            txtIpAddress.Location = new Point(150, 156);
            txtIpAddress.Name = "txtIpAddress";
            txtIpAddress.Size = new Size(220, 29);
            txtIpAddress.TabIndex = 3;

            // 
            // Right Column: Device Type, Location
            // 
            lblDeviceType.AutoSize = true;
            lblDeviceType.Font = baseFont;
            lblDeviceType.Location = new Point(410, 68);
            lblDeviceType.Name = "lblDeviceType";
            lblDeviceType.Text = "Device Type:";

            cboDeviceType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDeviceType.Font = baseFont;
            cboDeviceType.FormattingEnabled = true;
            cboDeviceType.Location = new Point(530, 64);
            cboDeviceType.Name = "cboDeviceType";
            cboDeviceType.Size = new Size(220, 31);
            cboDeviceType.TabIndex = 4;

            lblLocation.AutoSize = true;
            lblLocation.Font = baseFont;
            lblLocation.Location = new Point(410, 114);
            lblLocation.Name = "lblLocation";
            lblLocation.Text = "Location:";

            txtLocation.Font = baseFont;
            txtLocation.Location = new Point(530, 110);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(220, 29);
            txtLocation.TabIndex = 5;

            // 
            // Action Buttons: Save, Cancel
            // 
            btnSave.Font = baseFont;
            btnSave.Location = new Point(530, 162);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(104, 38);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            //btnSave.Click += btnSave_Click;

            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Font = baseFont;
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
            AutoScaleDimensions = new SizeF(8F, 20F);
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
            Font = baseFont;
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