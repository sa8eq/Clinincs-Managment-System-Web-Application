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
            if (schedules is null || schedules.Count <= 0 || schedules.Any(i => i is null || i.DoctorID <= 0))
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid schedules list or DoctorID"),
                    "DoctorScheduleService.AddDoctorScheduleAsync: Validation failed");
                return new List<int>();
            }

            try
            {
                return await _repo.AddDoctorSchedule(schedules, ct);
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
            if (newSchedules is null || newSchedules.Count == 0 || newSchedules.Any(i => i is null || i.DoctorID <= 0))
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid newSchedules list or DoctorID"),
                    "DoctorScheduleService.UpdateDoctorScheduleAsync: Validation failed");
                return new List<int>();
            }

            try
            {
                int doctorID = newSchedules[0].DoctorID;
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
    }
}