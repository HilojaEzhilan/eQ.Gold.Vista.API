using System.Threading.Tasks;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace eQ.Gold.Vista.API.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByUserNameAsync(string userName);
    }

    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<User?> GetByIdAsync(int id)
        {
            return await _db.Set<User>().FindAsync(id);
        }

        public async Task<User?> GetByUserNameAsync(string userName)
        {
            return await _db.Set<User>()
                .FirstOrDefaultAsync(u => u.UsrName == userName);
        }
    }
}
