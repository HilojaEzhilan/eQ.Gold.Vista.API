using System;
using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace eQ.Gold.Vista.API.Services
{
    public interface ILoginService
    {
        Task<LoginResponse> AuthenticateAsync(LoginRequest request);
    }

    public class LoginService : ILoginService
    {
        private readonly IUserRepository _userRepository;
        private readonly GoldVistaDbContext _dbContext;

        public LoginService(IUserRepository userRepository, GoldVistaDbContext dbContext)
        {
            _userRepository = userRepository;
            _dbContext = dbContext;
        }

        public async Task<LoginResponse> AuthenticateAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByUserNameAsync(request.Username);

            if (user == null || !user.UsrIsActive || !user.UsrActive)
            {
                throw new ArgumentException("Invalid username or password.");
            }

            if (!string.Equals(user.UsrPassword, request.Password, StringComparison.Ordinal))
            {
                throw new ArgumentException("Invalid username or password.");
            }

            var roles = await (from urm in _dbContext.UserRoleMappings
                               join urr in _dbContext.UserRoles on urm.UrmUserRoleId equals urr.UrrId
                               where urm.UrmUserId == user.UsrId
                                  && urm.UrmIsActive
                                  && urm.UrmActive
                                  && urr.UrrIsActive
                                  && urr.UrrActive
                               select urr.UrrName)
                .Distinct()
                .ToListAsync();

            return new LoginResponse
            {
                UserId = user.UsrId,
                Username = user.UsrName,
                Email = user.UsrEmail,
                Mobile = user.UsrMobile,
                IsApprover = user.UsrIsApprover ?? false,
                UserType = user.UsrType,
                BranchId = user.UsrBranchId,
                Roles = roles
            };
        }
    }
}
