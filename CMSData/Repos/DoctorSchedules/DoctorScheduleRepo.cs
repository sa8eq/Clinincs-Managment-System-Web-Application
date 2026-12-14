using CMSEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.DoctorSchedules
{
    public class DoctorScheduleRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public DoctorScheduleRepo(CMSDbContext dbContext, clsConsoleLogger logger)
        {
            _dbcontext = dbContext;
            _logger = logger;
        }

        private static bool IsValidSchedule(DoctorSchedule sched)
        {
            // DayOfWeek: 0 = Sunday .. 4 = Thursday (عدّل الحد الأعلى حسب ترميز أيام الدوام لديك)
            return sched != null &&
                   sched.DoctorID > 0 &&
                   sched.DayOfWeek >= 0 &&
                   sched.DayOfWeek <= 4 &&
                   sched.EndTime > sched.StartTime;
        }

        public async Task<List<int>> AddDoctorSchedule(List<DoctorSchedule> docScheds, CancellationToken ct = default)
        {
            List<int> ids = new List<int>();
            if (docScheds == null || docScheds.Count == 0)
                return ids;

            var validSchedules = docScheds.Where(IsValidSchedule).ToList();
            if (validSchedules.Count == 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("No valid DoctorSchedule items to add (check DoctorID, DayOfWeek [Sun-Thu], and StartTime < EndTime)."),
                    $"AddDoctorSchedule rejected invalid items (count={docScheds.Count})");
                return ids;
            }

            try
            {
                await _dbcontext.DoctorSchedules.AddRangeAsync(validSchedules, ct);
                await _dbcontext.SaveChangesAsync(ct);

                ids = validSchedules
                    .Where(s => s.ScheduleID > 0)
                    .Select(s => s.ScheduleID)
                    .ToList();

                return ids;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(
                    ex,
                    $"AddDoctorSchedule(count={validSchedules.Count}, doctorID={validSchedules.FirstOrDefault()?.DoctorID ?? -1}) Failed");
                return new List<int>();
            }
        }

        public async Task<List<DoctorSchedule>> GetDoctorScheduleByDoctorID(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
                return new List<DoctorSchedule>();

            try
            {
                return await _dbcontext.DoctorSchedules
                    .FromSqlInterpolated($"EXEC dbo.SP_GetDoctorScheduleByDoctorID @DoctorID = {doctorID}")
                    .AsNoTracking()
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"GetDoctorScheduleByDoctorID(doctorID={doctorID})");
                return new List<DoctorSchedule>();
            }
        }

        public async Task<bool> DeleteDoctorSchedulesByDoctorID(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
                return false;

            try
            {
                await _dbcontext.Database.ExecuteSqlInterpolatedAsync($"EXEC dbo.SP_DeleteDoctorSchedulesByDoctorID @DoctorID = {doctorID}", ct);
                return true;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DeleteDoctorSchedulesByDoctorID(doctorID={doctorID})");
                return false;
            }
        }
    }
}