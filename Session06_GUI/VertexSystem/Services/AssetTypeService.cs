using Repositories.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AssetTypeService
    {
        private List<AssetType> _assetTypes;
        private int _nextId = 1;

        public AssetTypeService()
        {
            _assetTypes = new List<AssetType>();
            LoadData();
        }

        private void LoadData()
        {
            Add(new AssetType { Code = "PC", Name = "PC" });
            Add(new AssetType { Code = "LAPTOP", Name = "Laptop" });
            Add(new AssetType { Code = "PRINTER", Name = "Printer" });
            Add(new AssetType { Code = "NET_DEV", Name = "Router / Switch" });
            Add(new AssetType { Code = "SERVER", Name = "Server" });
        }

        private void Add(AssetType item)
        {
            item.Id = _nextId++;
            _assetTypes.Add(item);
        }

        public List<AssetType> GetAll()
        {
            return _assetTypes;
        }
    }
}
