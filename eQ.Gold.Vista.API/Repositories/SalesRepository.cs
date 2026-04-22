using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace eQ.Gold.Vista.API.Repositories
{
    public interface ISalesRepository : IRepository<salesHeader>
    {
    }

    public class salesRepository : BaseRepository<salesHeader>, ISalesRepository
    {
        public salesRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public async override Task<salesHeader?> GetByIdAsync(int id)
        {
            return await _db.Set<salesHeader>().FindAsync(id);
        }

        public override int GetLastedRecordNumber()
        {
            return _db.Set<salesHeader>().Select(i => i.sihNo).DefaultIfEmpty().Max();
        }
    }
}


