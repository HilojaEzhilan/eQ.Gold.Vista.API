using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;

namespace eQ.Gold.Vista.API.Repositories
{
    public interface IUserRoleMappingRepository : IRepository<UserRoleMapping>
    {
    }

    public class UserRoleMappingRepository : BaseRepository<UserRoleMapping>, IUserRoleMappingRepository
    {
        public UserRoleMappingRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<UserRoleMapping?> GetByIdAsync(int id)
        {
            return await _db.Set<UserRoleMapping>().FindAsync(id);
        }

        public override int GetLastedRecordNumber()
        {
            return _db.Set<UserRoleMapping>().Select(x => x.UrmId).DefaultIfEmpty().Max();
        }
    }
}
