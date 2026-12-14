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

        public async Task<int> AddNewPrescription(Prescription pres, CancellationToken ct = default)
        {
            if (pres == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(pres)),
                    "Prescription object is null in PrescriptionServices.AddNewPrescription");
                return -1;
            }

            if (pres.VisitID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(pres.VisitID), pres.VisitID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in PrescriptionServices.AddNewPrescription (VisitID = {pres.VisitID})");
                return -1;
            }

            if (!IsValidNotes(pres.Notes))
            {
                _logger.LogToConsole(
                    new ArgumentException("Notes cannot exceed 500 characters.", nameof(pres.Notes)),
                    $"Invalid Notes length in PrescriptionServices.AddNewPrescription (Length = {pres.Notes?.Trim().Length})");
                return -1;
            }

            try
            {
                pres.Notes = string.IsNullOrWhiteSpace(pres.Notes) ? null : pres.Notes.Trim();
                return await _repo.AddNewPrescription(pres, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PrescriptionServices.AddNewPrescription");
                return -1;
            }
        }

        public async Task<bool> UpdatePrescription(Prescription pres, CancellationToken ct = default)
        {
            if (pres == null || pres.PrescriptionID <= 0 || pres.VisitID <= 0)
            {
                _logger.LogToConsole(
                    pres == null
                        ? new ArgumentNullException(nameof(pres))
                        : new ArgumentOutOfRangeException(nameof(pres), "PrescriptionID and VisitID must be greater than zero."),
                    $"Invalid Prescription data in PrescriptionServices.UpdatePrescription (PrescriptionID = {pres?.PrescriptionID}, VisitID = {pres?.VisitID})");
                return false;
            }

            if (!IsValidNotes(pres.Notes))
            {
                _logger.LogToConsole(
                    new ArgumentException("Notes cannot exceed 500 characters.", nameof(pres.Notes)),
                    $"Invalid Notes length in PrescriptionServices.UpdatePrescription (PrescriptionID = {pres.PrescriptionID})");
                return false;
            }

            try
            {
                pres.Notes = string.IsNullOrWhiteSpace(pres.Notes) ? null : pres.Notes.Trim();
                return await _repo.UpdatePrescription(pres, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionServices.UpdatePrescription (PrescriptionID = {pres.PrescriptionID})");
                return false;
            }
        }

        public async Task<bool> DeletePrescription(int presID, CancellationToken ct = default)
        {
            if (presID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(presID), presID, "PrescriptionID must be greater than zero."),
                    $"Invalid PrescriptionID in PrescriptionServices.DeletePrescription (PrescriptionID = {presID})");
                return false;
            }

            try
            {
                return await _repo.DeletePrescription(presID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionServices.DeletePrescription (PrescriptionID = {presID})");
                return false;
            }
        }

        public async Task<Prescription?> GetPrescriptionInfoByVisitID(int visitID, CancellationToken ct = default)
        {
            if (visitID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(visitID), visitID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in PrescriptionServices.GetPrescriptionInfoByVisitID (VisitID = {visitID})");
                return null;
            }

            try
            {
                return await _repo.GetPrescriptionInfoByVisitID(visitID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PrescriptionServices.GetPrescriptionInfoByVisitID (VisitID = {visitID})");
                return null;
            }
        }

        public async Task<List<Prescription>?> GetAllPrescriptions(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllPrescriptions(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PrescriptionServices.GetAllPrescriptions");
                return null;
            }
        }
    }
}