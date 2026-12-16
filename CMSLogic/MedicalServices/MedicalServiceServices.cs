using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMSData.Repos.MedicalServices;
using CMSEntities;

namespace CMSLogic.MedicalServices
{
    public class MedicalServiceServices
    {
        private readonly MedicalServicesRepo _repo;
        private readonly clsConsoleLogger _logger;

        public MedicalServiceServices(MedicalServicesRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<ServiceResult<List<MedicalService>>> GetMedicalServicesBySpecialty(int? specialtyID, CancellationToken ct = default)
        {
            if (specialtyID.HasValue && specialtyID.Value <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(specialtyID), specialtyID, "SpecialtyID must be greater than zero when provided."),
                    $"Invalid SpecialtyID in MedicalServiceServices.GetMedicalServicesBySpecialty (SpecialtyID = {specialtyID})");
                return ServiceResult<List<MedicalService>>.Failure("Specialty ID must be greater than zero when provided.", enServiceErrorType.Validation);
            }

            try
            {
                List<MedicalService> services = await _repo.GetMedicalServicesBySpecialty(specialtyID, ct);
                return ServiceResult<List<MedicalService>>.Success(services);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicalServiceServices.GetMedicalServicesBySpecialty (SpecialtyID = {specialtyID})");
                return ServiceResult<List<MedicalService>>.Failure("An unexpected error occurred while retrieving medical services.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<MedicalService>> GetMedicalServiceByID(int servID, CancellationToken ct = default)
        {
            if (servID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(servID), servID, "ServiceID must be greater than zero."),
                    $"Invalid ServiceID in MedicalServiceServices.GetMedicalServiceByID (ServiceID = {servID})");
                return ServiceResult<MedicalService>.Failure("Service ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                MedicalService? service = await _repo.GetMedicalServiceByID(servID, ct);
                if (service == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"MedicalService with ID {servID} was not found"),
                        $"MedicalServiceServices.GetMedicalServiceByID: ServiceID = {servID} not found");
                    return ServiceResult<MedicalService>.Failure($"Medical service with ID {servID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<MedicalService>.Success(service);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicalServiceServices.GetMedicalServiceByID (ServiceID = {servID})");
                return ServiceResult<MedicalService>.Failure("An unexpected error occurred while retrieving the medical service.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<int>> AddNewMedicalService(MedicalService serv, CancellationToken ct = default)
        {
            if (!ValidateMedicalService(serv, isUpdate: false, out string validationError))
                return ServiceResult<int>.Failure(validationError, enServiceErrorType.Validation);

            try
            {
                serv.ServiceName = serv.ServiceName!.Trim();
                serv.Price = Math.Round(serv.Price, 2, MidpointRounding.AwayFromZero);

                int newId = await _repo.AddNewMedicalService(serv, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewMedicalService"),
                        "Failed to insert medical service in MedicalServiceServices.AddNewMedicalService");
                    return ServiceResult<int>.Failure("Failed to add the medical service.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<int>.Success(newId);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in MedicalServiceServices.AddNewMedicalService");
                return ServiceResult<int>.Failure("An unexpected error occurred while adding the medical service.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> UpdateMedicalService(MedicalService serv, CancellationToken ct = default)
        {
            if (!ValidateMedicalService(serv, isUpdate: true, out string validationError))
                return ServiceResult.Failure(validationError, enServiceErrorType.Validation);

            try
            {
                serv.ServiceName = serv.ServiceName!.Trim();
                serv.Price = Math.Round(serv.Price, 2, MidpointRounding.AwayFromZero);

                bool updated = await _repo.UpdateMedicalService(serv, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"MedicalService with ID {serv.ServiceID} was not found or could not be updated"),
                        $"MedicalServiceServices.UpdateMedicalService: Repository returned false for ServiceID = {serv.ServiceID}");
                    return ServiceResult.Failure($"Medical service with ID {serv.ServiceID} was not found or could not be updated.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicalServiceServices.UpdateMedicalService (ServiceID = {serv?.ServiceID})");
                return ServiceResult.Failure("An unexpected error occurred while updating the medical service.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeleteMedicalService(int servID, CancellationToken ct = default)
        {
            if (servID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(servID), servID, "ServiceID must be greater than zero."),
                    $"Invalid ServiceID in MedicalServiceServices.DeleteMedicalService (ServiceID = {servID})");
                return ServiceResult.Failure("Service ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                bool deleted = await _repo.DeleteMedicalService(servID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"MedicalService with ID {servID} was not found or could not be deleted"),
                        $"MedicalServiceServices.DeleteMedicalService: Repository returned false for ServiceID = {servID}");
                    return ServiceResult.Failure($"Medical service with ID {servID} was not found or could not be deleted.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicalServiceServices.DeleteMedicalService (ServiceID = {servID})");
                return ServiceResult.Failure("An unexpected error occurred while deleting the medical service.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<MedicalService>>> GetAllMedicalServices(CancellationToken ct = default)
        {
            try
            {
                List<MedicalService> services = await _repo.GetAllMedicalServices(ct);
                return ServiceResult<List<MedicalService>>.Success(services);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in MedicalServiceServices.GetAllMedicalServices");
                return ServiceResult<List<MedicalService>>.Failure("An unexpected error occurred while retrieving medical services.", enServiceErrorType.Unexpected);
            }
        }

        private bool ValidateMedicalService(MedicalService? serv, bool isUpdate, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (serv == null)
            {
                errorMessage = "Medical service data is required.";
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(serv)),
                    $"MedicalService object is null in MedicalServiceServices.{(isUpdate ? "UpdateMedicalService" : "AddNewMedicalService")}");
                return false;
            }

            if (isUpdate && serv.ServiceID <= 0)
            {
                errorMessage = "Service ID must be greater than zero.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(serv.ServiceID), serv.ServiceID, "ServiceID must be greater than zero."),
                    $"Invalid ServiceID in MedicalServiceServices.UpdateMedicalService (ServiceID = {serv.ServiceID})");
                return false;
            }

            string serviceName = serv.ServiceName?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(serviceName) || serviceName.Length > 100)
            {
                errorMessage = "Service name is required and must be 100 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("ServiceName is required and must be 100 characters or fewer.", nameof(serv.ServiceName)),
                    $"Invalid ServiceName in MedicalServiceServices (Length = {serviceName.Length})");
                return false;
            }

            if (serv.SpecialtyID.HasValue && serv.SpecialtyID.Value <= 0)
            {
                errorMessage = "Specialty ID must be greater than zero when provided.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(serv.SpecialtyID), serv.SpecialtyID, "SpecialtyID must be greater than zero when provided."),
                    $"Invalid SpecialtyID in MedicalServiceServices (SpecialtyID = {serv.SpecialtyID})");
                return false;
            }

            if (serv.Price < 0)
            {
                errorMessage = "Price cannot be negative.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(serv.Price), serv.Price, "Price cannot be negative."),
                    $"Invalid Price in MedicalServiceServices (Price = {serv.Price})");
                return false;
            }

            return true;
        }
    }
}