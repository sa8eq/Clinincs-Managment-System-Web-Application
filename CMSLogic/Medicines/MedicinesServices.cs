using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMSData.Repos.Medicines;
using CMSEntities;

namespace CMSLogic.Medicnes
{
    public class MedicinesServices
    {
        private readonly MedicineRepo _repo;
        private readonly clsConsoleLogger _logger;

        public MedicinesServices(MedicineRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<int> AddNewMedicine(Medicine med, CancellationToken ct = default)
        {
            if (!ValidateMedicine(med, isUpdate: false))
                return -1;

            try
            {
                NormalizeMedicineFields(med!);
                return await _repo.AddNewMedicine(med!, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in MedicinesServices.AddNewMedicine");
                return -1;
            }
        }

        public async Task<bool> UpdateMedicine(Medicine med, CancellationToken ct = default)
        {
            if (!ValidateMedicine(med, isUpdate: true))
                return false;

            try
            {
                NormalizeMedicineFields(med!);
                return await _repo.UpdateMedicine(med!, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicinesServices.UpdateMedicine (MedicineID = {med?.MedicineID})");
                return false;
            }
        }

        public async Task<bool> DeleteMedicine(int medID, CancellationToken ct = default)
        {
            if (medID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(medID), medID, "MedicineID must be greater than zero."),
                    $"Invalid MedicineID in MedicinesServices.DeleteMedicine (MedicineID = {medID})");
                return false;
            }

            try
            {
                return await _repo.DeleteMedicine(medID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicinesServices.DeleteMedicine (MedicineID = {medID})");
                return false;
            }
        }

        public async Task<Medicine?> GetMedicineByID(int medID, CancellationToken ct = default)
        {
            if (medID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(medID), medID, "MedicineID must be greater than zero."),
                    $"Invalid MedicineID in MedicinesServices.GetMedicineByID (MedicineID = {medID})");
                return null;
            }

            try
            {
                return await _repo.GetMedicineByID(medID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicinesServices.GetMedicineByID (MedicineID = {medID})");
                return null;
            }
        }

        public async Task<List<Medicine>?> GetAllMedicines(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllMedicines(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in MedicinesServices.GetAllMedicines");
                return null;
            }
        }

        private void NormalizeMedicineFields(Medicine med)
        {
            med.MedicineName = med.MedicineName.Trim();
            med.ActiveIngredient = string.IsNullOrWhiteSpace(med.ActiveIngredient)
                ? null
                : med.ActiveIngredient.Trim();
            med.Form = string.IsNullOrWhiteSpace(med.Form)
                ? null
                : med.Form.Trim();
        }

        private bool ValidateMedicine(Medicine? med, bool isUpdate)
        {
            if (med == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(med)),
                    $"Medicine object is null in MedicinesServices.{(isUpdate ? "UpdateMedicine" : "AddNewMedicine")}");
                return false;
            }

            if (isUpdate && med.MedicineID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(med.MedicineID), med.MedicineID, "MedicineID must be greater than zero."),
                    $"Invalid MedicineID in MedicinesServices.UpdateMedicine (MedicineID = {med.MedicineID})");
                return false;
            }

            string normalizedName = med.MedicineName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(normalizedName) || normalizedName.Length > 100)
            {
                _logger.LogToConsole(
                    new ArgumentException("MedicineName is required and must be 100 characters or fewer.", nameof(med.MedicineName)),
                    $"Invalid MedicineName in MedicinesServices (Length = {normalizedName.Length})");
                return false;
            }

            string? normalizedIngredient = string.IsNullOrWhiteSpace(med.ActiveIngredient)
                ? null
                : med.ActiveIngredient.Trim();
            if (normalizedIngredient != null && normalizedIngredient.Length > 100)
            {
                _logger.LogToConsole(
                    new ArgumentException("ActiveIngredient must be 100 characters or fewer when provided.", nameof(med.ActiveIngredient)),
                    $"Invalid ActiveIngredient length in MedicinesServices (Length = {normalizedIngredient.Length})");
                return false;
            }

            string? normalizedForm = string.IsNullOrWhiteSpace(med.Form)
                ? null
                : med.Form.Trim();
            if (normalizedForm != null && normalizedForm.Length > 50)
            {
                _logger.LogToConsole(
                    new ArgumentException("Form must be 50 characters or fewer when provided.", nameof(med.Form)),
                    $"Invalid Form length in MedicinesServices (Length = {normalizedForm.Length})");
                return false;
            }

            return true;
        }
    }
}