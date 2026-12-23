using System;
using System.Collections.Generic;

namespace Repositories.Entities;

public partial class Asset
{
    public int Id { get; set; }

    public string AssetCode { get; set; } = null!;

    public string DeviceName { get; set; } = null!;

    public string? IpAddress { get; set; }

    public int DeviceTypeId { get; set; }

    public string Location { get; set; } = null!;

    public virtual AssetType DeviceType { get; set; } = null!;
}
