using CMSEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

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
                return await _dbcontext.Specialties
                    .AsNoTracking()
                    .ToListAsync(ct);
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
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(specialty)),
                    "Specialty object is null in SpecialtyRepo.AddNewSpecialty");
                return -1;
            }

            if (string.IsNullOrWhiteSpace(specialty.SpecialtyName))
            {
                _logger.LogToConsole(
                    new ArgumentException("SpecialtyName is required.", nameof(specialty.SpecialtyName)),
                    $"Invalid SpecialtyName in SpecialtyRepo.AddNewSpecialty (SpecialtyName = {specialty.SpecialtyName})");
                return -1;
            }

            try
            {
                specialty.SpecialtyName = specialty.SpecialtyName.Trim();
                specialty.Description = string.IsNullOrWhiteSpace(specialty.Description) ? null : specialty.Description.Trim();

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
                _logger.LogToConsole(
                    specialty == null
                        ? new ArgumentNullException(nameof(specialty))
                        : new ArgumentOutOfRangeException(nameof(specialty.SpecialtyID), specialty.SpecialtyID, "SpecialtyID must be greater than zero."),
                    $"Invalid Specialty data in SpecialtyRepo.UpdateSpecialty (SpecialtyID = {specialty?.SpecialtyID})");
                return false;
            }

            if (string.IsNullOrWhiteSpace(specialty.SpecialtyName))
            {
                _logger.LogToConsole(
                    new ArgumentException("SpecialtyName is required.", nameof(specialty.SpecialtyName)),
                    $"Invalid SpecialtyName in SpecialtyRepo.UpdateSpecialty (SpecialtyID = {specialty.SpecialtyID})");
                return false;
            }

            try
            {
                var existing = await _dbcontext.Specialties
                    .FirstOrDefaultAsync(s => s.SpecialtyID == specialty.SpecialtyID, ct);

                if (existing == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Specialty with ID {specialty.SpecialtyID} was not found."),
                        $"Specialty not found in SpecialtyRepo.UpdateSpecialty (SpecialtyID = {specialty.SpecialtyID})");
                    return false;
                }

                existing.SpecialtyName = specialty.SpecialtyName.Trim();
                existing.Description = string.IsNullOrWhiteSpace(specialty.Description) ? null : specialty.Description.Trim();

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
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(specialtyID), specialtyID, "SpecialtyID must be greater than zero."),
                    $"Invalid SpecialtyID in SpecialtyRepo.DeleteSpecialty (SpecialtyID = {specialtyID})");
                return false;
            }

            try
            {
                int rowEffected = await _dbcontext.Specialties
                    .Where(i => i.SpecialtyID == specialtyID)
                    .ExecuteDeleteAsync(ct);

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
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(specialtyID), specialtyID, "SpecialtyID must be greater than zero."),
                    $"Invalid SpecialtyID in SpecialtyRepo.GetSpecialtyByID (SpecialtyID = {specialtyID})");
                return null;
            }

            try
            {
                return await _dbcontext.Specialties
                    .AsNoTracking()
                    .FirstOrDefaultAsync(i => i.SpecialtyID == specialtyID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] SpecialtyRepo.GetSpecialtyByID(SpecialtyID = {specialtyID}) Failed");
                return null;
            }
        }
    }
}