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

        public async Task<Visit?> GetVisitInfoByID(int vID, CancellationToken ct = default)
        {
            if (vID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(vID), vID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in VisitServices.GetVisitInfoByID (vID = {vID})");
                return null;
            }

            try
            {
                return await _repo.GetVisitInfoByID(vID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitServices.GetVisitInfoByID (vID = {vID})");
                return null;
            }
        }

        public async Task<List<Visit>?> GetAllVisit(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllVisit(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in VisitServices.GetAllVisit");
                return null;
            }
        }

        public async Task<Visit?> GetVisitInfoByAppointmentID(int appID, CancellationToken ct = default)
        {
            if (appID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(appID), appID, "AppointmentID must be greater than zero."),
                    $"Invalid AppointmentID in VisitServices.GetVisitInfoByAppointmentID (appID = {appID})");
                return null;
            }

            try
            {
                return await _repo.GetVisitInfoByAppointmentID(appID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitServices.GetVisitInfoByAppointmentID (appID = {appID})");
                return null;
            }
        }

        public async Task<int> AddNewVisit(Visit v, CancellationToken ct = default)
        {
            if (!ValidateVisit(v, isUpdate: false))
                return -1;

            try
            {
                NormalizeVisit(v!);

                Visit? existingVisit = await _repo.GetVisitInfoByAppointmentID(v!.AppointmentID, ct);
                if (existingVisit != null)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"A visit already exists for AppointmentID {v.AppointmentID}."),
                        $"Duplicate visit in VisitServices.AddNewVisit (AppointmentID = {v.AppointmentID})");
                    return -1;
                }

                // TODO: Add appointment status / visit-invoice / insurance business rules during the final review phase.
                return await _repo.AddNewVisit(v, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitServices.AddNewVisit (AppointmentID = {v.AppointmentID})");
                return -1;
            }
        }

        public async Task<bool> UpdateVisit(Visit v, CancellationToken ct = default)
        {
            if (!ValidateVisit(v, isUpdate: true))
                return false;

            try
            {
                Visit? existingVisit = await _repo.GetVisitInfoByID(v!.VisitID, ct);
                if (existingVisit == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Visit with ID {v.VisitID} was not found."),
                        $"Visit not found in VisitServices.UpdateVisit (VisitID = {v.VisitID})");
                    return false;
                }

                NormalizeVisit(v);

                return await _repo.UpdateVisit(v, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitServices.UpdateVisit (VisitID = {v?.VisitID})");
                return false;
            }
        }

        public async Task<bool> DeleteVisit(int vID, CancellationToken ct = default)
        {
            if (vID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(vID), vID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in VisitServices.DeleteVisit (vID = {vID})");
                return false;
            }

            try
            {
                return await _repo.DeleteVisit(vID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitServices.DeleteVisit (vID = {vID})");
                return false;
            }
        }

        private bool ValidateVisit(Visit? v, bool isUpdate)
        {
            if (v == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(v)),
                    $"Visit object is null in VisitServices.{(isUpdate ? "UpdateVisit" : "AddNewVisit")}");
                return false;
            }

            if (isUpdate && v.VisitID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(v.VisitID), v.VisitID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in VisitServices.UpdateVisit (VisitID = {v.VisitID})");
                return false;
            }

            if (v.AppointmentID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(v.AppointmentID), v.AppointmentID, "AppointmentID must be greater than zero."),
                    $"Invalid AppointmentID in VisitServices (AppointmentID = {v.AppointmentID})");
                return false;
            }

            if (v.VisitDate == default)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(v.VisitDate), v.VisitDate, "VisitDate is required."),
                    $"Invalid VisitDate in VisitServices (VisitDate = {v.VisitDate})");
                return false;
            }

            string? bp = string.IsNullOrWhiteSpace(v.VitalSigns_BP) ? null : v.VitalSigns_BP.Trim();
            if (bp != null && bp.Length > 20)
            {
                _logger.LogToConsole(
                    new ArgumentException("VitalSigns_BP must be 20 characters or fewer when provided.", nameof(v.VitalSigns_BP)),
                    $"Invalid VitalSigns_BP length in VisitServices (Length = {bp.Length})");
                return false;
            }

            if (v.VitalSigns_Pulse.HasValue && (v.VitalSigns_Pulse.Value <= 0 || v.VitalSigns_Pulse.Value > 300))
            {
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