using Repositories.Entities;
using Services;

namespace ITAssetManagement
{
    public partial class AssetAddUpdate : Form
    {
        public Asset SelectedAsset { get; set; } = null;
        public AssetAddUpdate()
        {
            InitializeComponent();
        }

        AssetService _assetService = new AssetService();
        AssetTypeService _assetTypeService = new AssetTypeService();

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AssetForm_Load(object sender, EventArgs e)
        {
            cboDeviceType.DataSource = _assetTypeService.GetAllAssetTypes().ToList();
            cboDeviceType.DisplayMember = "Name";
            cboDeviceType.ValueMember = "Id";

            if (SelectedAsset != null)
            {
                lblHeader.Text = "Update selected asset";
                txtAssetCode.Text = SelectedAsset.AssetCode;
                txtAssetCode.Enabled = false;
                txtDeviceName.Text = SelectedAsset.DeviceName;
                txtIpAddress.Text = SelectedAsset.IpAddress;
                cboDeviceType.SelectedValue = SelectedAsset.DeviceTypeId;
                txtLocation.Text = SelectedAsset.Location;
            }
            else
            {
                lblHeader.Text = "Create a new asset";
                txtAssetCode.Enabled = true; // Mở cho nhập ID mới
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Asset asset = new()
            {
                Id = SelectedAsset != null ? SelectedAsset.Id : 0,

                AssetCode = txtAssetCode.Text.Trim(),
                DeviceName = txtDeviceName.Text.Trim(),
                IpAddress = string.IsNullOrWhiteSpace(txtIpAddress.Text) ? null : txtIpAddress.Text.Trim(),
                DeviceTypeId = int.Parse(cboDeviceType.SelectedValue!.ToString()!),
                Location = txtLocation.Text.Trim()
            };

            AssetService service = new();

            if (SelectedAsset != null)
                service.UpdateAsset(asset); // Khác null -> Update
            else
                service.AddAsset(asset);    // Bằng null -> Add New

            this.Close();
        }
    }
}
