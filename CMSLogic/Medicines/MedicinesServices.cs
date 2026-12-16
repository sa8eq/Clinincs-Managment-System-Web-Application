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

        public async Task<ServiceResult<int>> AddNewMedicine(Medicine med, CancellationToken ct = default)
        {
            if (!ValidateMedicine(med, isUpdate: false, out string validationError))
                return ServiceResult<int>.Failure(validationError, enServiceErrorType.Validation);

            try
            {
                NormalizeMedicineFields(med!);
                int newId = await _repo.AddNewMedicine(med!, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewMedicine"),
                        "Failed to insert medicine in MedicinesServices.AddNewMedicine");
                    return ServiceResult<int>.Failure("Failed to add the medicine.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<int>.Success(newId);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in MedicinesServices.AddNewMedicine");
                return ServiceResult<int>.Failure("An unexpected error occurred while adding the medicine.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> UpdateMedicine(Medicine med, CancellationToken ct = default)
        {
            if (!ValidateMedicine(med, isUpdate: true, out string validationError))
                return ServiceResult.Failure(validationError, enServiceErrorType.Validation);

            try
            {
                NormalizeMedicineFields(med!);
                bool updated = await _repo.UpdateMedicine(med!, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Medicine with ID {med!.MedicineID} was not found or could not be updated"),
                        $"MedicinesServices.UpdateMedicine: Repository returned false for MedicineID = {med.MedicineID}");
                    return ServiceResult.Failure($"Medicine with ID {med.MedicineID} was not found or could not be updated.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicinesServices.UpdateMedicine (MedicineID = {med?.MedicineID})");
                return ServiceResult.Failure("An unexpected error occurred while updating the medicine.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeleteMedicine(int medID, CancellationToken ct = default)
        {
            if (medID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(medID), medID, "MedicineID must be greater than zero."),
                    $"Invalid MedicineID in MedicinesServices.DeleteMedicine (MedicineID = {medID})");
                return ServiceResult.Failure("Medicine ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                bool deleted = await _repo.DeleteMedicine(medID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Medicine with ID {medID} was not found or could not be deleted"),
                        $"MedicinesServices.DeleteMedicine: Repository returned false for MedicineID = {medID}");
                    return ServiceResult.Failure($"Medicine with ID {medID} was not found or could not be deleted.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicinesServices.DeleteMedicine (MedicineID = {medID})");
                return ServiceResult.Failure("An unexpected error occurred while deleting the medicine.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<Medicine>> GetMedicineByID(int medID, CancellationToken ct = default)
        {
            if (medID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(medID), medID, "MedicineID must be greater than zero."),
                    $"Invalid MedicineID in MedicinesServices.GetMedicineByID (MedicineID = {medID})");
                return ServiceResult<Medicine>.Failure("Medicine ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                Medicine? medicine = await _repo.GetMedicineByID(medID, ct);
                if (medicine == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Medicine with ID {medID} was not found"),
                        $"MedicinesServices.GetMedicineByID: MedicineID = {medID} not found");
                    return ServiceResult<Medicine>.Failure($"Medicine with ID {medID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Medicine>.Success(medicine);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in MedicinesServices.GetMedicineByID (MedicineID = {medID})");
                return ServiceResult<Medicine>.Failure("An unexpected error occurred while retrieving the medicine.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<Medicine>>> GetAllMedicines(CancellationToken ct = default)
        {
            try
            {
                List<Medicine> medicines = await _repo.GetAllMedicines(ct);
                return ServiceResult<List<Medicine>>.Success(medicines);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in MedicinesServices.GetAllMedicines");
                return ServiceResult<List<Medicine>>.Failure("An unexpected error occurred while retrieving medicines.", enServiceErrorType.Unexpected);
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

        private bool ValidateMedicine(Medicine? med, bool isUpdate, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (med == null)
            {
                errorMessage = "Medicine data is required.";
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(med)),
                    $"Medicine object is null in MedicinesServices.{(isUpdate ? "UpdateMedicine" : "AddNewMedicine")}");
                return false;
            }

            if (isUpdate && med.MedicineID <= 0)
            {
                errorMessage = "Medicine ID must be greater than zero.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(med.MedicineID), med.MedicineID, "MedicineID must be greater than zero."),
                    $"Invalid MedicineID in MedicinesServices.UpdateMedicine (MedicineID = {med.MedicineID})");
                return false;
            }

            string normalizedName = med.MedicineName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(normalizedName) || normalizedName.Length > 100)
            {
                errorMessage = "Medicine name is required and must be 100 characters or fewer.";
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
                errorMessage = "Active ingredient must be 100 characters or fewer when provided.";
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
                errorMessage = "Form must be 50 characters or fewer when provided.";
                _logger.LogToConsole(
                    new ArgumentException("Form must be 50 characters or fewer when provided.", nameof(med.Form)),
                    $"Invalid Form length in MedicinesServices (Length = {normalizedForm.Length})");
                return false;
            }

            return true;
        }
    }
}