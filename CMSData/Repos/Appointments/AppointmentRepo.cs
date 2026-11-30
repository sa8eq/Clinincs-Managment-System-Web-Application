using CMSEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.Appointments
{
    public class AppointmentRepo
    {
        private readonly IDbContextFactory<CMSDbContext> _factory;

        public AppointmentRepo(IDbContextFactory<CMSDbContext> factory)
        {
            _factory = factory;
        }
        public async Task<Appointment?> GetAppointmentByID(int appointmentID, CancellationToken ct = default)
        {
            return null;
        }
        public async Task<int> AddNewAppointment(Appointment appointment, CancellationToken ct = default)
        {
            return 0;
        }

        public async Task<bool> UpdateAppointment(Appointment appointment, CancellationToken ct = default)
        {
            return false;
        }

        

        public async Task<List<AppointmentListItem>> GetAllAppointments(CancellationToken ct = default)
        {

            await using var db = await _factory.CreateDbContextAsync(ct);

            return await db.Appointments
                .AsNoTracking()
                .Include(a => a.Patient).ThenInclude(p => p.Person)
                .Include(a => a.Doctor).ThenInclude(d => d.Person)
                .Include(a => a.Doctor).ThenInclude(d => d.Specialty)
                .Include(a => a.MedicalService)
                .OrderByDescending(a => a.AppointmentDate)
                .Select(a => new AppointmentListItem
                {
                    AppointmentID = a.AppointmentID,
                    PatientID = a.PatientID,
                    PatientName = a.Patient.Person.FirstName + " " + a.Patient.Person.LastName,
                    DoctorID = a.DoctorID,
                    DoctorName = a.Doctor.Person.FirstName + " " + a.Doctor.Person.LastName,
                    SpecialtyName = a.Doctor.Specialty.SpecialtyName,
                    ServiceID = a.ServiceID,
                    ServiceName = a.MedicalService != null ? a.MedicalService.ServiceName : null,
                    AppointmentDate = a.AppointmentDate,
                    Status = a.Status,
                    Notes = a.Notes
                })
                .ToListAsync(ct);

        }

        public async Task<bool> CheckAppointmentConflict(int doctorID, DateTime appointmentDate, int excludeAppointmentID = -1, CancellationToken ct = default)
        {
            return false;
        }

        public async Task<List<string>> GetBookedSlotsForDoctor(int doctorID, DateTime appointmentDate, CancellationToken ct = default)
        {
            return null;
        }
    }
}