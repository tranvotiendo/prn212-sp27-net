using Repositories.Entities;

namespace ITAssetManagement
{
    public partial class AssetAddUpdate : Form
    {
        public Asset SelectedAsset { get; set; } = null;
        public AssetAddUpdate()
        {
            InitializeComponent();
        }

        //AssetService _assetService = new AssetService();
        //AssetTypeService _assetTypeService = new AssetTypeService();

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AssetForm_Load(object sender, EventArgs e)
        {
            //cboDeviceType.DataSource = _assetTypeService.GetAll().ToList();
            //cboDeviceType.DisplayMember = "Name";
            //cboDeviceType.ValueMember = "Id";

            //if (SelectedAsset != null)
            //{
            //    txtAssetCode.Text = SelectedAsset.AssetCode;
            //    txtDeviceName.Text = SelectedAsset.DeviceName;
            //    txtIpAddress.Text = SelectedAsset.IpAddress;
            //    cboStatus.SelectedItem = SelectedAsset.Status;
            //    cboDeviceType.SelectedValue = SelectedAsset.DeviceTypeId;
            //    txtLocation.Text = SelectedAsset.Location;

        }
    }
}
