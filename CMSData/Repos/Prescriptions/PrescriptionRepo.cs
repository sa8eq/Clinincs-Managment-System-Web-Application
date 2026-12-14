using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMSEntities;
using Microsoft.EntityFrameworkCore;

namespace CMSData.Repos.Prescriptions
{
    public class PrescriptionRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public PrescriptionRepo(CMSDbContext repo, clsConsoleLogger logger)
        {
            _dbcontext = repo;
            _logger = logger;
        }

        public async Task<int> AddNewPrescription(Prescription pres, CancellationToken ct = default)
        {
            if (pres == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(pres)),
                    "Prescription object is null in PrescriptionRepo.AddNewPrescription");
                return -1;
            }

            if (pres.VisitID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(pres.VisitID), pres.VisitID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in PrescriptionRepo.AddNewPrescription (VisitID = {pres.VisitID})");
                return -1;
            }

            try
            {
                pres.Notes = string.IsNullOrWhiteSpace(pres.Notes) ? null : pres.Notes.Trim();

                await _dbcontext.Prescriptions.AddAsync(pres, ct);
                await _dbcontext.SaveChangesAsync(ct);
                return pres.PrescriptionID > 0 ? pres.PrescriptionID : -1;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PrescriptionRepo.AddNewPrescription");
                return -1;
            }
        }

        public async Task<bool> UpdatePrescription(Prescription pres, CancellationToken ct = default)
        {
            if (pres == null || pres.PrescriptionID <= 0)
            {
                _logger.LogToConsole(
                    pres == null
                        ? new ArgumentNullException(nameof(pres))
                        : new ArgumentOutOfRangeException(nameof(pres.PrescriptionID), pres.PrescriptionID, "PrescriptionID must be greater than zero."),
                    $"Invalid Prescription data in PrescriptionRepo.UpdatePrescription (PrescriptionID = {pres?.PrescriptionID})");
                return false;
            }

            try
            {
                Prescription? p = await _dbcontext.Prescriptions
                    .FirstOrDefaultAsync(i => i.PrescriptionID == pres.PrescriptionID, ct);

                if (p == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Prescription with ID {pres.PrescriptionID} was not found."),
                        $"Prescription not found in PrescriptionRepo.UpdatePrescription (PrescriptionID = {pres.PrescriptionID})");
                    return false;
                }

                p.Notes = string.IsNullOrWhiteSpace(pres.Notes) ? null : pres.Notes.Trim();
                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionRepo.UpdatePrescription (PrescriptionID = {pres.PrescriptionID})");
                return false;
            }
        }

        public async Task<bool> DeletePrescription(int presID, CancellationToken ct = default)
        {
            if (presID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(presID), presID, "PrescriptionID must be greater than zero."),
                    $"Invalid PrescriptionID in PrescriptionRepo.DeletePrescription (PrescriptionID = {presID})");
                return false;
            }

            await using var transaction = await _dbcontext.Database.BeginTransactionAsync(ct);

            try
            {
                await _dbcontext.PrescriptionDetails
                    .Where(i => i.PrescriptionID == presID)
                    .ExecuteDeleteAsync(ct);

                bool isDeleted = await _dbcontext.Prescriptions
                    .Where(i => i.PrescriptionID == presID)
                    .ExecuteDeleteAsync(ct) > 0;

                if (!isDeleted)
                {
                    await transaction.RollbackAsync(ct);
                    return false;
                }

                await transaction.CommitAsync(ct);
                return true;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                try
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                }
                catch
                {
                    // Ignore rollback failure and log original exception
                }

                _logger.LogToConsole(ex, $"Error in PrescriptionRepo.DeletePrescription (PrescriptionID = {presID})");
                return false;
            }
        }

        public async Task<Prescription?> GetPrescriptionInfoByVisitID(int visitID, CancellationToken ct = default)
        {
            if (visitID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(visitID), visitID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in PrescriptionRepo.GetPrescriptionInfoByVisitID (VisitID = {visitID})");
                return null;
            }

            try
            {
                return await _dbcontext.Prescriptions
                    .AsNoTracking()
                    .Include(i => i.PrescriptionDetails)
                    .ThenInclude(d => d.Medicine)
                    .FirstOrDefaultAsync(i => i.VisitID == visitID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionRepo.GetPrescriptionInfoByVisitID (VisitID = {visitID})");
                return null;
            }
        }

        public async Task<List<Prescription>?> GetAllPrescriptions(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.Prescriptions
                    .AsNoTracking()
                    .Include(i => i.PrescriptionDetails)
                    .ThenInclude(d => d.Medicine)
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PrescriptionRepo.GetAllPrescriptions");
                return null;
            }
        }
    }
}