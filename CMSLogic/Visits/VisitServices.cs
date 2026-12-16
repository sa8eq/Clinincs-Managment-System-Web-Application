using CMSData.Repos.Visits;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.Visits
{
    public class VisitServices
    {
        private readonly VisitRepo _repo;
        private readonly clsConsoleLogger _logger;

        public VisitServices(VisitRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<ServiceResult<Visit>> GetVisitInfoByID(int vID, CancellationToken ct = default)
        {
            if (vID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(vID), vID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in VisitServices.GetVisitInfoByID (vID = {vID})");
                return ServiceResult<Visit>.Failure("Visit ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                Visit? visit = await _repo.GetVisitInfoByID(vID, ct);
                if (visit == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Visit with ID {vID} was not found."),
                        $"VisitServices.GetVisitInfoByID: vID = {vID} not found");
                    return ServiceResult<Visit>.Failure($"Visit with ID {vID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Visit>.Success(visit);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitServices.GetVisitInfoByID (vID = {vID})");
                return ServiceResult<Visit>.Failure("An unexpected error occurred while retrieving the visit.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<Visit>>> GetAllVisit(CancellationToken ct = default)
        {
            try
            {
                List<Visit> visits = await _repo.GetAllVisit(ct);
                return ServiceResult<List<Visit>>.Success(visits);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in VisitServices.GetAllVisit");
                return ServiceResult<List<Visit>>.Failure("An unexpected error occurred while retrieving visits.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<Visit>> GetVisitInfoByAppointmentID(int appID, CancellationToken ct = default)
        {
            if (appID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(appID), appID, "AppointmentID must be greater than zero."),
                    $"Invalid AppointmentID in VisitServices.GetVisitInfoByAppointmentID (appID = {appID})");
                return ServiceResult<Visit>.Failure("Appointment ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                Visit? visit = await _repo.GetVisitInfoByAppointmentID(appID, ct);
                if (visit == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Visit for AppointmentID {appID} was not found."),
                        $"VisitServices.GetVisitInfoByAppointmentID: appID = {appID} not found");
                    return ServiceResult<Visit>.Failure($"Visit for appointment ID {appID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Visit>.Success(visit);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitServices.GetVisitInfoByAppointmentID (appID = {appID})");
                return ServiceResult<Visit>.Failure("An unexpected error occurred while retrieving the visit.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<int>> AddNewVisit(Visit v, CancellationToken ct = default)
        {
            if (!ValidateVisit(v, isUpdate: false, out string validationError))
                return ServiceResult<int>.Failure(validationError, enServiceErrorType.Validation);

            try
            {
                NormalizeVisit(v!);

                Visit? existingVisit = await _repo.GetVisitInfoByAppointmentID(v!.AppointmentID, ct);
                if (existingVisit != null)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"A visit already exists for AppointmentID {v.AppointmentID}."),
                        $"Duplicate visit in VisitServices.AddNewVisit (AppointmentID = {v.AppointmentID})");
                    return ServiceResult<int>.Failure($"A visit already exists for appointment ID {v.AppointmentID}.", enServiceErrorType.Conflict);
                }

                // TODO: Add appointment status / visit-invoice / insurance business rules during the final review phase.
                int newId = await _repo.AddNewVisit(v, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewVisit"),
                        $"Failed to insert visit in VisitServices.AddNewVisit (AppointmentID = {v.AppointmentID})");
                    return ServiceResult<int>.Failure("Failed to create the visit.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<int>.Success(newId);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitServices.AddNewVisit (AppointmentID = {v.AppointmentID})");
                return ServiceResult<int>.Failure("An unexpected error occurred while creating the visit.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> UpdateVisit(Visit v, CancellationToken ct = default)
        {
            if (!ValidateVisit(v, isUpdate: true, out string validationError))
                return ServiceResult.Failure(validationError, enServiceErrorType.Validation);

            try
            {
                Visit? existingVisit = await _repo.GetVisitInfoByID(v!.VisitID, ct);
                if (existingVisit == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Visit with ID {v.VisitID} was not found."),
                        $"Visit not found in VisitServices.UpdateVisit (VisitID = {v.VisitID})");
                    return ServiceResult.Failure($"Visit with ID {v.VisitID} was not found.", enServiceErrorType.NotFound);
                }

                NormalizeVisit(v);

                bool updated = await _repo.UpdateVisit(v, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to update visit with ID {v.VisitID}"),
                        $"VisitServices.UpdateVisit: Repository returned false for VisitID = {v.VisitID}");
                    return ServiceResult.Failure($"Failed to update visit with ID {v.VisitID}.", enServiceErrorType.Unexpected);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitServices.UpdateVisit (VisitID = {v?.VisitID})");
                return ServiceResult.Failure("An unexpected error occurred while updating the visit.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeleteVisit(int vID, CancellationToken ct = default)
        {
            if (vID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(vID), vID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in VisitServices.DeleteVisit (vID = {vID})");
                return ServiceResult.Failure("Visit ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                bool deleted = await _repo.DeleteVisit(vID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Visit with ID {vID} was not found or could not be deleted."),
                        $"VisitServices.DeleteVisit: Repository returned false for vID = {vID}");
                    return ServiceResult.Failure($"Visit with ID {vID} was not found or could not be deleted.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitServices.DeleteVisit (vID = {vID})");
                return ServiceResult.Failure("An unexpected error occurred while deleting the visit.", enServiceErrorType.Unexpected);
            }
        }

        private bool ValidateVisit(Visit? v, bool isUpdate, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (v == null)
            {
                errorMessage = "Visit data is required.";
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(v)),
                    $"Visit object is null in VisitServices.{(isUpdate ? "UpdateVisit" : "AddNewVisit")}");
                return false;
            }

            if (isUpdate && v.VisitID <= 0)
            {
                errorMessage = "Visit ID must be greater than zero.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(v.VisitID), v.VisitID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in VisitServices.UpdateVisit (VisitID = {v.VisitID})");
                return false;
            }

            if (v.AppointmentID <= 0)
            {
                errorMessage = "Appointment ID must be greater than zero.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(v.AppointmentID), v.AppointmentID, "AppointmentID must be greater than zero."),
                    $"Invalid AppointmentID in VisitServices (AppointmentID = {v.AppointmentID})");
                return false;
            }

            if (v.VisitDate == default)
            {
                errorMessage = "Visit date is required.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(v.VisitDate), v.VisitDate, "VisitDate is required."),
                    $"Invalid VisitDate in VisitServices (VisitDate = {v.VisitDate})");
                return false;
            }

            string? bp = string.IsNullOrWhiteSpace(v.VitalSigns_BP) ? null : v.VitalSigns_BP.Trim();
            if (bp != null && bp.Length > 20)
            {
                errorMessage = "Blood pressure must be 20 characters or fewer when provided.";
                _logger.LogToConsole(
                    new ArgumentException("VitalSigns_BP must be 20 characters or fewer when provided.", nameof(v.VitalSigns_BP)),
                    $"Invalid VitalSigns_BP length in VisitServices (Length = {bp.Length})");
                return false;
            }

            if (v.VitalSigns_Pulse.HasValue && (v.VitalSigns_Pulse.Value <= 0 || v.VitalSigns_Pulse.Value > 300))
            {
                errorMessage = "Pulse must be between 1 and 300.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(v.VitalSigns_Pulse), v.VitalSigns_Pulse.Value, "VitalSigns_Pulse must be between 1 and 300."),
                    $"Invalid VitalSigns_Pulse in VisitServices (Pulse = {v.VitalSigns_Pulse.Value})");
                return false;
            }

            if (v.VitalSigns_Temp.HasValue)
            {
                decimal roundedTemp = Math.Round(v.VitalSigns_Temp.Value, 1, MidpointRounding.AwayFromZero);
                if (roundedTemp < 25.0m || roundedTemp > 45.0m)
                {
                    errorMessage = "Temperature must be between 25.0 and 45.0.";
                    _logger.LogToConsole(
                        new ArgumentOutOfRangeException(nameof(v.VitalSigns_Temp), v.VitalSigns_Temp.Value, "VitalSigns_Temp must be between 25.0 and 45.0."),
                        $"Invalid VitalSigns_Temp in VisitServices (Temp = {v.VitalSigns_Temp.Value})");
                    return false;
                }
            }

            return true;
        }

        private static void NormalizeVisit(Visit v)
        {
            v.Symptoms = string.IsNullOrWhiteSpace(v.Symptoms) ? null : v.Symptoms.Trim();
            v.Diagnosis = string.IsNullOrWhiteSpace(v.Diagnosis) ? null : v.Diagnosis.Trim();
            v.VitalSigns_BP = string.IsNullOrWhiteSpace(v.VitalSigns_BP) ? null : v.VitalSigns_BP.Trim();
            if (v.VitalSigns_Temp.HasValue)
            {
                v.VitalSigns_Temp = Math.Round(v.VitalSigns_Temp.Value, 1, MidpointRounding.AwayFromZero);
            }
        }
    }
}