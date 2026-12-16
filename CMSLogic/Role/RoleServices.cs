using CMSData.Repos.Roles;
using CMSEntities;
using System;
using System.Collections.Generic;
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
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<ServiceResult<Role>> GetRoleByID(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(id), "RoleID must be greater than zero"),
                    $"RoleServices.GetRoleByID: Invalid RoleID = {id}");
                return ServiceResult<Role>.Failure("Role ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                Role? role = await _repo.GetRoleByID(id, ct);
                if (role == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Role with ID {id} was not found"),
                        $"RoleServices.GetRoleByID: RoleID = {id} not found");
                    return ServiceResult<Role>.Failure($"Role with ID {id} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Role>.Success(role);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"RoleServices.GetRoleByID(RoleID = {id}) Failed");
                return ServiceResult<Role>.Failure("An unexpected error occurred while retrieving the role.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<Role>>> GetAllRoles(CancellationToken ct = default)
        {
            try
            {
                List<Role> roles = await _repo.GetAllRoles(ct);
                return ServiceResult<List<Role>>.Success(roles);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "RoleServices.GetAllRoles Failed");
                return ServiceResult<List<Role>>.Failure("An unexpected error occurred while retrieving roles.", enServiceErrorType.Unexpected);
            }
        }
    }
}