using Repositories.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AssetService
    {
        private AssetRepository _repo = new();

        public List<Asset> GetAllAssets()
        {
            return _repo.GetAll();
        }

        public void AddAsset(Asset asset)
        {
            _repo.Add(asset);
        }

        public void UpdateAsset(Asset asset)
        {
            _repo.Update(asset);
        }

        public void DeleteAsset(Asset asset)
        {
            _repo.Delete(asset);
        }
    }
}
