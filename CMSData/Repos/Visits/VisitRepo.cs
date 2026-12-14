using CMSEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.Visits
{
    public class VisitRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public VisitRepo(CMSDbContext dbcontext, clsConsoleLogger logger)
        {
            _dbcontext = dbcontext;
            _logger = logger;
        }

        public async Task<Visit?> GetVisitInfoByID(int vID, CancellationToken ct = default)
        {
            if (vID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(vID), vID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in VisitRepo.GetVisitInfoByID (vID = {vID})");
                return null;
            }

            try
            {

                return await _dbcontext.Visits
                             .AsNoTracking()
                             .Include(v => v.Appointment)
                                 .ThenInclude(a => a!.Patient)
                                     .ThenInclude(p => p!.Person)
                             .Include(v => v.Appointment)
                                 .ThenInclude(a => a!.Doctor)
                                     .ThenInclude(d => d!.Person)
                             .FirstOrDefaultAsync(v => v.VisitID == vID, ct);

            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitRepo.GetVisitInfoByID (vID = {vID})");
                return null;
            }
        }

        public async Task<int> AddNewVisit(Visit v, CancellationToken ct = default)
        {
            if (v == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(v)),
                    "Visit object is null in VisitRepo.AddNewVisit");
                return -1;
            }
            if (v.AppointmentID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(v.AppointmentID), v.AppointmentID, "AppointmentID must be greater than zero."),
                    $"Invalid AppointmentID in VisitRepo.AddNewVisit (AppointmentID = {v.AppointmentID})");
                return -1;
            }
            try
            {

                await _dbcontext.Visits.AddAsync(v, ct);
                await _dbcontext.SaveChangesAsync(ct);
                return v.VisitID;

            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in VisitRepo.AddNewVisit");
                return -1;
            }
        }

        public async Task<bool> UpdateVisit(Visit v, CancellationToken ct = default)
        {
            if (v == null || v.VisitID <= 0)
            {
                _logger.LogToConsole(
                    v == null
                        ? new ArgumentNullException(nameof(v))
                        : new ArgumentOutOfRangeException(nameof(v.VisitID), v.VisitID, "VisitID must be greater than zero."),
                    $"Invalid Visit data in VisitRepo.UpdateVisit (VisitID = {v?.VisitID})");
                return false;
            }

            try
            {
                Visit? s = await _dbcontext.Visits.FirstOrDefaultAsync(s=>s.VisitID == v.VisitID, ct);
                if (s == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Visit with ID {v.VisitID} was not found."),
                        $"Visit not found in VisitRepo.UpdateVisit (VisitID = {v.VisitID})");
                    return false;
                }
                s.Diagnosis = v.Diagnosis;
                s.Symptoms = v.Symptoms;
                s.VitalSigns_BP = v.VitalSigns_BP;
                s.VitalSigns_Pulse = v.VitalSigns_Pulse;
                s.VitalSigns_Temp = v.VitalSigns_Temp;

                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitRepo.UpdateVisit (VisitID = {v.VisitID})");
                return false;
            }
        }

        public async Task<bool> DeleteVisit(int vID, CancellationToken ct = default)
        {
            if (vID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(vID), vID, "VisitID must be greater than zero."),
                    $"Invalid VisitID in VisitRepo.DeleteVisit (vID = {vID})");
                return false;
            }

            try
            {

                return await _dbcontext.Visits.Where(i => i.VisitID == vID).ExecuteDeleteAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitRepo.DeleteVisit (vID = {vID})");
                return false;
            }
        }

        public async Task<List<Visit>?> GetAllVisit(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.Visits.AsNoTracking()
                    .Include(i => i.Appointment)
                    .ThenInclude(i => i.Patient)
                    .ThenInclude(i => i.Person)
                    .Include(i => i.Appointment)
                    .ThenInclude(i => i.Doctor)
                    .ThenInclude(i => i.Person)
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in VisitRepo.GetAllVisit");
                return null;
            }
        }

        public async Task<Visit?> GetVisitInfoByAppointmentID(int appID, CancellationToken ct = default)
        {
            if (appID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(appID), appID, "AppointmentID must be greater than zero."),
                    $"Invalid AppointmentID in VisitRepo.GetVisitInfoByAppointmentID (appID = {appID})");
                return null;
            }

            try
            {
                return await _dbcontext.Visits.Include(i => i.Appointment)
                    .ThenInclude(i => i.Patient)
                    .ThenInclude(i => i.Person)
                    .Include(i => i.Appointment)
                    .ThenInclude(i => i.Doctor)
                    .ThenInclude(i => i.Person).AsNoTracking().FirstOrDefaultAsync(i=>i.AppointmentID == appID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in VisitRepo.GetVisitInfoByAppointmentID (appID = {appID})");
                return null;
            }
        }
    }
}