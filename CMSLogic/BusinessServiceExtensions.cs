using CMSLogic.Appointments;
using CMSLogic.Doctors;
using CMSLogic.DoctorSchedules;
using Microsoft.Extensions.DependencyInjection;

namespace CMSLogic
{
    public static class BusinessServiceExtensions
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
        {
            services.AddScoped<AppointmentService>();
            services.AddScoped<DoctorScheduleService>();
            services.AddScoped<DoctorService>();
            
            return services;
        }
    }
}