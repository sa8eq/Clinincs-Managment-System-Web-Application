using CMSData.Repos.Roles;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;


namespace CMSLogic.Roles
{
    public class RoleServices
    {
        private readonly RoleRepo _repo; 
        private readonly clsConsoleLogger _logger;

        public RoleServices(RoleRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<Role?> GetRoleByID(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(id), "RoleID must be greater than zero"),
                    $"RoleServices.GetRoleByID: Invalid RoleID = {id}");
                return null;
            }

            try
            {
                CMSEntities.Role? role = await _repo.GetRoleByID(id, ct);
                if (role == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Role with ID {id} was not found"),
                        $"RoleServices.GetRoleByID: RoleID = {id} not found");
                }
                return role;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"RoleServices.GetRoleByID(RoleID = {id}) Failed");
                return null;
            }
        }

        public async Task<List<Role>> GetAllRoles(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllRoles(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "RoleServices.GetAllRows Failed");
                return new List<Role>();
            }
        }
    }
}