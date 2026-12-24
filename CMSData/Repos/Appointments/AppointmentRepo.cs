using CMSEntities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.Appointments
{
    public class AppointmentRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public AppointmentRepo(CMSDbContext dbContext, clsConsoleLogger logger)
        {
            _dbcontext = dbContext;
            _logger = logger;
        }

        public async Task<AppointmentListItem?> GetAppointmentByID(int appointmentID, CancellationToken ct = default)
        {
            if (appointmentID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(appointmentID), appointmentID, "AppointmentID must be greater than zero."),
                    $"Invalid AppointmentID in AppointmentRepo.GetAppointmentByID (appointmentID = {appointmentID})");
                return null;
            }

            try
            {
                var param = new SqlParameter("@AppointmentID", SqlDbType.Int) { Value = appointmentID };

                var results = await _dbcontext.Database
                    .SqlQueryRaw<AppointmentListItem>("EXEC dbo.SP_GetAppointmentByID @AppointmentID", param)
                    .ToListAsync(ct);

                return results.FirstOrDefault();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in AppointmentRepo.GetAppointmentByID (appointmentID = {appointmentID})");
                return null;
            }
        }

        public async Task<List<AppointmentListItem>> GetAllAppointments(
    int pageNumber = 1,
    int pageSize = 10,
    CancellationToken ct = default)
        {
            int safePageNumber = pageNumber < 1 ? 1 : pageNumber;
            int safePageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 100);

            try
            {
                var pageNumberParam = new SqlParameter("@PageNumber", safePageNumber);
                var pageSizeParam = new SqlParameter("@PageSize", safePageSize);

                return await _dbcontext.Database
                    .SqlQueryRaw<AppointmentListItem>(
                        "EXEC dbo.SP_GetAllAppointments @PageNumber = @PageNumber, @PageSize = @PageSize",
                        pageNumberParam,
                        pageSizeParam)
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in AppointmentRepo.GetAllAppointments");
                return new List<AppointmentListItem>();
            }
        }

        public async Task<bool> CheckAppointmentConflict(
            int doctorID,
            DateTime appointmentDate,
            int excludeAppointmentID = -1,
            CancellationToken ct = default)
        {
            if (doctorID <= 0 || appointmentDate == default)
            {
                _logger.LogToConsole(
                    new ArgumentException("DoctorID must be greater than zero and AppointmentDate must be valid."),
                    $"Invalid parameters in AppointmentRepo.CheckAppointmentConflict (doctorID = {doctorID}, date = {appointmentDate:yyyy-MM-dd HH:mm}, exclude = {excludeAppointmentID})");
                return false;
            }

            try
            {
                return await _dbcontext.Appointments
                    .AsNoTracking()
                    .AnyAsync(a => a.DoctorID == doctorID
                                && a.AppointmentDate == appointmentDate
                                && a.AppointmentID != excludeAppointmentID
                                && a.Status != "Cancelled", ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(
                    ex,
                    $"Error in AppointmentRepo.CheckAppointmentConflict (doctorID = {doctorID}, date = {appointmentDate:yyyy-MM-dd HH:mm}, exclude = {excludeAppointmentID})");
                return false;
            }
        }

        public async Task<List<string>> GetBookedSlotsForDoctor(
            int doctorID,
            DateTime appointmentDate,
            CancellationToken ct = default)
        {
            if (doctorID <= 0 || appointmentDate == default)
            {
                _logger.LogToConsole(
                    new ArgumentException("DoctorID must be greater than zero and AppointmentDate must be valid."),
                    $"Invalid parameters in AppointmentRepo.GetBookedSlotsForDoctor (doctorID = {doctorID}, date = {appointmentDate:yyyy-MM-dd})");
                return new List<string>();
            }

            try
            {
                var startOfDay = appointmentDate.Date;
                var endOfDay = startOfDay.AddDays(1);

                var dates = await _dbcontext.Appointments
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
            catch (Exception ex)
            {
                _logger.LogToConsole(
                    ex,
                    $"Error in AppointmentRepo.GetBookedSlotsForDoctor (doctorID = {doctorID}, date = {appointmentDate:yyyy-MM-dd})");
                return new List<string>();
            }
        }

        public async Task<int> AddNewAppointment(Appointment appointment, CancellationToken ct = default)
        {
            if (appointment == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(appointment)),
                    "Appointment object is null in AppointmentRepo.AddNewAppointment");
                return -1;
            }

            if (appointment.PatientID <= 0 || appointment.DoctorID <= 0 || appointment.UserID <= 0 || appointment.ServiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("PatientID, DoctorID, UserID, and ServiceID must be greater than zero."),
                    $"Invalid Appointment data in AppointmentRepo.AddNewAppointment (patientID = {appointment.PatientID}, doctorID = {appointment.DoctorID}, userID = {appointment.UserID}, serviceID = {appointment.ServiceID})");
                return -1;
            }

            try
            {
                appointment.Notes = string.IsNullOrEmpty(appointment.Notes) ? null : appointment.Notes;

                await _dbcontext.Appointments.AddAsync(appointment, ct);
                await _dbcontext.SaveChangesAsync(ct);

                return appointment.AppointmentID > 0 ? appointment.AppointmentID : -1;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(
                    ex,
                    $"Error in AppointmentRepo.AddNewAppointment (patientID = {appointment.PatientID}, doctorID = {appointment.DoctorID})");
                return -1;
            }
        }

        public async Task<bool> UpdateAppointment(Appointment appointment, CancellationToken ct = default)
        {
            if (appointment == null || appointment.AppointmentID <= 0)
            {
                _logger.LogToConsole(
                    appointment == null
                        ? new ArgumentNullException(nameof(appointment))
                        : new ArgumentOutOfRangeException(nameof(appointment.AppointmentID), appointment.AppointmentID, "AppointmentID must be greater than zero."),
                    $"Invalid Appointment data in AppointmentRepo.UpdateAppointment (appointmentID = {appointment?.AppointmentID})");
                return false;
            }

            if (appointment.PatientID <= 0 || appointment.DoctorID <= 0 || appointment.UserID <= 0 || appointment.ServiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("PatientID, DoctorID, UserID, and ServiceID must be greater than zero."),
                    $"Invalid Appointment fields in AppointmentRepo.UpdateAppointment (appointmentID = {appointment.AppointmentID})");
                return false;
            }

            try
            {
                var existing = await _dbcontext.Appointments
                    .FirstOrDefaultAsync(a => a.AppointmentID == appointment.AppointmentID, ct);

                if (existing == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Appointment with ID {appointment.AppointmentID} was not found."),
                        $"Appointment not found in AppointmentRepo.UpdateAppointment (appointmentID = {appointment.AppointmentID})");
                    return false;
                }

                existing.PatientID = appointment.PatientID;
                existing.DoctorID = appointment.DoctorID;
                existing.UserID = appointment.UserID;
                existing.AppointmentDate = appointment.AppointmentDate;
                existing.Status = appointment.Status;
                existing.ServiceID = appointment.ServiceID;
                existing.Notes = string.IsNullOrEmpty(appointment.Notes) ? null : appointment.Notes;

                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in AppointmentRepo.UpdateAppointment (appointmentID = {appointment.AppointmentID})");
                return false;
            }
        }
    }
}