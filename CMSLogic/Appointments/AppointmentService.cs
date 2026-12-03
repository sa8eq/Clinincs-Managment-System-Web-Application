using CMSData.Repos.Appointments;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.Appointments
{
    public class AppointmentService
    {
        private readonly AppointmentRepo _repo;
        private readonly clsConsoleLogger _logger;
        public AppointmentService(AppointmentRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<List<AppointmentListItem>> GetAllAppointments(CancellationToken ct = default)
        {
            return await _repo.GetAllAppointments(ct);
        }

        public async Task<Appointment?> GetAppointmentByID(int appointmentID, CancellationToken ct = default)
        {
            return await _repo.GetAppointmentByID(appointmentID, ct);
        }

        public async Task<bool> CheckAppointmentConflict(int doctorID,DateTime appointmentDate,int excludeAppointmentID = -1,CancellationToken ct = default)
        {
            return await _repo.CheckAppointmentConflict(doctorID, appointmentDate, excludeAppointmentID, ct);
        }

        public async Task<List<string>> GetBookedSlotsForDoctor(int doctorID,DateTime appointmentDate,CancellationToken ct = default)
        {
            return await _repo.GetBookedSlotsForDoctor(doctorID, appointmentDate, ct);
        }

        public async Task<int> AddNewAppointment(Appointment appointment, CancellationToken ct = default)
        {
            if (appointment == null)
                return -1;

            return await _repo.AddNewAppointment(appointment, ct);
        }

        public async Task<bool> UpdateAppointment(Appointment appointment, CancellationToken ct = default)
        {
            if (appointment == null || appointment.AppointmentID <= 0)
                return false;

            return await _repo.UpdateAppointment(appointment, ct);
        }
    }
}