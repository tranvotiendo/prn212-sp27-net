using System;
using System.Collections.Generic;

namespace Repositories.Entities;

public partial class AssetType
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
