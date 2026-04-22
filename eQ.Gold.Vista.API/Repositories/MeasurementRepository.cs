using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;

namespace eQ.Gold.Vista.API.Repositories
{
    public interface IMeasurementRepository : IRepository<Measurement>
    {
    }

    public class MeasurementRepository : BaseRepository<Measurement>, IMeasurementRepository
    {
        public MeasurementRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<Measurement?> GetByIdAsync(int id)
        {
            return await _db.Set<Measurement>().FindAsync(id);
        }

        public override int GetLastedRecordNumber()
        {
            return _db.Set<Measurement>().Select(m => m.MsrId).DefaultIfEmpty().Max();
        }
    }
}
