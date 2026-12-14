using CMSData.Repos.DoctorSchedules;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.DoctorSchedules
{
    public class DoctorScheduleServices
    {
        private readonly DoctorScheduleRepo _repo;
        private readonly clsConsoleLogger _logger;

        public DoctorScheduleServices(DoctorScheduleRepo repo, clsConsoleLogger logger)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<List<int>> AddDoctorScheduleAsync(List<DoctorSchedule> schedules, CancellationToken ct = default)
        {
            if (!ValidateSchedulesList(schedules, nameof(AddDoctorScheduleAsync)))
            {
                return new List<int>();
            }

            try
            {
                return await _repo.AddDoctorSchedule(schedules!, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "DoctorScheduleService.AddDoctorScheduleAsync Failed");
                return new List<int>();
            }
        }

        public async Task<List<DoctorSchedule>> GetDoctorScheduleByDoctorIDAsync(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doctorID), "DoctorID must be greater than zero"),
                    $"DoctorScheduleService.GetDoctorScheduleByDoctorIDAsync: Invalid DoctorID = {doctorID}");
                return new List<DoctorSchedule>();
            }

            try
            {
                return await _repo.GetDoctorScheduleByDoctorID(doctorID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorScheduleService.GetDoctorScheduleByDoctorIDAsync(DoctorID = {doctorID}) Failed");
                return new List<DoctorSchedule>();
            }
        }

        public async Task<bool> DeleteDoctorSchedulesByDoctorIDAsync(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doctorID), "DoctorID must be greater than zero"),
                    $"DoctorScheduleService.DeleteDoctorSchedulesByDoctorIDAsync: Invalid DoctorID = {doctorID}");
                return false;
            }

            try
            {
                return await _repo.DeleteDoctorSchedulesByDoctorID(doctorID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorScheduleService.DeleteDoctorSchedulesByDoctorIDAsync(DoctorID = {doctorID}) Failed");
                return false;
            }
        }

        public async Task<List<int>> UpdateDoctorScheduleAsync(List<DoctorSchedule> newSchedules, CancellationToken ct = default)
        {
            if (!ValidateSchedulesList(newSchedules, nameof(UpdateDoctorScheduleAsync)))
            {
                return new List<int>();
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
                    return new List<int>();
                }

                return await _repo.AddDoctorSchedule(newSchedules, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "DoctorScheduleService.UpdateDoctorScheduleAsync Failed");
                return new List<int>();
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

                if (item.DayOfWeek < 0 || item.DayOfWeek > 6)
                {
                    _logger.LogToConsole(
                        new ArgumentOutOfRangeException(nameof(item.DayOfWeek), item.DayOfWeek, "DayOfWeek must be between 0 and 6."),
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