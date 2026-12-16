using CMSData.Repos.Prescriptions;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.Prescriptions
{
    public class PrescriptionServices
    {
        private readonly PrescriptionRepo _repo;
        private readonly clsConsoleLogger _logger;

        public PrescriptionServices(PrescriptionRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        private bool IsValidNotes(string? notes)
        {
            if (string.IsNullOrWhiteSpace(notes))
                return true;

            return notes.Trim().Length <= 500;
        }

        public async Task<ServiceResult<int>> AddNewPrescription(Prescription pres, CancellationToken ct = default)
        {
            if (pres == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(pres)),
                    "Prescription object is null in PrescriptionServices.AddNewPrescription");
                return ServiceResult<int>.Failure("Prescription data is required.", enServiceErrorType.Validation);
            }

            if (pres.VisitID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(pres.VisitID), pres.VisitID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in PrescriptionServices.AddNewPrescription (VisitID = {pres.VisitID})");
                return ServiceResult<int>.Failure("Visit ID must be greater than zero.", enServiceErrorType.Validation);
            }

            if (!IsValidNotes(pres.Notes))
            {
                _logger.LogToConsole(
                    new ArgumentException("Notes cannot exceed 500 characters.", nameof(pres.Notes)),
                    $"Invalid Notes length in PrescriptionServices.AddNewPrescription (Length = {pres.Notes?.Trim().Length})");
                return ServiceResult<int>.Failure("Notes cannot exceed 500 characters.", enServiceErrorType.Validation);
            }

            try
            {
                pres.Notes = string.IsNullOrWhiteSpace(pres.Notes) ? null : pres.Notes.Trim();
                int newId = await _repo.AddNewPrescription(pres, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewPrescription"),
                        "Failed to insert prescription in PrescriptionServices.AddNewPrescription");
                    return ServiceResult<int>.Failure("Failed to create the prescription.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<int>.Success(newId);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PrescriptionServices.AddNewPrescription");
                return ServiceResult<int>.Failure("An unexpected error occurred while creating the prescription.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> UpdatePrescription(Prescription pres, CancellationToken ct = default)
        {
            if (pres == null || pres.PrescriptionID <= 0 || pres.VisitID <= 0)
            {
                _logger.LogToConsole(
                    pres == null
                        ? new ArgumentNullException(nameof(pres))
                        : new ArgumentOutOfRangeException(nameof(pres), "PrescriptionID and VisitID must be greater than zero."),
                    $"Invalid Prescription data in PrescriptionServices.UpdatePrescription (PrescriptionID = {pres?.PrescriptionID}, VisitID = {pres?.VisitID})");
                return ServiceResult.Failure("Valid prescription ID and visit ID are required.", enServiceErrorType.Validation);
            }

            if (!IsValidNotes(pres.Notes))
            {
                _logger.LogToConsole(
                    new ArgumentException("Notes cannot exceed 500 characters.", nameof(pres.Notes)),
                    $"Invalid Notes length in PrescriptionServices.UpdatePrescription (PrescriptionID = {pres.PrescriptionID})");
                return ServiceResult.Failure("Notes cannot exceed 500 characters.", enServiceErrorType.Validation);
            }

            try
            {
                pres.Notes = string.IsNullOrWhiteSpace(pres.Notes) ? null : pres.Notes.Trim();
                bool updated = await _repo.UpdatePrescription(pres, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Prescription with ID {pres.PrescriptionID} was not found or could not be updated"),
                        $"PrescriptionServices.UpdatePrescription: Repository returned false for PrescriptionID = {pres.PrescriptionID}");
                    return ServiceResult.Failure($"Prescription with ID {pres.PrescriptionID} was not found or could not be updated.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionServices.UpdatePrescription (PrescriptionID = {pres.PrescriptionID})");
                return ServiceResult.Failure("An unexpected error occurred while updating the prescription.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeletePrescription(int presID, CancellationToken ct = default)
        {
            if (presID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(presID), presID, "PrescriptionID must be greater than zero."),
                    $"Invalid PrescriptionID in PrescriptionServices.DeletePrescription (PrescriptionID = {presID})");
                return ServiceResult.Failure("Prescription ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                bool deleted = await _repo.DeletePrescription(presID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Prescription with ID {presID} was not found or could not be deleted"),
                        $"PrescriptionServices.DeletePrescription: Repository returned false for PrescriptionID = {presID}");
                    return ServiceResult.Failure($"Prescription with ID {presID} was not found or could not be deleted.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionServices.DeletePrescription (PrescriptionID = {presID})");
                return ServiceResult.Failure("An unexpected error occurred while deleting the prescription.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<Prescription>> GetPrescriptionInfoByVisitID(int visitID, CancellationToken ct = default)
        {
            if (visitID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(visitID), visitID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in PrescriptionServices.GetPrescriptionInfoByVisitID (VisitID = {visitID})");
                return ServiceResult<Prescription>.Failure("Visit ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                Prescription? prescription = await _repo.GetPrescriptionInfoByVisitID(visitID, ct);
                if (prescription == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Prescription for VisitID {visitID} was not found"),
                        $"PrescriptionServices.GetPrescriptionInfoByVisitID: VisitID = {visitID} not found");
                    return ServiceResult<Prescription>.Failure($"Prescription for visit ID {visitID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Prescription>.Success(prescription);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionServices.GetPrescriptionInfoByVisitID (VisitID = {visitID})");
                return ServiceResult<Prescription>.Failure("An unexpected error occurred while retrieving the prescription.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<Prescription>>> GetAllPrescriptions(CancellationToken ct = default)
        {
            try
            {
                List<Prescription> prescriptions = await _repo.GetAllPrescriptions(ct);
                return ServiceResult<List<Prescription>>.Success(prescriptions);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PrescriptionServices.GetAllPrescriptions");
                return ServiceResult<List<Prescription>>.Failure("An unexpected error occurred while retrieving prescriptions.", enServiceErrorType.Unexpected);
            }
        }
    }
}