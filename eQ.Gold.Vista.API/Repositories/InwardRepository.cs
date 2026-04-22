using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace eQ.Gold.Vista.API.Repositories
{
    public interface IInwardRepository : IRepository<InwardHeader>
    {
    }

    public class InwardRepository : BaseRepository<InwardHeader>, IInwardRepository
    {
        public InwardRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public async override Task<InwardHeader?> GetByIdAsync(int id)
        {
            return await _db.Set<InwardHeader>().FindAsync(id);
        }

        public override int GetLastedRecordNumber()
        {
            return _db.Set<InwardHeader>().Select(i => i.IwhNo).DefaultIfEmpty().Max();
        }
    }
}


