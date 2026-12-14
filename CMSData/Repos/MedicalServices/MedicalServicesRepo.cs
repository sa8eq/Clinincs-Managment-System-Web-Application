using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMSEntities;
using Microsoft.EntityFrameworkCore;

namespace CMSData.Repos.MedicalServices
{
    public class MedicalServicesRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public MedicalServicesRepo(CMSDbContext dbcontext, clsConsoleLogger logger)
        {
            _dbcontext = dbcontext;
            _logger = logger;
        }

        public async Task<List<MedicalService>?> GetMedicalServicesBySpecialty(int? specialtyID, CancellationToken ct = default)
        {
            if (specialtyID.HasValue && specialtyID.Value <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(specialtyID), specialtyID, "SpecialtyID must be greater than zero when provided."),
                    $"Invalid SpecialtyID in MedicalServicesRepo.GetMedicalServicesBySpecialty (SpecialtyID = {specialtyID})");
                return null;
            }

            try
            {
                return await _dbcontext.MedicalServices
                    .AsNoTracking()
                    .Include(i => i.Specialty)
                    .Where(s => specialtyID.HasValue ? s.SpecialtyID == specialtyID.Value : s.SpecialtyID == null)
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicalServicesRepo.GetMedicalServicesBySpecialty (SpecialtyID = {specialtyID})");
                return null;
            }
        }

        public async Task<MedicalService?> GetMedicalServiceByID(int servID, CancellationToken ct = default)
        {
            if (servID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(servID), servID, "ServiceID must be greater than zero."),
                    $"Invalid ServiceID in MedicalServicesRepo.GetMedicalServiceByID (ServiceID = {servID})");
                return null;
            }

            try
            {
                return await _dbcontext.MedicalServices
                    .AsNoTracking()
                    .Include(i => i.Specialty)
                    .FirstOrDefaultAsync(s => s.ServiceID == servID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicalServicesRepo.GetMedicalServiceByID (ServiceID = {servID})");
                return null;
            }
        }

        public async Task<int> AddNewMedicalService(MedicalService serv, CancellationToken ct = default)
        {
            if (serv == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(serv)),
                    "MedicalService object is null in MedicalServicesRepo.AddNewMedicalService");
                return -1;
            }

            if (string.IsNullOrWhiteSpace(serv.ServiceName) || serv.Price < 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("ServiceName is required and Price must be non-negative."),
                    $"Invalid MedicalService data in MedicalServicesRepo.AddNewMedicalService (ServiceName = '{serv.ServiceName}', Price = {serv.Price})");
                return -1;
            }

            try
            {
                serv.ServiceName = serv.ServiceName.Trim();
                serv.SpecialtyID = serv.SpecialtyID.HasValue && serv.SpecialtyID.Value > 0
                    ? serv.SpecialtyID
                    : null;

                await _dbcontext.MedicalServices.AddAsync(serv, ct);
                await _dbcontext.SaveChangesAsync(ct);

                return serv.ServiceID > 0 ? serv.ServiceID : -1;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in MedicalServicesRepo.AddNewMedicalService");
                return -1;
            }
        }

        public async Task<bool> UpdateMedicalService(MedicalService serv, CancellationToken ct = default)
        {
            if (serv == null || serv.ServiceID <= 0)
            {
                _logger.LogToConsole(
                    serv == null
                        ? new ArgumentNullException(nameof(serv))
                        : new ArgumentOutOfRangeException(nameof(serv.ServiceID), serv.ServiceID, "ServiceID must be greater than zero."),
                    $"Invalid MedicalService data in MedicalServicesRepo.UpdateMedicalService (ServiceID = {serv?.ServiceID})");
                return false;
            }

            if (string.IsNullOrWhiteSpace(serv.ServiceName) || serv.Price < 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("ServiceName is required and Price must be non-negative."),
                    $"Invalid MedicalService fields in MedicalServicesRepo.UpdateMedicalService (ServiceID = {serv.ServiceID}, Price = {serv.Price})");
                return false;
            }

            try
            {
                MedicalService? oldServ = await _dbcontext.MedicalServices
                    .FirstOrDefaultAsync(s => s.ServiceID == serv.ServiceID, ct);

                if (oldServ == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"MedicalService with ID {serv.ServiceID} was not found."),
                        $"MedicalService not found in MedicalServicesRepo.UpdateMedicalService (ServiceID = {serv.ServiceID})");
                    return false;
                }

                oldServ.ServiceName = serv.ServiceName.Trim();
                oldServ.SpecialtyID = serv.SpecialtyID.HasValue && serv.SpecialtyID.Value > 0
                    ? serv.SpecialtyID
                    : null;
                oldServ.Price = serv.Price;

                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicalServicesRepo.UpdateMedicalService (ServiceID = {serv.ServiceID})");
                return false;
            }
        }

        public async Task<bool> DeleteMedicalService(int servID, CancellationToken ct = default)
        {
            if (servID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(servID), servID, "ServiceID must be greater than zero."),
                    $"Invalid ServiceID in MedicalServicesRepo.DeleteMedicalService (ServiceID = {servID})");
                return false;
            }

            try
            {
                return await _dbcontext.MedicalServices
                    .Where(s => s.ServiceID == servID)
                    .ExecuteDeleteAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicalServicesRepo.DeleteMedicalService (ServiceID = {servID})");
                return false;
            }
        }

        public async Task<List<MedicalService>?> GetAllMedicalServices(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.MedicalServices
                    .AsNoTracking()
                    .Include(i => i.Specialty)
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in MedicalServicesRepo.GetAllMedicalServices");
                return null;
            }
        }
    }
}