using CMSEntities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.Appointments
{
    public class AppointmentRepo
    {
        private readonly IDbContextFactory<CMSDbContext> _factory;
        private readonly clsConsoleLogger _logger;

        public AppointmentRepo(IDbContextFactory<CMSDbContext> factory, clsConsoleLogger logger)
        {
            _factory = factory;
            _logger = logger;
        }

        public async Task<Appointment?> GetAppointmentByID(int appointmentID, CancellationToken ct = default)
        {
            try
            {
                await using var db = await _factory.CreateDbContextAsync(ct);

                var param = new SqlParameter("@AppointmentID", SqlDbType.Int) { Value = appointmentID };

                var results = await db.Appointments
                    .FromSqlRaw("EXEC dbo.SP_GetAppointmentByID @AppointmentID", param)
                    .ToListAsync(ct);

                return results.FirstOrDefault();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is SqlException || ex is DbException || ex is InvalidOperationException)
            {
                _logger.LogToConsole(ex, $"GetAppointmentByID({appointmentID})");
                return null;
            }
        }

        public async Task<List<AppointmentListItem>> GetAllAppointments(CancellationToken ct = default)
        {
            try
            {
                await using var db = await _factory.CreateDbContextAsync(ct);

                return await db.Database
                    .SqlQueryRaw<AppointmentListItem>("EXEC dbo.SP_GetAllAppointments")
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is SqlException || ex is DbException || ex is InvalidOperationException)
            {
                _logger.LogToConsole(ex, "GetAllAppointments");
                return new List<AppointmentListItem>();
            }
        }

        public async Task<bool> CheckAppointmentConflict(int doctorID,DateTime appointmentDate,int excludeAppointmentID = -1,CancellationToken ct = default)
        {
            try
            {
                await using var db = await _factory.CreateDbContextAsync(ct);

                return await db.Appointments
                    .AsNoTracking()
                    .AnyAsync(a => a.DoctorID == doctorID && a.AppointmentDate == appointmentDate && a.AppointmentID != excludeAppointmentID && a.Status != "Cancelled",ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is SqlException || ex is DbException || ex is InvalidOperationException)
            {
                _logger.LogToConsole(
                    ex,
                    $"CheckAppointmentConflict(doctorID={doctorID}, date={appointmentDate:yyyy-MM-dd HH:mm}, exclude={excludeAppointmentID})");
                return false;
            }
        }

        public async Task<List<string>> GetBookedSlotsForDoctor(int doctorID,DateTime appointmentDate,CancellationToken ct = default)
        {
            try
            {
                await using var db = await _factory.CreateDbContextAsync(ct);

                var startOfDay = appointmentDate.Date;
                var endOfDay = startOfDay.AddDays(1);

                var dates = await db.Appointments
                    .AsNoTracking()
                    .Where(a => a.DoctorID == doctorID
                             && a.AppointmentDate >= startOfDay
                             && a.AppointmentDate < endOfDay
                             && a.Status != "Cancelled")
                    .Select(a => a.AppointmentDate)
                    .ToListAsync(ct);

                return dates
                    .Select(d => d.ToString("HH:mm"))
                    .Distinct()
                    .OrderBy(s => s)
                    .ToList();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is SqlException || ex is DbException || ex is InvalidOperationException)
            {
                _logger.LogToConsole(
                    ex,
                    $"GetBookedSlotsForDoctor(doctorID={doctorID}, date={appointmentDate:yyyy-MM-dd})");
                return new List<string>();
            }
        }

        public async Task<int> AddNewAppointment(Appointment appointment, CancellationToken ct = default)
        {
            try
            {
                await using var db = await _factory.CreateDbContextAsync(ct);

                appointment.Notes = string.IsNullOrEmpty(appointment.Notes) ? null : appointment.Notes;

                await db.Appointments.AddAsync(appointment, ct);
                await db.SaveChangesAsync(ct);

                return appointment.AppointmentID > 0 ? appointment.AppointmentID : -1;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is SqlException || ex is DbException || ex is InvalidOperationException || ex is DbUpdateException)
            {
                _logger.LogToConsole(
                    ex,
                    $"AddNewAppointment(patientID={appointment.PatientID}, doctorID={appointment.DoctorID})");
                return -1;
            }
        }

        public async Task<bool> UpdateAppointment(Appointment appointment, CancellationToken ct = default)
        {
            try
            {
                await using var db = await _factory.CreateDbContextAsync(ct);

                var existing = await db.Appointments
                    .FirstOrDefaultAsync(a => a.AppointmentID == appointment.AppointmentID, ct);

                if (existing == null)
                    return false;

                existing.PatientID = appointment.PatientID;
                existing.DoctorID = appointment.DoctorID;
                existing.UserID = appointment.UserID;
                existing.AppointmentDate = appointment.AppointmentDate;
                existing.Status = appointment.Status;
                existing.ServiceID = appointment.ServiceID;
                existing.Notes = string.IsNullOrEmpty(appointment.Notes) ? null : appointment.Notes;

                await db.SaveChangesAsync(ct);
                return true;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is SqlException || ex is DbException || ex is InvalidOperationException || ex is DbUpdateException)
            {
                _logger.LogToConsole(ex, $"UpdateAppointment(appointmentID={appointment.AppointmentID})");
                return false;
            }
        }
    }
}