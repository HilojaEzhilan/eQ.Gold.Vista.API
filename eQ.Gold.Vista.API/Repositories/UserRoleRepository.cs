using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;

namespace eQ.Gold.Vista.API.Repositories
{
    public interface IUserRoleRepository : IRepository<UserRole>
    {
    }

    public class UserRoleRepository : BaseRepository<UserRole>, IUserRoleRepository
    {
        public UserRoleRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<UserRole?> GetByIdAsync(int id)
        {
            return await _db.Set<UserRole>().FindAsync(id);
        }

        public override int GetLastedRecordNumber()
        {
            return _db.Set<UserRole>().Select(x => x.UrrId).DefaultIfEmpty().Max();
        }
    }
}
