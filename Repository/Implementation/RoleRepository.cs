using Domain.FlightDb;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Repository.Interface;

namespace Repository.Implementation
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ILogger<UserRepository> _logger;
        private readonly FlightDbContext _flightDbContext;
        public RoleRepository(ILogger<UserRepository> logger, FlightDbContext flightDbContext)
        {
            _logger = logger;
            _flightDbContext = flightDbContext;
        }

        /// <summary>
        /// Fetching the roleId by the role name
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        public async Task<Guid> GetRoleIdByRoleName(string roleName)
        {
            try
            {
                var role = await _flightDbContext.Roles.FirstOrDefaultAsync(r => r.Name == roleName);

                if (role != null)
                {
                    return role.Id;
                }
                else
                {
                    return Guid.Empty;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the RoleRepository while executing GetRoleByName function.");
                return Guid.Empty;
            }
        }
    }
}
