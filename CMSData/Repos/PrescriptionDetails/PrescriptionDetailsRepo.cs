using CMSEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.PrescriptionDetails
{
    public class PrescriptionDetailsRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public PrescriptionDetailsRepo(CMSDbContext repo, clsConsoleLogger logger)
        {
            _dbcontext = repo;
            _logger = logger;
        }

        public async Task<int> AddNewPrescriptionDetail(PrescriptionDetail preD, CancellationToken ct = default)
        {
            if (preD == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(preD)),
                    "PrescriptionDetail object is null in PrescriptionDetailsRepo.AddNewPrescriptionDetail");
                return -1;
            }

            if (preD.PrescriptionID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(preD.PrescriptionID), preD.PrescriptionID, "PrescriptionID must be greater than zero."),
                    $"Invalid PrescriptionID in AddNewPrescriptionDetail (PrescriptionID = {preD.PrescriptionID})");
                return -1;
            }

            if (preD.MedicineID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(preD.MedicineID), preD.MedicineID, "MedicineID must be greater than zero."),
                    $"Invalid MedicineID in AddNewPrescriptionDetail (MedicineID = {preD.MedicineID})");
                return -1;
            }

            if (string.IsNullOrWhiteSpace(preD.Dosage) || string.IsNullOrWhiteSpace(preD.Duration))
            {
                _logger.LogToConsole(
                    new ArgumentException("Dosage and Duration are required."),
                    $"Invalid Dosage or Duration in AddNewPrescriptionDetail (PrescriptionID = {preD.PrescriptionID}, MedicineID = {preD.MedicineID})");
                return -1;
            }

            try
            {
                preD.Dosage = preD.Dosage.Trim();
                preD.Duration = preD.Duration.Trim();

                await _dbcontext.PrescriptionDetails.AddAsync(preD, ct);
                await _dbcontext.SaveChangesAsync(ct);
                return preD.PrescriptionDetailID > 0 ? preD.PrescriptionDetailID : -1;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PrescriptionDetailsRepo.AddNewPrescriptionDetail");
                return -1;
            }
        }

        public async Task<bool> UpdatePrescriptionDetail(PrescriptionDetail preD, CancellationToken ct = default)
        {
            if (preD == null || preD.PrescriptionDetailID <= 0)
            {
                _logger.LogToConsole(
                    preD == null
                        ? new ArgumentNullException(nameof(preD))
                        : new ArgumentOutOfRangeException(nameof(preD.PrescriptionDetailID), preD.PrescriptionDetailID, "PrescriptionDetailID must be greater than zero."),
                    $"Invalid PrescriptionDetail data in PrescriptionDetailsRepo.UpdatePrescriptionDetail (PrescriptionDetailID = {preD?.PrescriptionDetailID})");
                return false;
            }

            if (preD.MedicineID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(preD.MedicineID), preD.MedicineID, "MedicineID must be greater than zero."),
                    $"Invalid MedicineID in UpdatePrescriptionDetail (PrescriptionDetailID = {preD.PrescriptionDetailID}, MedicineID = {preD.MedicineID})");
                return false;
            }

            if (string.IsNullOrWhiteSpace(preD.Dosage) || string.IsNullOrWhiteSpace(preD.Duration))
            {
                _logger.LogToConsole(
                    new ArgumentException("Dosage and Duration are required."),
                    $"Invalid Dosage or Duration in UpdatePrescriptionDetail (PrescriptionDetailID = {preD.PrescriptionDetailID})");
                return false;
            }

            try
            {
                PrescriptionDetail? p = await _dbcontext.PrescriptionDetails
                    .FirstOrDefaultAsync(i => i.PrescriptionDetailID == preD.PrescriptionDetailID, ct);

                if (p == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"PrescriptionDetail with ID {preD.PrescriptionDetailID} was not found."),
                        $"PrescriptionDetail not found in PrescriptionDetailsRepo.UpdatePrescriptionDetail (PrescriptionDetailID = {preD.PrescriptionDetailID})");
                    return false;
                }

                p.MedicineID = preD.MedicineID;
                p.Dosage = preD.Dosage.Trim();
                p.Duration = preD.Duration.Trim();

                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionDetailsRepo.UpdatePrescriptionDetail (PrescriptionDetailID = {preD.PrescriptionDetailID})");
                return false;
            }
        }

        public async Task<bool> DeletePrescriptionDetail(int preDID, CancellationToken ct = default)
        {
            if (preDID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(preDID), preDID, "PrescriptionDetailID must be greater than zero."),
                    $"Invalid PrescriptionDetailID in PrescriptionDetailsRepo.DeletePrescriptionDetail (PrescriptionDetailID = {preDID})");
                return false;
            }

            try
            {
                return await _dbcontext.PrescriptionDetails
                    .Where(i => i.PrescriptionDetailID == preDID)
                    .ExecuteDeleteAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionDetailsRepo.DeletePrescriptionDetail (PrescriptionDetailID = {preDID})");
                return false;
            }
        }

        public async Task<List<PrescriptionDetail>?> GetPrescriptionDetailsByPrescriptionID(int PresID, CancellationToken ct = default)
        {
            if (PresID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(PresID), PresID, "PrescriptionID must be greater than zero."),
                    $"Invalid PrescriptionID in PrescriptionDetailsRepo.GetPrescriptionDetailsByPrescriptionID (PrescriptionID = {PresID})");
                return null;
            }

            try
            {
                return await _dbcontext.PrescriptionDetails
                    .Where(i => i.PrescriptionID == PresID)
                    .AsNoTracking()
                    .Include(i => i.Medicine)
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionDetailsRepo.GetPrescriptionDetailsByPrescriptionID (PrescriptionID = {PresID})");
                return null;
            }
        }

        public async Task<bool> DeletePrescriptionDetailsByPrescriptionID(int PresID, CancellationToken ct = default)
        {
            if (PresID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(PresID), PresID, "PrescriptionID must be greater than zero."),
                    $"Invalid PrescriptionID in PrescriptionDetailsRepo.DeletePrescriptionDetailsByPrescriptionID (PrescriptionID = {PresID})");
                return false;
            }

            try
            {
                return await _dbcontext.PrescriptionDetails
                    .Where(i => i.PrescriptionID == PresID)
                    .ExecuteDeleteAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionDetailsRepo.DeletePrescriptionDetailsByPrescriptionID (PrescriptionID = {PresID})");
                return false;
            }
        }

        public async Task<List<PrescriptionDetail>?> GetAllPrescriptionDetails(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.PrescriptionDetails
                    .AsNoTracking()
                    .Include(i => i.Medicine)
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PrescriptionDetailsRepo.GetAllPrescriptionDetails");
                return null;
            }
        }
    }
}