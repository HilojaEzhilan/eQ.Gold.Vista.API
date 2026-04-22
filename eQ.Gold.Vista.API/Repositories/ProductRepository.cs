using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;


namespace eQ.Gold.Vista.API.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
    }

    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public async override Task<Product?> GetByIdAsync(int id)
        {
            return await _db.Set<Product>().FindAsync(id);
        }

        public override int GetLastedRecordNumber()
        {
            return _db.Set<Product>().Select(p => p.ProductId).DefaultIfEmpty().Max();
        }
    }
}
