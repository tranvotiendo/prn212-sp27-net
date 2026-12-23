namespace ITAssetManagement.Entities
{
    public class Asset
    {
        public int Id { get; set; }
        public string AssetCode { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string? IpAddress { get; set; }
        public int DeviceTypeId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}