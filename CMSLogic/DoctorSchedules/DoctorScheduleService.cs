using CMSData.Repos.DoctorSchedules;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.DoctorSchedules
{
    public class DoctorScheduleService
    {
        private readonly DoctorScheduleRepo _repo;
        private readonly clsConsoleLogger _logger;
        public DoctorScheduleService(DoctorScheduleRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }
        public Task<List<int>> AddDoctorScheduleAsync(List<DoctorSchedule> schedules, CancellationToken ct = default)
        {
            if (schedules is null || schedules.Count <= 0 || schedules.Any(i => i is null || i.DoctorID <= 0))
                return Task.FromResult(new List<int>());

            return _repo.AddDoctorSchedule(schedules, ct);
        }
        public Task<List<DoctorSchedule>> GetDoctorScheduleByDoctorIDAsync(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
                return Task.FromResult(new List<DoctorSchedule>());

            return _repo.GetDoctorScheduleByDoctorID(doctorID, ct);
        }
        public Task<bool> DeleteDoctorSchedulesByDoctorIDAsync(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
                return Task.FromResult(false);

            return _repo.DeleteDoctorSchedulesByDoctorID(doctorID, ct);
        }
        public async Task<List<int>> UpdateDoctorScheduleAsync(List<DoctorSchedule> newSchedules, CancellationToken ct = default)
        {
            if (newSchedules is null || newSchedules.Count == 0)
            {
                return new List<int>();
            }
            if (newSchedules.Any(i => i.DoctorID <= 0))
            {
                return new List<int>();
            }

            bool deleted = await _repo.DeleteDoctorSchedulesByDoctorID(newSchedules[0].DoctorID, ct);
            if (!deleted)
            {
                return new List<int>();
            }
            return await _repo.AddDoctorSchedule(newSchedules, ct);
        }
    }
}
