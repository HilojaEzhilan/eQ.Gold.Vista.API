using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;

namespace eQ.Gold.Vista.API.Repositories
{
    public interface ITaxRepository : IRepository<Tax>
    {
    }

    public class TaxRepository : BaseRepository<Tax>, ITaxRepository
    {
        public TaxRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<Tax?> GetByIdAsync(int id)
        {
            return await _db.Set<Tax>().FindAsync(id);
        }

        public override int GetLastedRecordNumber()
        {
            return _db.Set<Tax>().Select(x => x.TaxId).DefaultIfEmpty().Max();
        }
    }
}
