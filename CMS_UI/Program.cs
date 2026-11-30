using CMSData;
using CMSLogic;
using CMSLogic.Appointments;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace CMS_UI
{
    internal static class Program
    {
        public static IServiceProvider provider { get; private set; } = null!;

        static async Task Main()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            string? connectionStringOrNull = configuration.GetConnectionString("DefaultConnection");
            if (connectionStringOrNull == null)
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            }

            var services = new ServiceCollection();
            services.AddDataAccess(connectionStringOrNull, isDevelopment: true);
            services.AddBusinessLogic();

            provider = services.BuildServiceProvider();

            var appointmentService = provider.GetRequiredService<AppointmentService>();
            var appointments = await appointmentService.GetAllAppointments();

            Console.WriteLine($"Total appointments: {appointments.Count}");
            foreach (var a in appointments)
            {
                Console.WriteLine($"{a.AppointmentID} | {a.PatientName} | {a.DoctorName} | {a.SpecialtyName} | {a.ServiceName} | {a.AppointmentDate:yyyy-MM-dd HH:mm} | {a.Status}");
            }

            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}