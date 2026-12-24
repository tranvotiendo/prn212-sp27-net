using Repositories.Entities;
using Services;

namespace ITAssetManagement
{
    public partial class AssetManagementForm : Form
    {
        public AssetManagementForm()
        {
            InitializeComponent();
        }

        AssetService _assetService = new AssetService();
        AssetTypeService _assetTypeService = new AssetTypeService();
        private Asset _selected = null;

        private void AssetManagementForm_Load(object sender, EventArgs e)
        {
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AssetAddUpdate assetForm = new AssetAddUpdate();
            assetForm.ShowDialog();

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            var list = _assetService.GetAllAssets().ToList();
            dgvAssets.DataSource = null;
            dgvAssets.DataSource = list;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selected != null)
            {
                AssetAddUpdate assetForm = new AssetAddUpdate();
                assetForm.SelectedAsset = _selected;
                assetForm.ShowDialog();
            }
            else
            {
                MessageBox.Show(
                    "Please select a certain asset to edit.",
                    "Select one asset",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
                );
            }

        }

        private void dgvAssets_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAssets.SelectedRows.Count > 0)
            {
                var selectedRow = dgvAssets.SelectedRows[0];
                _selected = (Asset)selectedRow.DataBoundItem;
            }
            else
            {
                _selected = null;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selected != null)
            {
                _assetService.DeleteAsset(_selected);
            }
            else
            {
                MessageBox.Show(
                    "Please select a certain asset to delete.",
                    "Select one asset",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
                );
            }
        }
    }
}
