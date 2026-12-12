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
            if (preD == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(preD)),
                    "PrescriptionDetail object is null in PrescriptionDetailsServices.AddNewPrescriptionDetail");
                return -1;
            }

            if (preD.PrescriptionID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(preD.PrescriptionID), preD.PrescriptionID, "PrescriptionID must be greater than zero."),
                    $"Invalid PrescriptionID in PrescriptionDetailsServices.AddNewPrescriptionDetail (PrescriptionID = {preD.PrescriptionID})");
                return -1;
            }

            try
            {
                return await _repo.AddNewPrescriptionDetail(preD, ct);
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
            if (preD == null || preD.PrescriptionDetailID <= 0)
            {
                _logger.LogToConsole(
                    preD == null
                        ? new ArgumentNullException(nameof(preD))
                        : new ArgumentOutOfRangeException(nameof(preD.PrescriptionDetailID), preD.PrescriptionDetailID, "PrescriptionDetailID must be greater than zero."),
                    $"Invalid PrescriptionDetail data in PrescriptionDetailsServices.UpdatePrescriptionDetail (PrescriptionDetailID = {preD?.PrescriptionDetailID})");
                return false;
            }

            try
            {
                return await _repo.UpdatePrescriptionDetail(preD, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionDetailsServices.UpdatePrescriptionDetail (PrescriptionDetailID = {preD.PrescriptionDetailID})");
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
    }
}