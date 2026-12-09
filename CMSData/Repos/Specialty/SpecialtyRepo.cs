using CMSEntities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CMSData.Repos.Specialty
{
    public class SpecialtyRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;
        public SpecialtyRepo(CMSDbContext dbcontext, clsConsoleLogger logger)
        {
            _dbcontext = dbcontext;
            _logger = logger;
        }
        public async Task<List<CMSEntities.Specialty>?> GetAllSpecialties(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.Specialties.AsNoTracking().ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "[UnexpectedError] SpecialtyRepo.GetAllSpecialties Failed");
                return null;
            }
        }
        public async Task<int> AddNewSpecialty(CMSEntities.Specialty specialty, CancellationToken ct = default)
        {
            if (specialty == null)
            {
                return -1;
            }

            try
            {
                await _dbcontext.Specialties.AddAsync(specialty, ct);
                await _dbcontext.SaveChangesAsync(ct);
                return specialty.SpecialtyID > 0 ? specialty.SpecialtyID : -1;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] SpecialtyRepo.AddNewSpecialty(SpecialtyName = {specialty.SpecialtyName}) Failed");
                return -1;
            }
        }
        public async Task<bool> UpdateSpecialty(CMSEntities.Specialty specialty, CancellationToken ct = default)
        {
            if (specialty == null || specialty.SpecialtyID <= 0)
            {
                return false;
            }

            try
            {
                var existing = await _dbcontext.Specialties
            .FirstOrDefaultAsync(s => s.SpecialtyID == specialty.SpecialtyID, ct);

                if (existing == null)
                {
                    return false;
                }

                existing.Description = specialty.Description;

                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] SpecialtyRepo.UpdateSpecialty(SpecialtyID = {specialty.SpecialtyID}) Failed");
                return false;
            }
        }
        public async Task<bool> DeleteSpecialty(int specialtyID, CancellationToken ct = default)
        {
            if (specialtyID <= 0)
            {
                return false;
            }

            try
            {
                int rowEffected = await _dbcontext.Specialties.Where(i => i.SpecialtyID == specialtyID).ExecuteDeleteAsync(ct);
                return rowEffected > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] SpecialtyRepo.DeleteSpecialty(SpecialtyID = {specialtyID}) Failed");
                return false;
            }
        }
        public async Task<CMSEntities.Specialty?> GetSpecialtyByID(int specialtyID, CancellationToken ct = default)
        {
            if (specialtyID <= 0)
            {
                return null;
            }

            try
            {
                return await _dbcontext.Specialties.AsNoTracking().FirstOrDefaultAsync(i=>i.SpecialtyID==specialtyID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] SpecialtyRepo.GetSpecialtyID(SpecialtyID = {specialtyID}) Failed");
                return null;
            }
        }
    }
}
