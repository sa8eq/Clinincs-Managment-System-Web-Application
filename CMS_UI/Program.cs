using CMSData;
using CMSData.Repos.Appointments;
using CMSData.Repos.Doctors;
using CMSData.Repos.Patients;
using CMSEntities;
using CMSLogic;
using CMSLogic.Appointments;
using CMSLogic.Doctors;
using CMSLogic.DoctorSchedules;
using CMSLogic.InsuranceCompany;
using CMSLogic.Invoices;
using CMSLogic.InvoicesDetails;
using CMSLogic.MedicalServices;
using CMSLogic.Medicnes;
using CMSLogic.Patients;
using CMSLogic.Persons;
using CMSLogic.Prescriptions;
using CMSLogic.PrescriptionsDetails;
using CMSLogic.Roles;
using CMSLogic.Specialty;
using CMSLogic.Users;
using CMSLogic.Visits;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms.Design;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace CMSApi
{
    internal static class Program
    {
        public static IServiceProvider Provider { get; private set; } = null!;

        static async Task Main()
        {
            using var ct = new CancellationTokenSource();

            IConfiguration configuration = BuildConfiguration();
            string connectionString = GetRequiredConnectionString(configuration);
            Provider = BuildServiceProvider(connectionString, isDevelopment: true);

        }
        public static IConfiguration BuildConfiguration()
        {
            return new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }
        public static string GetRequiredConnectionString(IConfiguration configuration)
        {
            string? connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException($"Connection string 'DefaultConnection' not found.");
            }

            return connectionString;
        }
        public static IServiceProvider BuildServiceProvider(string connectionString, bool isDevelopment)
        {
            var services = new ServiceCollection();
            services.AddDataAccess(connectionString, isDevelopment);
            services.AddBusinessLogic();

            return services.BuildServiceProvider();
        }


       



    }
}