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

        public async Task<int> AddNewPrescriptionDetail(PrescriptionDetail preD, CancellationToken ct = default)
        {
            if (!ValidatePrescriptionDetail(preD, isUpdate: false))
                return -1;

            try
            {
                NormalizePrescriptionDetailFields(preD!);
                return await _repo.AddNewPrescriptionDetail(preD!, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PrescriptionDetailsServices.AddNewPrescriptionDetail");
                return -1;
            }
        }

        public async Task<bool> UpdatePrescriptionDetail(PrescriptionDetail preD, CancellationToken ct = default)
        {
            if (!ValidatePrescriptionDetail(preD, isUpdate: true))
                return false;

            try
            {
                NormalizePrescriptionDetailFields(preD!);
                return await _repo.UpdatePrescriptionDetail(preD!, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionDetailsServices.UpdatePrescriptionDetail (PrescriptionDetailID = {preD!.PrescriptionDetailID})");
                return false;
            }
        }

        public async Task<bool> DeletePrescriptionDetail(int preDID, CancellationToken ct = default)
        {
            if (preDID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(preDID), preDID, "PrescriptionDetailID must be greater than zero."),
                    $"Invalid PrescriptionDetailID in PrescriptionDetailsServices.DeletePrescriptionDetail (PrescriptionDetailID = {preDID})");
                return false;
            }

            try
            {
                return await _repo.DeletePrescriptionDetail(preDID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionDetailsServices.DeletePrescriptionDetail (PrescriptionDetailID = {preDID})");
                return false;
            }
        }

        public async Task<List<PrescriptionDetail>?> GetPrescriptionDetailsByPrescriptionID(int PresID, CancellationToken ct = default)
        {
            if (PresID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(PresID), PresID, "PrescriptionID must be greater than zero."),
                    $"Invalid PrescriptionID in PrescriptionDetailsServices.GetPrescriptionDetailsByPrescriptionID (PrescriptionID = {PresID})");
                return null;
            }

            try
            {
                return await _repo.GetPrescriptionDetailsByPrescriptionID(PresID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionDetailsServices.GetPrescriptionDetailsByPrescriptionID (PrescriptionID = {PresID})");
                return null;
            }
        }

        public async Task<bool> DeletePrescriptionDetailsByPrescriptionID(int PresID, CancellationToken ct = default)
        {
            if (PresID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(PresID), PresID, "PrescriptionID must be greater than zero."),
                    $"Invalid PrescriptionID in PrescriptionDetailsServices.DeletePrescriptionDetailsByPrescriptionID (PrescriptionID = {PresID})");
                return false;
            }

            try
            {
                List<PrescriptionDetail>? existingDetails = await _repo.GetPrescriptionDetailsByPrescriptionID(PresID, ct);
                if (existingDetails == null || existingDetails.Count == 0)
                    return false;

                return await _repo.DeletePrescriptionDetailsByPrescriptionID(PresID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionDetailsServices.DeletePrescriptionDetailsByPrescriptionID (PrescriptionID = {PresID})");
                return false;
            }
        }

        public async Task<List<PrescriptionDetail>?> GetAllPrescriptionDetails(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllPrescriptionDetails(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PrescriptionDetailsServices.GetAllPrescriptionDetails");
                return null;
            }
        }

        private bool ValidatePrescriptionDetail(PrescriptionDetail? preD, bool isUpdate)
        {
            if (preD == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(preD)),
                    $"PrescriptionDetail object is null in PrescriptionDetailsServices.{(isUpdate ? "UpdatePrescriptionDetail" : "AddNewPrescriptionDetail")}");
                return false;
            }

            if (isUpdate && preD.PrescriptionDetailID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(preD.PrescriptionDetailID), preD.PrescriptionDetailID, "PrescriptionDetailID must be greater than zero."),
                    $"Invalid PrescriptionDetailID in PrescriptionDetailsServices.UpdatePrescriptionDetail (PrescriptionDetailID = {preD.PrescriptionDetailID})");
                return false;
            }

            if (preD.PrescriptionID <= 0 || preD.MedicineID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(preD), "PrescriptionID and MedicineID must be greater than zero."),
                    $"Invalid PrescriptionID or MedicineID in PrescriptionDetailsServices (PrescriptionID = {preD.PrescriptionID}, MedicineID = {preD.MedicineID})");
                return false;
            }

            string normalizedDosage = preD.Dosage?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(normalizedDosage) || normalizedDosage.Length > 100)
            {
                _logger.LogToConsole(
                    new ArgumentException("Dosage is required and must be 100 characters or fewer.", nameof(preD.Dosage)),
                    $"Invalid Dosage in PrescriptionDetailsServices (Length = {normalizedDosage.Length})");
                return false;
            }

            string normalizedDuration = preD.Duration?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(normalizedDuration) || normalizedDuration.Length > 50)
            {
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