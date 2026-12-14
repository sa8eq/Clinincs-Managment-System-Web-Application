using CMSEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.Roles
{
    public class RoleRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public RoleRepo(CMSDbContext dbcontext, clsConsoleLogger logger)
        {
            _dbcontext = dbcontext;
            _logger = logger;
        }

        public async Task<Role?> GetRoleByID(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(id), id, "RoleID must be greater than zero."),
                    $"Invalid RoleID in RoleRepo.GetRoleByID (id = {id})");
                return null;
            }

            try
            {
                return await _dbcontext.Roles
                    .AsNoTracking()
                    .FirstOrDefaultAsync(i => i.RoleID == id, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"GetRoleByID Error for Getting Role With ID {id}");
                return null;
            }
        }

        public async Task<List<Role>> GetAllRoles(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.Roles
                    .AsNoTracking()
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "GetAllRoles Error for Getting All Roles");
                return new List<Role>();
            }
        }
    }
}