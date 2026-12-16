using CMSData.Repos.PrescriptionDetails;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.PrescriptionsDetails
{
    public class PrescriptionDetailsServices
    {
        private readonly PrescriptionDetailsRepo _repo;
        private readonly clsConsoleLogger _logger;

        public PrescriptionDetailsServices(PrescriptionDetailsRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<ServiceResult<int>> AddNewPrescriptionDetail(PrescriptionDetail preD, CancellationToken ct = default)
        {
            if (!ValidatePrescriptionDetail(preD, isUpdate: false, out string validationError))
                return ServiceResult<int>.Failure(validationError, enServiceErrorType.Validation);

            try
            {
                NormalizePrescriptionDetailFields(preD!);
                int newId = await _repo.AddNewPrescriptionDetail(preD!, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewPrescriptionDetail"),
                        "Failed to insert prescription detail in PrescriptionDetailsServices.AddNewPrescriptionDetail");
                    return ServiceResult<int>.Failure("Failed to add the prescription detail.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<int>.Success(newId);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PrescriptionDetailsServices.AddNewPrescriptionDetail");
                return ServiceResult<int>.Failure("An unexpected error occurred while adding the prescription detail.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> UpdatePrescriptionDetail(PrescriptionDetail preD, CancellationToken ct = default)
        {
            if (!ValidatePrescriptionDetail(preD, isUpdate: true, out string validationError))
                return ServiceResult.Failure(validationError, enServiceErrorType.Validation);

            try
            {
                NormalizePrescriptionDetailFields(preD!);
                bool updated = await _repo.UpdatePrescriptionDetail(preD!, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"PrescriptionDetail with ID {preD!.PrescriptionDetailID} was not found or could not be updated"),
                        $"PrescriptionDetailsServices.UpdatePrescriptionDetail: Repository returned false for PrescriptionDetailID = {preD.PrescriptionDetailID}");
                    return ServiceResult.Failure($"Prescription detail with ID {preD.PrescriptionDetailID} was not found or could not be updated.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionDetailsServices.UpdatePrescriptionDetail (PrescriptionDetailID = {preD!.PrescriptionDetailID})");
                return ServiceResult.Failure("An unexpected error occurred while updating the prescription detail.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeletePrescriptionDetail(int preDID, CancellationToken ct = default)
        {
            if (preDID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(preDID), preDID, "PrescriptionDetailID must be greater than zero."),
                    $"Invalid PrescriptionDetailID in PrescriptionDetailsServices.DeletePrescriptionDetail (PrescriptionDetailID = {preDID})");
                return ServiceResult.Failure("Prescription detail ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                bool deleted = await _repo.DeletePrescriptionDetail(preDID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"PrescriptionDetail with ID {preDID} was not found or could not be deleted"),
                        $"PrescriptionDetailsServices.DeletePrescriptionDetail: Repository returned false for PrescriptionDetailID = {preDID}");
                    return ServiceResult.Failure($"Prescription detail with ID {preDID} was not found or could not be deleted.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionDetailsServices.DeletePrescriptionDetail (PrescriptionDetailID = {preDID})");
                return ServiceResult.Failure("An unexpected error occurred while deleting the prescription detail.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<PrescriptionDetail>>> GetPrescriptionDetailsByPrescriptionID(int PresID, CancellationToken ct = default)
        {
            if (PresID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(PresID), PresID, "PrescriptionID must be greater than zero."),
                    $"Invalid PrescriptionID in PrescriptionDetailsServices.GetPrescriptionDetailsByPrescriptionID (PrescriptionID = {PresID})");
                return ServiceResult<List<PrescriptionDetail>>.Failure("Prescription ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                List<PrescriptionDetail> details = await _repo.GetPrescriptionDetailsByPrescriptionID(PresID, ct);
                return ServiceResult<List<PrescriptionDetail>>.Success(details);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionDetailsServices.GetPrescriptionDetailsByPrescriptionID (PrescriptionID = {PresID})");
                return ServiceResult<List<PrescriptionDetail>>.Failure("An unexpected error occurred while retrieving prescription details.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeletePrescriptionDetailsByPrescriptionID(int PresID, CancellationToken ct = default)
        {
            if (PresID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(PresID), PresID, "PrescriptionID must be greater than zero."),
                    $"Invalid PrescriptionID in PrescriptionDetailsServices.DeletePrescriptionDetailsByPrescriptionID (PrescriptionID = {PresID})");
                return ServiceResult.Failure("Prescription ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                List<PrescriptionDetail> existingDetails = await _repo.GetPrescriptionDetailsByPrescriptionID(PresID, ct);
                if (existingDetails == null || existingDetails.Count == 0)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"No prescription details found for PrescriptionID {PresID}"),
                        $"PrescriptionDetailsServices.DeletePrescriptionDetailsByPrescriptionID: No details found for PrescriptionID = {PresID}");
                    return ServiceResult.Failure($"No prescription details found for prescription ID {PresID}.", enServiceErrorType.NotFound);
                }

                bool deleted = await _repo.DeletePrescriptionDetailsByPrescriptionID(PresID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to delete prescription details for PrescriptionID {PresID}"),
                        $"PrescriptionDetailsServices.DeletePrescriptionDetailsByPrescriptionID: Repository returned false for PrescriptionID = {PresID}");
                    return ServiceResult.Failure($"Failed to delete prescription details for prescription ID {PresID}.", enServiceErrorType.Unexpected);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionDetailsServices.DeletePrescriptionDetailsByPrescriptionID (PrescriptionID = {PresID})");
                return ServiceResult.Failure("An unexpected error occurred while deleting prescription details.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<PrescriptionDetail>>> GetAllPrescriptionDetails(CancellationToken ct = default)
        {
            try
            {
                List<PrescriptionDetail> details = await _repo.GetAllPrescriptionDetails(ct);
                return ServiceResult<List<PrescriptionDetail>>.Success(details);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PrescriptionDetailsServices.GetAllPrescriptionDetails");
                return ServiceResult<List<PrescriptionDetail>>.Failure("An unexpected error occurred while retrieving prescription details.", enServiceErrorType.Unexpected);
            }
        }

        private bool ValidatePrescriptionDetail(PrescriptionDetail? preD, bool isUpdate, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (preD == null)
            {
                errorMessage = "Prescription detail data is required.";
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(preD)),
                    $"PrescriptionDetail object is null in PrescriptionDetailsServices.{(isUpdate ? "UpdatePrescriptionDetail" : "AddNewPrescriptionDetail")}");
                return false;
            }

            if (isUpdate && preD.PrescriptionDetailID <= 0)
            {
                errorMessage = "Prescription detail ID must be greater than zero.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(preD.PrescriptionDetailID), preD.PrescriptionDetailID, "PrescriptionDetailID must be greater than zero."),
                    $"Invalid PrescriptionDetailID in PrescriptionDetailsServices.UpdatePrescriptionDetail (PrescriptionDetailID = {preD.PrescriptionDetailID})");
                return false;
            }

            if (preD.PrescriptionID <= 0 || preD.MedicineID <= 0)
            {
                errorMessage = "Prescription ID and medicine ID must be greater than zero.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(preD), "PrescriptionID and MedicineID must be greater than zero."),
                    $"Invalid PrescriptionID or MedicineID in PrescriptionDetailsServices (PrescriptionID = {preD.PrescriptionID}, MedicineID = {preD.MedicineID})");
                return false;
            }

            string normalizedDosage = preD.Dosage?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(normalizedDosage) || normalizedDosage.Length > 100)
            {
                errorMessage = "Dosage is required and must be 100 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("Dosage is required and must be 100 characters or fewer.", nameof(preD.Dosage)),
                    $"Invalid Dosage in PrescriptionDetailsServices (Length = {normalizedDosage.Length})");
                return false;
            }

            string normalizedDuration = preD.Duration?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(normalizedDuration) || normalizedDuration.Length > 50)
            {
                errorMessage = "Duration is required and must be 50 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("Duration is required and must be 50 characters or fewer.", nameof(preD.Duration)),
                    $"Invalid Duration in PrescriptionDetailsServices (Length = {normalizedDuration.Length})");
                return false;
            }

            return true;
        }

        private static void NormalizePrescriptionDetailFields(PrescriptionDetail preD)
        {
            preD.Dosage = preD.Dosage.Trim();
            preD.Duration = preD.Duration.Trim();
        }
    }
}