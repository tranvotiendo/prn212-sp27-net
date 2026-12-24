namespace ITAssetManagement
{
    partial class AssetManagementForm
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
            lblTitle = new Label();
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
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvAssets = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvAssets).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(25, 19);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(252, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "IT ASSET & IP MANAGEMENT";
            // 
            // lblAssetCode
            // 
            lblAssetCode.AutoSize = true;
            lblAssetCode.Location = new Point(25, 69);
            lblAssetCode.Margin = new Padding(4, 0, 4, 0);
            lblAssetCode.Name = "lblAssetCode";
            lblAssetCode.Size = new Size(106, 25);
            lblAssetCode.TabIndex = 1;
            lblAssetCode.Text = "Asset Code:";
            // 
            // txtAssetCode
            // 
            txtAssetCode.Location = new Point(156, 65);
            txtAssetCode.Margin = new Padding(4);
            txtAssetCode.Name = "txtAssetCode";
            txtAssetCode.Size = new Size(224, 31);
            txtAssetCode.TabIndex = 2;
            // 
            // lblDeviceName
            // 
            lblDeviceName.AutoSize = true;
            lblDeviceName.Location = new Point(25, 119);
            lblDeviceName.Margin = new Padding(4, 0, 4, 0);
            lblDeviceName.Name = "lblDeviceName";
            lblDeviceName.Size = new Size(120, 25);
            lblDeviceName.TabIndex = 3;
            lblDeviceName.Text = "Device Name:";
            // 
            // txtDeviceName
            // 
            txtDeviceName.Location = new Point(156, 115);
            txtDeviceName.Margin = new Padding(4);
            txtDeviceName.Name = "txtDeviceName";
            txtDeviceName.Size = new Size(224, 31);
            txtDeviceName.TabIndex = 4;
            // 
            // lblIpAddress
            // 
            lblIpAddress.AutoSize = true;
            lblIpAddress.Location = new Point(25, 169);
            lblIpAddress.Margin = new Padding(4, 0, 4, 0);
            lblIpAddress.Name = "lblIpAddress";
            lblIpAddress.Size = new Size(101, 25);
            lblIpAddress.TabIndex = 5;
            lblIpAddress.Text = "IP Address:";
            // 
            // txtIpAddress
            // 
            txtIpAddress.Location = new Point(156, 165);
            txtIpAddress.Margin = new Padding(4);
            txtIpAddress.Name = "txtIpAddress";
            txtIpAddress.Size = new Size(224, 31);
            txtIpAddress.TabIndex = 6;
            // 
            // lblDeviceType
            // 
            lblDeviceType.AutoSize = true;
            lblDeviceType.Location = new Point(425, 69);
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
            cboDeviceType.Location = new Point(544, 65);
            cboDeviceType.Margin = new Padding(4);
            cboDeviceType.Name = "cboDeviceType";
            cboDeviceType.Size = new Size(224, 33);
            cboDeviceType.TabIndex = 8;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(425, 119);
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
            cboStatus.Items.AddRange(new object[] { "In Use", "Available", "Maintenance", "Broken" });
            cboStatus.Location = new Point(544, 115);
            cboStatus.Margin = new Padding(4);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(224, 33);
            cboStatus.TabIndex = 10;
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(425, 169);
            lblLocation.Margin = new Padding(4, 0, 4, 0);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(83, 25);
            lblLocation.TabIndex = 11;
            lblLocation.Text = "Location:";
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(544, 165);
            txtLocation.Margin = new Padding(4);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(224, 31);
            txtLocation.TabIndex = 12;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(812, 65);
            btnLoad.Margin = new Padding(4);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(138, 42);
            btnLoad.TabIndex = 13;
            btnLoad.Text = "Load data";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(962, 65);
            btnAdd.Margin = new Padding(4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(138, 42);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(812, 120);
            btnUpdate.Margin = new Padding(4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(138, 42);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(962, 120);
            btnDelete.Margin = new Padding(4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(138, 42);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(812, 175);
            btnClear.Margin = new Padding(4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(288, 40);
            btnClear.TabIndex = 17;
            btnClear.Text = "Clear Form";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(25, 240);
            lblSearch.Margin = new Padding(4, 0, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(147, 25);
            lblSearch.TabIndex = 18;
            lblSearch.Text = "Search Name/ IP:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(194, 235);
            txtSearch.Margin = new Padding(4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(324, 31);
            txtSearch.TabIndex = 19;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(531, 234);
            btnSearch.Margin = new Padding(4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(138, 38);
            btnSearch.TabIndex = 20;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvAssets
            // 
            dgvAssets.AllowUserToAddRows = false;
            dgvAssets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAssets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAssets.Location = new Point(25, 288);
            dgvAssets.Margin = new Padding(4);
            dgvAssets.Name = "dgvAssets";
            dgvAssets.ReadOnly = true;
            dgvAssets.RowHeadersWidth = 62;
            dgvAssets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAssets.Size = new Size(1075, 412);
            dgvAssets.TabIndex = 21;
            dgvAssets.SelectionChanged += dgvAssets_SelectionChanged;
            // 
            // AssetManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1125, 725);
            Controls.Add(dgvAssets);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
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
            Controls.Add(lblTitle);
            Margin = new Padding(4);
            Name = "AssetManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IT Asset & IP Management";
            Load += AssetManagementForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAssets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnLoadDataText(Button btn, string text)
        {
            btn.Text = text;
        }

        #endregion

        private Label lblTitle;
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
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvAssets;
    }
}