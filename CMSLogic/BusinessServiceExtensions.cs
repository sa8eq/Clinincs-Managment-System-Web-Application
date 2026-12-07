using CMSLogic.Appointments;
using CMSLogic.Doctors;
using CMSLogic.DoctorSchedules;
using CMSLogic.Persons;
using CMSLogic.Roles;
using Microsoft.Extensions.DependencyInjection;

namespace CMSLogic
{
    public static class BusinessServiceExtensions
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
        {
            services.AddScoped<AppointmentServices>();
            services.AddScoped<DoctorScheduleServices>();
            services.AddScoped<DoctorServices>();
            services.AddScoped<RoleServices>();
            services.AddScoped<PersonServices>();
            return services;
        }
    }
}