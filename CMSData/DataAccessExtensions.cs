using CMSData.Repos.Appointments;
using CMSData.Repos.Doctors;
using CMSData.Repos.DoctorSchedules;
using CMSData.Repos.Persons;
using CMSData.Repos.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;

namespace CMSData
{
    public static class DataAccessExtensions
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services,string connectionString,bool isDevelopment = false)
        {
            services.AddDbContext<CMSDbContext>(options =>
            {
                options.UseSqlServer(connectionString);

                if (isDevelopment)
                {
                    options.LogTo(Console.WriteLine, LogLevel.Information);
                }
            });

            services.AddScoped<AppointmentRepo>();
            services.AddScoped<clsConsoleLogger>();
            services.AddScoped<DoctorScheduleRepo>();
            services.AddScoped<DoctorRepo>();
            services.AddScoped<RoleRepo>();
            services.AddScoped<PersonRepo>();

            return services;
        }
    }
}