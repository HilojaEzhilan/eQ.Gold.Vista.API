using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;

namespace eQ.Gold.Vista.API.Repositories
{
    public interface ITaxTemplateRepository : IRepository<TaxTemplate>
    {
    }

    public class TaxTemplateRepository : BaseRepository<TaxTemplate>, ITaxTemplateRepository
    {
        public TaxTemplateRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<TaxTemplate?> GetByIdAsync(int id)
        {
            return await _db.Set<TaxTemplate>().FindAsync(id);
        }

        public override int GetLastedRecordNumber()
        {
            return _db.Set<TaxTemplate>().Select(x => x.TxtId).DefaultIfEmpty().Max();
        }
    }
}
