using CMSData.Repos.Appointments;
using CMSEntities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.Appointments
{
    public class AppointmentService
    {
        private readonly AppointmentRepo _repo;

        public AppointmentService(AppointmentRepo repo)
        {
            _repo = repo;
        }

        public async Task<List<AppointmentListItem>> GetAllAppointments(CancellationToken ct = default)
        {
            return await _repo.GetAllAppointments(ct);
        }
    }
}