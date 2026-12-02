using CMSData.Repos.Appointments;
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
            services.AddDbContextFactory<CMSDbContext>(options =>
            {
                options.UseSqlServer(connectionString);

                if (isDevelopment)
                {
                    options.LogTo(Console.WriteLine, LogLevel.Information);
                    //options.EnableSensitiveDataLogging();
                }
            });

            services.AddScoped<AppointmentRepo>();
            services.AddScoped<clsConsoleLogger>();

            return services;
        }
    }
}