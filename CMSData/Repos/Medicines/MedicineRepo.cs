using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMSEntities;
using Microsoft.EntityFrameworkCore;

namespace CMSData.Repos.Medicines
{
    public class MedicineRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public MedicineRepo(CMSDbContext dbcontext, clsConsoleLogger logger)
        {
            _dbcontext = dbcontext;
            _logger = logger;
        }

        public async Task<int> AddNewMedicine(Medicine med, CancellationToken ct = default)
        {
            if (med == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(med)),
                    "Medicine object is null in MedicineRepo.AddNewMedicine");
                return -1;
            }

            if (string.IsNullOrWhiteSpace(med.MedicineName))
            {
                _logger.LogToConsole(
                    new ArgumentException("MedicineName is required.", nameof(med.MedicineName)),
                    $"Invalid MedicineName in MedicineRepo.AddNewMedicine (MedicineName = '{med.MedicineName}')");
                return -1;
            }

            try
            {
                med.MedicineName = med.MedicineName.Trim();
                med.ActiveIngredient = string.IsNullOrWhiteSpace(med.ActiveIngredient)
                    ? null
                    : med.ActiveIngredient.Trim();
                med.Form = string.IsNullOrWhiteSpace(med.Form)
                    ? null
                    : med.Form.Trim();

                await _dbcontext.Medicines.AddAsync(med, ct);
                await _dbcontext.SaveChangesAsync(ct);

                return med.MedicineID > 0 ? med.MedicineID : -1;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in MedicineRepo.AddNewMedicine");
                return -1;
            }
        }

        public async Task<bool> UpdateMedicine(Medicine med, CancellationToken ct = default)
        {
            if (med == null || med.MedicineID <= 0)
            {
                _logger.LogToConsole(
                    med == null
                        ? new ArgumentNullException(nameof(med))
                        : new ArgumentOutOfRangeException(nameof(med.MedicineID), med.MedicineID, "MedicineID must be greater than zero."),
                    $"Invalid Medicine data in MedicineRepo.UpdateMedicine (MedicineID = {med?.MedicineID})");
                return false;
            }

            if (string.IsNullOrWhiteSpace(med.MedicineName))
            {
                _logger.LogToConsole(
                    new ArgumentException("MedicineName is required.", nameof(med.MedicineName)),
                    $"Invalid MedicineName in MedicineRepo.UpdateMedicine (MedicineID = {med.MedicineID})");
                return false;
            }

            try
            {
                Medicine? oldMed = await _dbcontext.Medicines
                    .FirstOrDefaultAsync(i => i.MedicineID == med.MedicineID, ct);

                if (oldMed == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Medicine with ID {med.MedicineID} was not found."),
                        $"Medicine not found in MedicineRepo.UpdateMedicine (MedicineID = {med.MedicineID})");
                    return false;
                }

                oldMed.MedicineName = med.MedicineName.Trim();
                oldMed.ActiveIngredient = string.IsNullOrWhiteSpace(med.ActiveIngredient)
                    ? null
                    : med.ActiveIngredient.Trim();
                oldMed.Form = string.IsNullOrWhiteSpace(med.Form)
                    ? null
                    : med.Form.Trim();

                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicineRepo.UpdateMedicine (MedicineID = {med.MedicineID})");
                return false;
            }
        }

        public async Task<bool> DeleteMedicine(int medID, CancellationToken ct = default)
        {
            if (medID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(medID), medID, "MedicineID must be greater than zero."),
                    $"Invalid MedicineID in MedicineRepo.DeleteMedicine (MedicineID = {medID})");
                return false;
            }

            try
            {
                return await _dbcontext.Medicines
                    .Where(i => i.MedicineID == medID)
                    .ExecuteDeleteAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicineRepo.DeleteMedicine (MedicineID = {medID})");
                return false;
            }
        }

        public async Task<Medicine?> GetMedicineByID(int medID, CancellationToken ct = default)
        {
            if (medID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(medID), medID, "MedicineID must be greater than zero."),
                    $"Invalid MedicineID in MedicineRepo.GetMedicineByID (MedicineID = {medID})");
                return null;
            }

            try
            {
                return await _dbcontext.Medicines
                    .AsNoTracking()
                    .Include(i => i.PrescriptionDetails)
                    .FirstOrDefaultAsync(i => i.MedicineID == medID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicineRepo.GetMedicineByID (MedicineID = {medID})");
                return null;
            }
        }

        public async Task<List<Medicine>?> GetAllMedicines(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.Medicines
                    .AsNoTracking()
                    .Include(i => i.PrescriptionDetails)
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in MedicineRepo.GetAllMedicines");
                return null;
            }
        }
    }
}