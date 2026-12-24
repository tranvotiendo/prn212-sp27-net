using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Entities
{
    public class AssetTypeRepository
    {
        private ItassetManagementContext _context;

        public List<AssetType> GetAll()
        {
            _context = new ItassetManagementContext();
            return _context.AssetTypes.ToList();
        }
    }
}
