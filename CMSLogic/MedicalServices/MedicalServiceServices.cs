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

        public async Task<List<MedicalService>?> GetMedicalServicesBySpecialty(int? specialtyID, CancellationToken ct = default)
        {
            if (specialtyID.HasValue && specialtyID.Value <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(specialtyID), specialtyID, "SpecialtyID must be greater than zero when provided."),
                    $"Invalid SpecialtyID in MedicalServiceServices.GetMedicalServicesBySpecialty (SpecialtyID = {specialtyID})");
                return null;
            }

            try
            {
                return await _repo.GetMedicalServicesBySpecialty(specialtyID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicalServiceServices.GetMedicalServicesBySpecialty (SpecialtyID = {specialtyID})");
                return null;
            }
        }

        public async Task<MedicalService?> GetMedicalServiceByID(int servID, CancellationToken ct = default)
        {
            if (servID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(servID), servID, "ServiceID must be greater than zero."),
                    $"Invalid ServiceID in MedicalServiceServices.GetMedicalServiceByID (ServiceID = {servID})");
                return null;
            }

            try
            {
                return await _repo.GetMedicalServiceByID(servID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicalServiceServices.GetMedicalServiceByID (ServiceID = {servID})");
                return null;
            }
        }

        public async Task<int> AddNewMedicalService(MedicalService serv, CancellationToken ct = default)
        {
            if (!ValidateMedicalService(serv, isUpdate: false))
                return -1;

            try
            {
                serv.ServiceName = serv.ServiceName!.Trim();
                serv.Price = Math.Round(serv.Price, 2, MidpointRounding.AwayFromZero);
                return await _repo.AddNewMedicalService(serv, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in MedicalServiceServices.AddNewMedicalService");
                return -1;
            }
        }

        public async Task<bool> UpdateMedicalService(MedicalService serv, CancellationToken ct = default)
        {
            if (!ValidateMedicalService(serv, isUpdate: true))
                return false;

            try
            {
                serv.ServiceName = serv.ServiceName!.Trim();
                serv.Price = Math.Round(serv.Price, 2, MidpointRounding.AwayFromZero);
                return await _repo.UpdateMedicalService(serv, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicalServiceServices.UpdateMedicalService (ServiceID = {serv?.ServiceID})");
                return false;
            }
        }

        public async Task<bool> DeleteMedicalService(int servID, CancellationToken ct = default)
        {
            if (servID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(servID), servID, "ServiceID must be greater than zero."),
                    $"Invalid ServiceID in MedicalServiceServices.DeleteMedicalService (ServiceID = {servID})");
                return false;
            }

            try
            {
                return await _repo.DeleteMedicalService(servID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicalServiceServices.DeleteMedicalService (ServiceID = {servID})");
                return false;
            }
        }

        public async Task<List<MedicalService>?> GetAllMedicalServices(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllMedicalServices(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in MedicalServiceServices.GetAllMedicalServices");
                return null;
            }
        }

        private bool ValidateMedicalService(MedicalService? serv, bool isUpdate)
        {
            if (serv == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(serv)),
                    $"MedicalService object is null in MedicalServiceServices.{(isUpdate ? "UpdateMedicalService" : "AddNewMedicalService")}");
                return false;
            }

            if (isUpdate && serv.ServiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(serv.ServiceID), serv.ServiceID, "ServiceID must be greater than zero."),
                    $"Invalid ServiceID in MedicalServiceServices.UpdateMedicalService (ServiceID = {serv.ServiceID})");
                return false;
            }

            string serviceName = serv.ServiceName?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(serviceName) || serviceName.Length > 100)
            {
                _logger.LogToConsole(
                    new ArgumentException("ServiceName is required and must be 100 characters or fewer.", nameof(serv.ServiceName)),
                    $"Invalid ServiceName in MedicalServiceServices (Length = {serviceName.Length})");
                return false;
            }

            if (serv.SpecialtyID.HasValue && serv.SpecialtyID.Value <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(serv.SpecialtyID), serv.SpecialtyID, "SpecialtyID must be greater than zero when provided."),
                    $"Invalid SpecialtyID in MedicalServiceServices (SpecialtyID = {serv.SpecialtyID})");
                return false;
            }

            if (serv.Price < 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(serv.Price), serv.Price, "Price cannot be negative."),
                    $"Invalid Price in MedicalServiceServices (Price = {serv.Price})");
                return false;
            }

            return true;
        }
    }
}