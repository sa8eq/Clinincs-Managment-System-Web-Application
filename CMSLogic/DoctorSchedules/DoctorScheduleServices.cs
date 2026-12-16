using CMSData.Repos.DoctorSchedules;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.DoctorSchedules
{
    public class DoctorScheduleServices
    {
        private const int MaxDayOfWeek = 4; // 0 = Sunday .. 4 = Thursday (عدّلها إلى 6 إذا كان الدوام يشمل كامل الأسبوع)

        private readonly DoctorScheduleRepo _repo;
        private readonly clsConsoleLogger _logger;

        public DoctorScheduleServices(DoctorScheduleRepo repo, clsConsoleLogger logger)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<ServiceResult<List<int>>> AddDoctorScheduleAsync(List<DoctorSchedule> schedules, CancellationToken ct = default)
        {
            if (!ValidateSchedulesList(schedules, nameof(AddDoctorScheduleAsync)))
            {
                return ServiceResult<List<int>>.Failure("Invalid schedule data provided.", enServiceErrorType.Validation);
            }

            try
            {
                List<int> ids = await _repo.AddDoctorSchedule(schedules!, ct);
                if (ids.Count == 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned empty ID list on AddDoctorSchedule"),
                        $"DoctorScheduleService.AddDoctorScheduleAsync: No IDs returned for DoctorID = {schedules![0].DoctorID}");
                    return ServiceResult<List<int>>.Failure("Failed to add doctor schedules.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<List<int>>.Success(ids);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "DoctorScheduleService.AddDoctorScheduleAsync Failed");
                return ServiceResult<List<int>>.Failure("An unexpected error occurred while adding doctor schedules.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<DoctorSchedule>>> GetDoctorScheduleByDoctorIDAsync(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doctorID), "DoctorID must be greater than zero"),
                    $"DoctorScheduleService.GetDoctorScheduleByDoctorIDAsync: Invalid DoctorID = {doctorID}");
                return ServiceResult<List<DoctorSchedule>>.Failure("Doctor ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                List<DoctorSchedule> schedules = await _repo.GetDoctorScheduleByDoctorID(doctorID, ct);
                return ServiceResult<List<DoctorSchedule>>.Success(schedules);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorScheduleService.GetDoctorScheduleByDoctorIDAsync(DoctorID = {doctorID}) Failed");
                return ServiceResult<List<DoctorSchedule>>.Failure("An unexpected error occurred while retrieving doctor schedules.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeleteDoctorSchedulesByDoctorIDAsync(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doctorID), "DoctorID must be greater than zero"),
                    $"DoctorScheduleService.DeleteDoctorSchedulesByDoctorIDAsync: Invalid DoctorID = {doctorID}");
                return ServiceResult.Failure("Doctor ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                bool deleted = await _repo.DeleteDoctorSchedulesByDoctorID(doctorID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to delete schedules for DoctorID = {doctorID}"),
                        $"DoctorScheduleService.DeleteDoctorSchedulesByDoctorIDAsync: Repository returned false for DoctorID = {doctorID}");
                    return ServiceResult.Failure($"Failed to delete schedules for doctor with ID {doctorID}.", enServiceErrorType.Unexpected);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorScheduleService.DeleteDoctorSchedulesByDoctorIDAsync(DoctorID = {doctorID}) Failed");
                return ServiceResult.Failure("An unexpected error occurred while deleting doctor schedules.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<int>>> UpdateDoctorScheduleAsync(List<DoctorSchedule> newSchedules, CancellationToken ct = default)
        {
            if (!ValidateSchedulesList(newSchedules, nameof(UpdateDoctorScheduleAsync)))
            {
                return ServiceResult<List<int>>.Failure("Invalid schedule data provided for update.", enServiceErrorType.Validation);
            }

            try
            {
                int doctorID = newSchedules![0].DoctorID;
                bool deleted = await _repo.DeleteDoctorSchedulesByDoctorID(doctorID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to delete existing schedules for DoctorID = {doctorID}"),
                        $"DoctorScheduleService.UpdateDoctorScheduleAsync: Delete failed for DoctorID = {doctorID}");
                    return ServiceResult<List<int>>.Failure($"Failed to clear existing schedules for doctor with ID {doctorID}.", enServiceErrorType.Unexpected);
                }

                List<int> newIds = await _repo.AddDoctorSchedule(newSchedules, ct);
                if (newIds.Count == 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to insert updated schedules for DoctorID = {doctorID}"),
                        $"DoctorScheduleService.UpdateDoctorScheduleAsync: AddDoctorSchedule returned empty list for DoctorID = {doctorID}");
                    return ServiceResult<List<int>>.Failure($"Failed to save updated schedules for doctor with ID {doctorID}.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<List<int>>.Success(newIds);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "DoctorScheduleService.UpdateDoctorScheduleAsync Failed");
                return ServiceResult<List<int>>.Failure("An unexpected error occurred while updating doctor schedules.", enServiceErrorType.Unexpected);
            }
        }

        private bool ValidateSchedulesList(List<DoctorSchedule>? schedules, string operationName)
        {
            if (schedules is null || schedules.Count == 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Schedules list cannot be null or empty.", nameof(schedules)),
                    $"DoctorScheduleService.{operationName}: Validation failed (empty or null list)");
                return false;
            }

            int expectedDoctorID = schedules[0]?.DoctorID ?? -1;
            if (expectedDoctorID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(schedules), "DoctorID must be greater than zero."),
                    $"DoctorScheduleService.{operationName}: Invalid DoctorID = {expectedDoctorID}");
                return false;
            }

            foreach (var item in schedules)
            {
                if (item is null)
                {
                    _logger.LogToConsole(
                        new ArgumentNullException(nameof(schedules), "Schedule item cannot be null."),
                        $"DoctorScheduleService.{operationName}: Null schedule item found");
                    return false;
                }

                if (item.DoctorID != expectedDoctorID)
                {
                    _logger.LogToConsole(
                        new ArgumentException("All schedule items must belong to the same DoctorID.", nameof(schedules)),
                        $"DoctorScheduleService.{operationName}: Mismatched DoctorID ({item.DoctorID} != {expectedDoctorID})");
                    return false;
                }

                if (item.DayOfWeek < 0 || item.DayOfWeek > MaxDayOfWeek)
                {
                    _logger.LogToConsole(
                        new ArgumentOutOfRangeException(nameof(item.DayOfWeek), item.DayOfWeek, $"DayOfWeek must be between 0 and {MaxDayOfWeek}."),
                        $"DoctorScheduleService.{operationName}: Invalid DayOfWeek = {item.DayOfWeek}");
                    return false;
                }

                if (item.StartTime < TimeSpan.Zero || item.EndTime > TimeSpan.FromHours(24) || item.EndTime <= item.StartTime)
                {
                    _logger.LogToConsole(
                        new ArgumentOutOfRangeException(nameof(item.StartTime), "Invalid StartTime or EndTime range (EndTime must be greater than StartTime)."),
                        $"DoctorScheduleService.{operationName}: Invalid time range ({item.StartTime} - {item.EndTime})");
                    return false;
                }
            }

            return true;
        }
    }
}