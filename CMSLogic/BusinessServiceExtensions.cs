using CMSLogic.Appointments;
using CMSLogic.Doctors;
using CMSLogic.DoctorSchedules;
using CMSLogic.InsuranceCompany;
using CMSLogic.MedicalServices;
using CMSLogic.Medicnes;
using CMSLogic.Users;
using CMSLogic.Visits;
using CMSLogic.Patients;
using CMSLogic.Persons;
using CMSLogic.Roles;
using CMSLogic.Specialty;
using CMSLogic.Prescriptions;
using CMSLogic.PrescriptionsDetails;
using CMSLogic.Invoices;
using Microsoft.Extensions.DependencyInjection;
using CMSLogic.InvoicesDetails;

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
            services.AddScoped<InsuranceCompanyServices>();
            services.AddScoped<SpecialtyServices>();
            services.AddScoped<PatientServices>();
            services.AddScoped<MedicinesServices>();
            services.AddScoped<MedicalServiceServices>();
            services.AddScoped<PrescriptionServices>();
            services.AddScoped<PrescriptionDetailsServices>();
            services.AddScoped<InvoicesDetailsServices>();
            services.AddScoped<InvoiceServices>();
            services.AddScoped<UserServices>();

                        services.AddScoped<VisitServices>();


            return services;
        }
    }
}