using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;

namespace eQ.Gold.Vista.API.Repositories
{
    public interface IPartyTypeRepository : IRepository<PartyType>
    {
    }

    public class PartyTypeRepository : BaseRepository<PartyType>, IPartyTypeRepository
    {
        public PartyTypeRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<PartyType?> GetByIdAsync(int id)
        {
            return await _db.Set<PartyType>().FindAsync(id);
        }

        public override int GetLastedRecordNumber()
        {
            return _db.Set<PartyType>().Select(x => x.PttId).DefaultIfEmpty().Max();
        }
    }
}
