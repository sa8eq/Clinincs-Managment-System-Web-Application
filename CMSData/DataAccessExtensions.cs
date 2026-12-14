using CMSData.Repos.Appointments;
using CMSData.Repos.Doctors;
using CMSData.Repos.DoctorSchedules;
using CMSData.Repos.InsuranceCompany;
using CMSData.Repos.Persons;
using CMSData.Repos.Patients;
using CMSData.Repos.Roles;
using CMSData.Repos.Specialty;
using CMSEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using CMSData.Repos.Medicines;
using CMSData.Repos.MedicalServices;
using CMSData.Repos.Prescriptions;
using CMSData.Repos.PrescriptionDetails;
using CMSData.Repos.InvoicesDetails;
using CMSData.Repos.Invoices;
using CMSData.Repos.Users;
using CMSData.Repos.Visits;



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
            services.AddScoped<SpecialtyRepo>();
            services.AddScoped<InsuranceCompanyRepo>();
            services.AddScoped<PatientRepo>();
            services.AddScoped<MedicineRepo>();
            services.AddScoped<MedicalServicesRepo>();
            services.AddScoped<PrescriptionRepo>();
            services.AddScoped<PrescriptionDetailsRepo>();
            services.AddScoped<InvoiceDetailsRepo>();
            services.AddScoped<InvoiceRepo>();
            services.AddScoped<UserRepo>();
            services.AddScoped<VisitRepo>();


            return services;
        }
    }
}