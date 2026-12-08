using CMSData.Repos.Specialty;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.Specialty
{
    public class SpecialtyServices
    {
        private readonly SpecialtyRepo _repo;
        private readonly clsConsoleLogger _logger;

        public SpecialtyServices(SpecialtyRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<List<CMSEntities.Specialty>?> GetAllSpecialties(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllSpecialties(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "SpecialtyServices.GetAllSpecialties Failed");
                return null;
            }
        }

        public async Task<int> AddNewSpecialty(CMSEntities.Specialty specialty, CancellationToken ct = default)
        {
            if (specialty == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(specialty), "Specialty object is null"),
                    "SpecialtyServices.AddNewSpecialty: Validation failed (specialty is null)");
                return -1;
            }

            try
            {
                specialty.SpecialtyName = specialty.SpecialtyName?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(specialty.SpecialtyName))
                {
                    _logger.LogToConsole(
                        new ArgumentException("SpecialtyName is empty or whitespace", nameof(specialty.SpecialtyName)),
                        $"SpecialtyServices.AddNewSpecialty: Validation failed (SpecialtyID = {specialty.SpecialtyID}, SpecialtyName = '{specialty.SpecialtyName}')");
                    return -1;
                }

                return await _repo.AddNewSpecialty(specialty, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"SpecialtyServices.AddNewSpecialty Failed (SpecialtyName = '{specialty.SpecialtyName}')");
                return -1;
            }
        }

        public async Task<bool> UpdateSpecialty(CMSEntities.Specialty specialty, CancellationToken ct = default)
        {
            if (specialty == null || specialty.SpecialtyID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid specialty or SpecialtyID", nameof(specialty)),
                    $"SpecialtyServices.UpdateSpecialty: Validation failed (SpecialtyID = {specialty?.SpecialtyID}, SpecialtyName = '{specialty?.SpecialtyName}')");
                return false;
            }

            try
            {
                string normalizedName = specialty.SpecialtyName?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(normalizedName))
                {
                    _logger.LogToConsole(
                        new ArgumentException("SpecialtyName is empty or whitespace", nameof(specialty.SpecialtyName)),
                        $"SpecialtyServices.UpdateSpecialty: Validation failed (SpecialtyID = {specialty.SpecialtyID}, SpecialtyName = '{specialty.SpecialtyName}')");
                    return false;
                }

                var existingSpecialty = await GetSpecialtyByID(specialty.SpecialtyID, ct);
                if (existingSpecialty == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Specialty with ID {specialty.SpecialtyID} was not found"),
                        $"SpecialtyServices.UpdateSpecialty: Specialty not found (SpecialtyID = {specialty.SpecialtyID})");
                    return false;
                }


                return await _repo.UpdateSpecialty(specialty, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"SpecialtyServices.UpdateSpecialty Failed (SpecialtyID = {specialty.SpecialtyID})");
                return false;
            }
        }

        public async Task<bool> DeleteSpecialty(int specialtyID, CancellationToken ct = default)
        {
            if (specialtyID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid SpecialtyID", nameof(specialtyID)),
                    $"SpecialtyServices.DeleteSpecialty: Validation failed (SpecialtyID = {specialtyID})");
                return false;
            }

            try
            {
                CMSEntities.Specialty? spec = await GetSpecialtyByID(specialtyID, ct);
                if (spec == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Specialty with ID {specialtyID} was not found"),
                        $"SpecialtyServices.DeleteSpecialty: Specialty not found (SpecialtyID = {specialtyID})");
                    return false;
                }

                return await _repo.DeleteSpecialty(spec.SpecialtyID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"SpecialtyServices.DeleteSpecialty Failed (SpecialtyID = {specialtyID})");
                return false;
            }
        }

        public async Task<CMSEntities.Specialty?> GetSpecialtyByID(int specialtyID, CancellationToken ct = default)
        {
            if (specialtyID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid SpecialtyID", nameof(specialtyID)),
                    $"SpecialtyServices.GetSpecialtyByID: Validation failed (SpecialtyID = {specialtyID})");
                return null;
            }

            try
            {
                return await _repo.GetSpecialtyByID(specialtyID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"SpecialtyServices.GetSpecialtyByID Failed (SpecialtyID = {specialtyID})");
                return null;
            }
        }
    }
}