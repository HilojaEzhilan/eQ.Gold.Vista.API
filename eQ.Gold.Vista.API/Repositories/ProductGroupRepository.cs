using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;

namespace eQ.Gold.Vista.API.Repositories
{
    public interface IProductGroupRepository : IRepository<ProductGroup>
    {
    }

    public class ProductGroupRepository : BaseRepository<ProductGroup>, IProductGroupRepository
    {
        public ProductGroupRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public async override Task<ProductGroup?> GetByIdAsync(int id)
        {
            return await _db.Set<ProductGroup>().FindAsync(id);
        }

        public override int GetLastedRecordNumber()
        {
            return _db.Set<ProductGroup>().Select(pg => pg.ProductGroupId).DefaultIfEmpty().Max();
        }
    }
}
