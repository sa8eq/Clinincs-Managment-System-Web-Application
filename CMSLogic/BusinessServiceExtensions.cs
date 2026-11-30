using CMSLogic.Appointments;
using Microsoft.Extensions.DependencyInjection;

namespace CMSLogic
{
    public static class BusinessServiceExtensions
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
        {
            services.AddTransient<AppointmentService>();
            return services;
        }
    }
}