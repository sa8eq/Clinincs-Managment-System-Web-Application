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

        public async Task<ServiceResult<List<CMSEntities.Specialty>>> GetAllSpecialties(CancellationToken ct = default)
        {
            try
            {
                List<CMSEntities.Specialty> specialties = await _repo.GetAllSpecialties(ct);
                return ServiceResult<List<CMSEntities.Specialty>>.Success(specialties);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "SpecialtyServices.GetAllSpecialties Failed");
                return ServiceResult<List<CMSEntities.Specialty>>.Failure("An unexpected error occurred while retrieving specialties.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<int>> AddNewSpecialty(CMSEntities.Specialty specialty, CancellationToken ct = default)
        {
            if (specialty == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(specialty), "Specialty object is null"),
                    "SpecialtyServices.AddNewSpecialty: Validation failed (specialty is null)");
                return ServiceResult<int>.Failure("Specialty data is required.", enServiceErrorType.Validation);
            }

            if (!TryValidateAndNormalizeSpecialtyFields(specialty, nameof(AddNewSpecialty), out string validationError))
            {
                return ServiceResult<int>.Failure(validationError, enServiceErrorType.Validation);
            }

            try
            {
                int newId = await _repo.AddNewSpecialty(specialty, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewSpecialty"),
                        $"SpecialtyServices.AddNewSpecialty Failed to insert specialty (SpecialtyName = '{specialty.SpecialtyName}')");
                    return ServiceResult<int>.Failure("Failed to add the specialty.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<int>.Success(newId);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"SpecialtyServices.AddNewSpecialty Failed (SpecialtyName = '{specialty.SpecialtyName}')");
                return ServiceResult<int>.Failure("An unexpected error occurred while adding the specialty.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> UpdateSpecialty(CMSEntities.Specialty specialty, CancellationToken ct = default)
        {
            if (specialty == null || specialty.SpecialtyID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid specialty or SpecialtyID", nameof(specialty)),
                    $"SpecialtyServices.UpdateSpecialty: Validation failed (SpecialtyID = {specialty?.SpecialtyID}, SpecialtyName = '{specialty?.SpecialtyName}')");
                return ServiceResult.Failure("Valid specialty ID is required.", enServiceErrorType.Validation);
            }

            if (!TryValidateAndNormalizeSpecialtyFields(specialty, nameof(UpdateSpecialty), out string validationError))
            {
                return ServiceResult.Failure(validationError, enServiceErrorType.Validation);
            }

            try
            {
                var existingResult = await GetSpecialtyByID(specialty.SpecialtyID, ct);
                if (!existingResult.IsSuccess)
                {
                    return ServiceResult.Failure(existingResult.ErrorMessage, existingResult.ErrorType);
                }

                bool updated = await _repo.UpdateSpecialty(specialty, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to update specialty with ID {specialty.SpecialtyID}"),
                        $"SpecialtyServices.UpdateSpecialty: Repository returned false (SpecialtyID = {specialty.SpecialtyID})");
                    return ServiceResult.Failure($"Failed to update specialty with ID {specialty.SpecialtyID}.", enServiceErrorType.Unexpected);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"SpecialtyServices.UpdateSpecialty Failed (SpecialtyID = {specialty.SpecialtyID})");
                return ServiceResult.Failure("An unexpected error occurred while updating the specialty.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeleteSpecialty(int specialtyID, CancellationToken ct = default)
        {
            if (specialtyID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid SpecialtyID", nameof(specialtyID)),
                    $"SpecialtyServices.DeleteSpecialty: Validation failed (SpecialtyID = {specialtyID})");
                return ServiceResult.Failure("Specialty ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                var existingResult = await GetSpecialtyByID(specialtyID, ct);
                if (!existingResult.IsSuccess)
                {
                    return ServiceResult.Failure(existingResult.ErrorMessage, existingResult.ErrorType);
                }

                bool deleted = await _repo.DeleteSpecialty(existingResult.Data!.SpecialtyID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to delete specialty with ID {specialtyID}"),
                        $"SpecialtyServices.DeleteSpecialty: Repository returned false (SpecialtyID = {specialtyID})");
                    return ServiceResult.Failure($"Failed to delete specialty with ID {specialtyID}.", enServiceErrorType.Unexpected);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"SpecialtyServices.DeleteSpecialty Failed (SpecialtyID = {specialtyID})");
                return ServiceResult.Failure("An unexpected error occurred while deleting the specialty.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<CMSEntities.Specialty>> GetSpecialtyByID(int specialtyID, CancellationToken ct = default)
        {
            if (specialtyID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid SpecialtyID", nameof(specialtyID)),
                    $"SpecialtyServices.GetSpecialtyByID: Validation failed (SpecialtyID = {specialtyID})");
                return ServiceResult<CMSEntities.Specialty>.Failure("Specialty ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                CMSEntities.Specialty? specialty = await _repo.GetSpecialtyByID(specialtyID, ct);
                if (specialty == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Specialty with ID {specialtyID} was not found"),
                        $"SpecialtyServices.GetSpecialtyByID: Specialty not found (SpecialtyID = {specialtyID})");
                    return ServiceResult<CMSEntities.Specialty>.Failure($"Specialty with ID {specialtyID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<CMSEntities.Specialty>.Success(specialty);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"SpecialtyServices.GetSpecialtyByID Failed (SpecialtyID = {specialtyID})");
                return ServiceResult<CMSEntities.Specialty>.Failure("An unexpected error occurred while retrieving the specialty.", enServiceErrorType.Unexpected);
            }
        }

        private bool TryValidateAndNormalizeSpecialtyFields(CMSEntities.Specialty specialty, string operationName, out string errorMessage)
        {
            errorMessage = string.Empty;

            string normalizedName = specialty.SpecialtyName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(normalizedName) || normalizedName.Length > 100)
            {
                errorMessage = "Specialty name is required and must be 100 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("SpecialtyName is required and must be 100 characters or fewer.", nameof(specialty.SpecialtyName)),
                    $"SpecialtyServices.{operationName}: Validation failed (SpecialtyID = {specialty.SpecialtyID}, SpecialtyNameLength = {normalizedName.Length})");
                return false;
            }

            specialty.SpecialtyName = normalizedName;
            specialty.Description = string.IsNullOrWhiteSpace(specialty.Description)
                ? null
                : specialty.Description.Trim();

            return true;
        }
    }
}