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
        private const int MaxNotesLength = 500;
        private const int MaxStatusLength = 20;

        private readonly AppointmentRepo _repo;
        private readonly clsConsoleLogger _logger;

        public AppointmentServices(AppointmentRepo repo, clsConsoleLogger logger)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<ServiceResult<List<AppointmentListItem>>> GetAllAppointments(int pageNumber = 1, int pageSize = 1, CancellationToken ct = default)
        {
            
            try
            {
                List<AppointmentListItem> apps = await _repo.GetAllAppointments(pageNumber, pageSize, ct);
                return ServiceResult<List<AppointmentListItem>>.Success(apps);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "AppointmentService.GetAllAppointments Failed");
                return ServiceResult<List<AppointmentListItem>>.Failure("AppointmentService.GetAllAppointments Failed", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<AppointmentListItem>> GetAppointmentByID(int appointmentID, CancellationToken ct = default)
        {
            if (appointmentID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(appointmentID), "AppointmentID must be greater than zero"),
                    $"AppointmentService.GetAppointmentByID: Invalid AppointmentID = {appointmentID}");
                return ServiceResult<AppointmentListItem>.Failure($"AppointmentID must be greater than zero. AppointmentService.GetAppointmentByID: Invalid AppointmentID = {appointmentID}");
            }

            try
            {
                AppointmentListItem appointment = await _repo.GetAppointmentByID(appointmentID, ct);
                if (appointment == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Appointment with ID {appointmentID} was not found"),
                        $"AppointmentService.GetAppointmentByID: AppointmentID = {appointmentID} not found");
                    return ServiceResult<AppointmentListItem>.Failure($"Appointment with ID {appointmentID} was not found", enServiceErrorType.NotFound);

                }
                return ServiceResult<AppointmentListItem>.Success(appointment);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"AppointmentService.GetAppointmentByID(AppointmentID = {appointmentID}) Failed");
                return ServiceResult<AppointmentListItem>.Failure("An unexpected error occurred while retrieving the appointment.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<bool>> CheckAppointmentConflict(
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
                return ServiceResult<bool>.Failure("Doctor ID must be greater than zero.", enServiceErrorType.Validation);
            }

            if (appointmentDate == default)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(appointmentDate), "AppointmentDate cannot be default"),
                    $"AppointmentService.CheckAppointmentConflict: Invalid AppointmentDate for DoctorID = {doctorID}");
                return ServiceResult<bool>.Failure("Appointment date is required.", enServiceErrorType.Validation);
            }

            try
            {
                bool hasConflict = await _repo.CheckAppointmentConflict(doctorID, appointmentDate, excludeAppointmentID, ct);
                return ServiceResult<bool>.Success(hasConflict);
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
                return ServiceResult<bool>.Failure(
                    "An unexpected error occurred while checking appointment conflict.",
                    enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<string>>> GetBookedSlotsForDoctor(
            int doctorID,
            DateTime appointmentDate,
            CancellationToken ct = default)
        {
            if (doctorID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doctorID), "DoctorID must be greater than zero"),
                    $"AppointmentService.GetBookedSlotsForDoctor: Invalid DoctorID = {doctorID}");
                return ServiceResult<List<string>>.Failure("Doctor ID must be greater than zero.", enServiceErrorType.Validation);
            }

            if (appointmentDate == default)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(appointmentDate), "AppointmentDate cannot be default"),
                    $"AppointmentService.GetBookedSlotsForDoctor: Invalid AppointmentDate for DoctorID = {doctorID}");
                return ServiceResult<List<string>>.Failure("Appointment date is required.", enServiceErrorType.Validation);
            }

            try
            {
                List<string> bookedSlots = await _repo.GetBookedSlotsForDoctor(doctorID, appointmentDate, ct);
                return ServiceResult<List<string>>.Success(bookedSlots);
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
                return ServiceResult<List<string>>.Failure(
                    "An unexpected error occurred while retrieving booked slots.",
                    enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<int>> AddNewAppointment(Appointment appointment, CancellationToken ct = default)
        {
            if (!ValidateAppointmentData(appointment, isUpdate: false, out string? normalizedNotes, out string? normalizedStatus))
            {
                return ServiceResult<int>.Failure("Invalid appointment data provided.", enServiceErrorType.Validation);
            }

            try
            {
                bool hasConflict = await _repo.CheckAppointmentConflict(
                    appointment.DoctorID,
                    appointment.AppointmentDate,
                    excludeAppointmentID: -1,
                    ct);

                if (hasConflict)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Appointment conflict detected for DoctorID = {appointment.DoctorID} at {appointment.AppointmentDate:O}"),
                        $"AppointmentService.AddNewAppointment: Conflict for DoctorID = {appointment.DoctorID}, Date = {appointment.AppointmentDate:O}");
                    return ServiceResult<int>.Failure("An appointment already exists for this doctor at the selected time.", enServiceErrorType.Conflict);
                }

                appointment.Notes = normalizedNotes;
                if (!string.IsNullOrEmpty(normalizedStatus))
                {
                    appointment.Status = normalizedStatus;
                }

                int newId = await _repo.AddNewAppointment(appointment, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewAppointment"),
                        $"AppointmentService.AddNewAppointment: Failed to insert appointment (DoctorID = {appointment.DoctorID})");
                    return ServiceResult<int>.Failure("Failed to create the appointment.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<int>.Success(newId);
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
                return ServiceResult<int>.Failure(
                    "An unexpected error occurred while creating the appointment.",
                    enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> UpdateAppointment(Appointment appointment, CancellationToken ct = default)
        {
            if (!ValidateAppointmentData(appointment, isUpdate: true, out string? normalizedNotes, out string? normalizedStatus))
            {
                return ServiceResult.Failure("Invalid appointment data provided.", enServiceErrorType.Validation);
            }

            try
            {
                bool hasConflict = await _repo.CheckAppointmentConflict(
                    appointment.DoctorID,
                    appointment.AppointmentDate,
                    excludeAppointmentID: appointment.AppointmentID,
                    ct);

                if (hasConflict)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Appointment conflict detected for DoctorID = {appointment.DoctorID} at {appointment.AppointmentDate:O}"),
                        $"AppointmentService.UpdateAppointment: Conflict for AppointmentID = {appointment.AppointmentID}, DoctorID = {appointment.DoctorID}");
                    return ServiceResult.Failure("An appointment already exists for this doctor at the selected time.", enServiceErrorType.Conflict);
                }

                appointment.Notes = normalizedNotes;
                if (!string.IsNullOrEmpty(normalizedStatus))
                {
                    appointment.Status = normalizedStatus;
                }

                bool updated = await _repo.UpdateAppointment(appointment, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to update Appointment with ID {appointment.AppointmentID}"),
                        $"AppointmentService.UpdateAppointment: Repository returned false for AppointmentID = {appointment.AppointmentID}");
                    return ServiceResult.Failure($"Appointment with ID {appointment.AppointmentID} was not found or could not be updated.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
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
                return ServiceResult.Failure(
                    "An unexpected error occurred while updating the appointment.",
                    enServiceErrorType.Unexpected);
            }
        }

        private bool ValidateAppointmentData(
            Appointment? appointment,
            bool isUpdate,
            out string? normalizedNotes,
            out string? normalizedStatus)
        {
            normalizedNotes = null;
            normalizedStatus = null;

            if (appointment == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(appointment), "Appointment cannot be null"),
                    "AppointmentService: Appointment is null");
                return false;
            }

            if (isUpdate && appointment.AppointmentID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(appointment.AppointmentID), "AppointmentID must be greater than zero"),
                    $"AppointmentService.UpdateAppointment: Invalid AppointmentID = {appointment.AppointmentID}");
                return false;
            }

            if (appointment.PatientID <= 0 ||
                appointment.DoctorID <= 0 ||
                appointment.UserID <= 0 ||
                appointment.ServiceID <= 0 ||
                appointment.AppointmentDate == default)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid required Appointment fields"),
                    $"AppointmentService: Validation failed (PatientID = {appointment.PatientID}, DoctorID = {appointment.DoctorID}, UserID = {appointment.UserID}, ServiceID = {appointment.ServiceID}, Date = {appointment.AppointmentDate:O})");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(appointment.Notes))
            {
                string trimmedNotes = appointment.Notes.Trim();
                if (trimmedNotes.Length > MaxNotesLength)
                {
                    _logger.LogToConsole(
                        new ArgumentOutOfRangeException(nameof(appointment.Notes), $"Notes cannot exceed {MaxNotesLength} characters"),
                        $"AppointmentService: Notes length ({trimmedNotes.Length}) exceeds {MaxNotesLength}");
                    return false;
                }
                normalizedNotes = trimmedNotes;
            }

            if (!string.IsNullOrWhiteSpace(appointment.Status))
            {
                string trimmedStatus = appointment.Status.Trim();
                if (trimmedStatus.Length > MaxStatusLength)
                {
                    _logger.LogToConsole(
                        new ArgumentOutOfRangeException(nameof(appointment.Status), $"Status cannot exceed {MaxStatusLength} characters"),
                        $"AppointmentService: Status length ({trimmedStatus.Length}) exceeds {MaxStatusLength}");
                    return false;
                }
                normalizedStatus = trimmedStatus;
            }

            return true;
        }
    }
}