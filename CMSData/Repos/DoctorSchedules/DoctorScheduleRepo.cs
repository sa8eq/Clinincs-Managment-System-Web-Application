using CMSEntities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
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
        public async Task<List<int>> AddDoctorSchedule(List<DoctorSchedule> docScheds, CancellationToken ct = default)
        {
            List<int> ids = new List<int>();
            if (docScheds == null || docScheds.Count == 0)
                return ids;

            try
            {
                await _dbcontext.DoctorSchedules.AddRangeAsync(docScheds, ct);
                await _dbcontext.SaveChangesAsync(ct);

                ids = docScheds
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
                    $"AddDoctorSchedule(count={docScheds?.Count ?? 0}, doctorID={docScheds?.FirstOrDefault()?.DoctorID ?? -1}) Failed");
                return new List<int>();
            }
        }
        public async Task<List<DoctorSchedule>> GetDoctorScheduleByDoctorID(int doctorID, CancellationToken ct = default)
        {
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
            try
            {
                await _dbcontext.Database.ExecuteSqlInterpolatedAsync($"EXEC dbo.SP_DeleteDoctorSchedulesByDoctorID @DoctorID = {doctorID}",ct);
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
