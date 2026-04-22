using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;

namespace eQ.Gold.Vista.API.Repositories
{
    public interface ITaxGroupRepository : IRepository<TaxGroup>
    {
    }

    public class TaxGroupRepository : BaseRepository<TaxGroup>, ITaxGroupRepository
    {
        public TaxGroupRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<TaxGroup?> GetByIdAsync(int id)
        {
            return await _db.Set<TaxGroup>().FindAsync(id);
        }

        public override int GetLastedRecordNumber()
        {
            return _db.Set<TaxGroup>().Select(x => x.TxgId).DefaultIfEmpty().Max();
        }
    }
}
