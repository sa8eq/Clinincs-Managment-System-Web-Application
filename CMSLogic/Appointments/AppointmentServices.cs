using CMSData.Repos.Appointments;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.Appointments
{
    public class AppointmentServices
    {
        private readonly AppointmentRepo _repo;
        private readonly clsConsoleLogger _logger;

        public AppointmentServices(AppointmentRepo repo, clsConsoleLogger logger)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<List<AppointmentListItem>> GetAllAppointments(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllAppointments(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "AppointmentService.GetAllAppointments Failed");
                return new List<AppointmentListItem>();
            }
        }

        public async Task<Appointment?> GetAppointmentByID(int appointmentID, CancellationToken ct = default)
        {
            if (appointmentID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(appointmentID), "AppointmentID must be greater than zero"),
                    $"AppointmentService.GetAppointmentByID: Invalid AppointmentID = {appointmentID}");
                return null;
            }

            try
            {
                Appointment? appointment = await _repo.GetAppointmentByID(appointmentID, ct);
                if (appointment == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Appointment with ID {appointmentID} was not found"),
                        $"AppointmentService.GetAppointmentByID: AppointmentID = {appointmentID} not found");
                }
                return appointment;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"AppointmentService.GetAppointmentByID(AppointmentID = {appointmentID}) Failed");
                return null;
            }
        }

        public async Task<bool> CheckAppointmentConflict(
            int doctorID,
            DateTime appointmentDate,
            int excludeAppointmentID = -1,
            CancellationToken ct = default)
        {
            if (doctorID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doctorID), "DoctorID must be greater than zero"),
                    $"AppointmentService.CheckAppointmentConflict: Invalid DoctorID = {doctorID}");
                return false;
            }

            try
            {
                return await _repo.CheckAppointmentConflict(doctorID, appointmentDate, excludeAppointmentID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(
                    ex,
                    $"AppointmentService.CheckAppointmentConflict(DoctorID = {doctorID}, Date = {appointmentDate:O}) Failed");
                return false;
            }
        }

        public async Task<List<string>> GetBookedSlotsForDoctor(
            int doctorID,
            DateTime appointmentDate,
            CancellationToken ct = default)
        {
            if (doctorID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doctorID), "DoctorID must be greater than zero"),
                    $"AppointmentService.GetBookedSlotsForDoctor: Invalid DoctorID = {doctorID}");
                return new List<string>();
            }

            try
            {
                return await _repo.GetBookedSlotsForDoctor(doctorID, appointmentDate, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(
                    ex,
                    $"AppointmentService.GetBookedSlotsForDoctor(DoctorID = {doctorID}, Date = {appointmentDate:O}) Failed");
                return new List<string>();
            }
        }

        public async Task<int> AddNewAppointment(Appointment appointment, CancellationToken ct = default)
        {
            if (appointment == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(appointment), "Appointment cannot be null"),
                    "AppointmentService.AddNewAppointment: Appointment is null");
                return -1;
            }

            try
            {
                int newId = await _repo.AddNewAppointment(appointment, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewAppointment"),
                        $"AppointmentService.AddNewAppointment: Failed to insert appointment (DoctorID = {appointment.DoctorID})");
                }
                return newId;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(
                    ex,
                    $"AppointmentService.AddNewAppointment(DoctorID = {appointment.DoctorID}) Failed");
                return -1;
            }
        }

        public async Task<bool> UpdateAppointment(Appointment appointment, CancellationToken ct = default)
        {
            if (appointment == null || appointment.AppointmentID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid Appointment or AppointmentID"),
                    $"AppointmentService.UpdateAppointment: Validation failed (AppointmentID = {appointment?.AppointmentID})");
                return false;
            }

            try
            {
                bool updated = await _repo.UpdateAppointment(appointment, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to update Appointment with ID {appointment.AppointmentID}"),
                        $"AppointmentService.UpdateAppointment: Repository returned false for AppointmentID = {appointment.AppointmentID}");
                }
                return updated;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(
                    ex,
                    $"AppointmentService.UpdateAppointment(AppointmentID = {appointment.AppointmentID}) Failed");
                return false;
            }
        }
    }
}