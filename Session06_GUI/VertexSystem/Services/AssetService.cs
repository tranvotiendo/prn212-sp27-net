using ITAssetManagement.Entities;

namespace Services
{
    public class AssetService
    {
        private List<Asset> _assets;
        private int _nextId = 1;

        public AssetService() { 
            _assets = new List<Asset>();
            LoadData();
        }


        private void LoadData()
        {
            Add(new Asset
            {
                AssetCode = "PC-001",
                DeviceName = "PC-ACCOUNTING-01",
                IpAddress = "192.168.10.11",
                DeviceTypeId = 1,
                Status = "In Use",
                Location = "Accounting Department"
            });

            Add(new Asset
            {
                AssetCode = "PC-002",
                DeviceName = "PC-WAREHOUSE-01",
                IpAddress = "192.168.10.12",
                DeviceTypeId = 1,
                Status = "Available",
                Location = "Warehouse"
            });

            // Laptops
            Add(new Asset
            {
                AssetCode = "LAP-001",
                DeviceName = "LAP-IT-01",
                IpAddress = "192.168.10.21",
                DeviceTypeId = 2,
                Status = "In Use",
                Location = "IT Department"
            });

            Add(new Asset
            {
                AssetCode = "LAP-002",
                DeviceName = "LAP-MANAGER-01",
                IpAddress = "192.168.10.22",
                DeviceTypeId = 2,
                Status = "In Use",
                Location = "Management Office"
            });

            // Printers
            Add(new Asset
            {
                AssetCode = "PRN-001",
                DeviceName = "CANON-LBP-01",
                IpAddress = "192.168.10.50",
                DeviceTypeId = 3,
                Status = "In Use",
                Location = "Accounting Department"
            });

            Add(new Asset
            {
                AssetCode = "PRN-002",
                DeviceName = "HP-LASERJET-01",
                IpAddress = "192.168.10.51",
                DeviceTypeId = 3,
                Status = "Maintenance",
                Location = "Second Floor"
            });

            // Mobile Phones
            Add(new Asset
            {
                AssetCode = "PH-001",
                DeviceName = "IPHONE-IT-01",
                IpAddress = "192.168.10.61",
                DeviceTypeId = 4,
                Status = "In Use",
                Location = "IT Department"
            });

            Add(new Asset
            {
                AssetCode = "PH-002",
                DeviceName = "SAMSUNG-MANAGER-01",
                IpAddress = "192.168.1.5",
                DeviceTypeId = 4,
                Status = "Available",
                Location = "Management Office"
            });

            // Network Devices
            Add(new Asset
            {
                AssetCode = "SW-001",
                DeviceName = "CORE-SWITCH-01",
                IpAddress = "192.168.10.1",
                DeviceTypeId = 5,
                Status = "In Use",
                Location = "Server Room"
            });

            Add(new Asset
            {
                AssetCode = "RTR-001",
                DeviceName = "MAIN-ROUTER-01",
                IpAddress = "192.168.10.254",
                DeviceTypeId = 6,
                Status = "In Use",
                Location = "Server Room"
            });

            // Other Devices
            Add(new Asset
            {
                AssetCode = "CAM-001",
                DeviceName = "IP-CAMERA-01",
                IpAddress = "192.168.10.80",
                DeviceTypeId = 7,
                Status = "In Use",
                Location = "Main Entrance"
            });
        }


        private void Add(Asset asset)
        {
            asset.Id = _nextId++;
            asset.CreatedAt = DateTime.Now;
            asset.UpdatedAt = null;
            _assets.Add(asset);
        }

        public List<Asset> GetAll()
        {
            return _assets;
        }
    }
}
