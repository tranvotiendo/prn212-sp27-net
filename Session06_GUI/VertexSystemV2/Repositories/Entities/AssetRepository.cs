using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Entities
{
    public class AssetRepository
    {
        private ItassetManagementContext _context;

        public List<Asset> GetAll()
        {
            _context = new ItassetManagementContext();
            return _context.Assets.ToList();
        }

        public void Add(Asset asset)
        {
            _context = new ItassetManagementContext();
            _context.Assets.Add(asset);
            _context.SaveChanges();
        }

        public void Update(Asset asset)
        {
            _context = new ItassetManagementContext();
            _context.Assets.Update(asset);
            _context.SaveChanges();
        }

        public void Delete(Asset asset)
        {
            _context = new ItassetManagementContext();
            _context.Assets.Remove(asset);
            _context.SaveChanges();
        }
    }
}
