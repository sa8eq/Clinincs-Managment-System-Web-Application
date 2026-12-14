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

namespace CMS_UI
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





            await GetUserByID(2);
            await GetAllUsers();
            await GetUserByUsername("sa8eq");
            await GetUserByUsername("theththehe");
            await GetUserByPersonID(4);
            await GetUserByPersonID(4515);
            await IsUserExistsByUsername("sa8eq");
            await IsUserExistsByUsername("fddhthdh");
            await IsUserExistsByPersonID(4);
            await IsUserExistsByPersonID(455);
            await GetVisitInfoByAppointmentID(40);
            await GetVisitInfoByAppointmentID(400);
            await GetAllVisit();
            await GetVisitInfoByID(1021);
            await GetVisitInfoByID(55555513);



        }
        //These Functions Tests only the retriving data only not adding, updating deleting
        public static async Task GetUserByID(int userID)
        {
            using var scope = Provider.CreateScope();
            var uServices = scope.ServiceProvider.GetRequiredService<UserServices>();
            CMSEntities.User u = await uServices.GetUserByID(userID);
            if(u!=null)
            {
                Console.WriteLine($"User ID: {u.UserID}, Username: {u.Username}, First Name: {u.Person.FirstName}, Role: {u.Role.RoleName}, Is Active: {(u.IsActive ? "Active":"Not Active")}"); 
            }
            else
            {
                Console.WriteLine($"There Is No User With ID: {userID} Was Found");
            }
            Console.WriteLine("--------------------------------------------------------------");
        }
        public static async Task GetAllUsers()
        {
            using var scope = Provider.CreateScope();
            var uServices = scope.ServiceProvider.GetRequiredService<UserServices>();
            List<CMSEntities.User> us = await uServices.GetAllUsers();
            foreach(CMSEntities.User u in us)
            {
                Console.WriteLine($"User ID: {u.UserID}, Username: {u.Username}, First Name: {u.Person.FirstName}, Role: {u.Role.RoleName}, Is Active: {(u.IsActive ? "Active" : "Not Active")}");

            }
            Console.WriteLine("--------------------------------------------------------------");
        }
        public static async Task GetUserByUsername(string userName)
        {
            using var scope = Provider.CreateScope();
            var uServices = scope.ServiceProvider.GetRequiredService<UserServices>();
            CMSEntities.User u = await uServices.GetUserByUsername(userName);
            if (u != null)
            {
                Console.WriteLine($"User ID: {u.UserID}, Username: {u.Username}, First Name: {u.Person.FirstName}, Role: {u.Role.RoleName}, Is Active: {(u.IsActive ? "Active" : "Not Active")}");
            }
            else
            {
                Console.WriteLine($"There Is No User With Username: {userName} Was Found");
            }
            Console.WriteLine("--------------------------------------------------------------");
        }
        public static async Task GetUserByPersonID(int personID)
        {
            using var scope = Provider.CreateScope();
            var uServices = scope.ServiceProvider.GetRequiredService<UserServices>();
            CMSEntities.User u = await uServices.GetUserByPersonID(personID);
            if (u != null)
            {
                Console.WriteLine($"User ID: {u.UserID}, Username: {u.Username}, First Name: {u.Person.FirstName}, Role: {u.Role.RoleName}, Is Active: {(u.IsActive ? "Active" : "Not Active")}");
            }
            else
            {
                Console.WriteLine($"There Is No User With Person ID: {personID} Was Found");
            }
            Console.WriteLine("--------------------------------------------------------------");
        }
        public static async Task IsUserExistsByUsername(string userName)
        {
            using var scope = Provider.CreateScope();
            var uServices = scope.ServiceProvider.GetRequiredService<UserServices>();
            bool isExist = await uServices.IsUserExistsByUsername(userName);
            if(isExist)
            {
                Console.WriteLine($"Yes A user with the username of {userName} already exist");
            }
            else
            {
                Console.WriteLine($"No A user with the username of {userName} doesnt exist");
            }
            Console.WriteLine("--------------------------------------------------------------");
        }
        public static async Task IsUserExistsByPersonID(int PersonID)
        {
            using var scope = Provider.CreateScope();
            var uServices = scope.ServiceProvider.GetRequiredService<UserServices>();
            bool isExist = await uServices.IsUserExistsByPersonID(PersonID);
            if (isExist)
            {
                Console.WriteLine($"Yes A user with the Person ID of {PersonID} already exist");
            }
            else
            {
                Console.WriteLine($"No A user with the Person ID of {PersonID} doesnt exist");
            }
            Console.WriteLine("--------------------------------------------------------------");
        }
        
        public static async Task GetVisitInfoByID(int visitID)
        {
            using var scope = Provider.CreateScope();
            var vServices = scope.ServiceProvider.GetRequiredService<VisitServices>();
            CMSEntities.Visit v = await vServices.GetVisitInfoByID(visitID);
            if(v!=null)
            {
                Console.WriteLine($"Visit ID: {v.AppointmentID}, Doctor Name: {v.Appointment.Doctor.Person.FirstName}, Patient Name: {v.Appointment.Patient.Person.FirstName}, Symptoms: {v.Symptoms}");

            }
            else
            {
                Console.WriteLine($"Visit ID: {visitID} Not Found");

            }

            Console.WriteLine("--------------------------------------------------------------");
        }
        public static async Task GetAllVisit()
        {
            using var scope = Provider.CreateScope();
            var vServices = scope.ServiceProvider.GetRequiredService<VisitServices>();
            List<CMSEntities.Visit> vs = await vServices.GetAllVisit();
            foreach(CMSEntities.Visit v in vs)
            {
                Console.WriteLine($"Visit ID: {v.AppointmentID}, Doctor Name: {v.Appointment.Doctor.Person.FirstName}, Patient Name: {v.Appointment.Patient.Person.FirstName}, Symptoms: {v.Symptoms}");
            }
            Console.WriteLine("--------------------------------------------------------------");

        }
        public static async Task GetVisitInfoByAppointmentID(int appID)
        {
            using var scope = Provider.CreateScope();
            var vServices = scope.ServiceProvider.GetRequiredService<VisitServices>();
            CMSEntities.Visit v = await vServices.GetVisitInfoByAppointmentID(appID);
            if (v != null)
            {
                Console.WriteLine($"Visit ID: {v.AppointmentID}, Doctor Name: {v.Appointment.Doctor.Person.FirstName}, Patient Name: {v.Appointment.Patient.Person.FirstName}, Symptoms: {v.Symptoms}");

            }
            else
            {
                Console.WriteLine($"Visit With Appointment ID: {appID} Not Found");

            }
            Console.WriteLine("--------------------------------------------------------------");

        }
        //These Two Functions Are For Testing retrieving Invlices from Layers Without Adding, Updating, Deleting and Deleting By Invoice Details;;;
        public static async Task GetAllInvoices(CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var invServices = scope.ServiceProvider.GetRequiredService<InvoiceServices>();
            List<Invoice> iis = await invServices.GetAllInvoices();
            foreach(Invoice i in iis)
            {
                Console.WriteLine($"Invoice ID: {i.InvoiceID}, Appointment ID: {i.AppointmentID?.ToString() ?? "NULL"}, Visit ID: {i.VisitID?.ToString() ?? "NULL"}, Date: {i.InvoiceDate.ToShortDateString()}, Patient ID: {i.Appointment?.PatientID.ToString() ?? "N/A"}, Patient Name: {i.Appointment?.Patient?.Person?.FirstName ?? "N/A"}, Total: {i.TotalAmount}, Insurance: {i.InsuranceCoveredAmount}, Patient Share: {i.PatientShareAmount}, Status: {i.PaymentStatus ?? "NULL"}");

            }

            Console.WriteLine("--------------------------------------------------------------");

        }
        public static async Task GetInvoiceByID(int invID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var invServices = scope.ServiceProvider.GetRequiredService<InvoiceServices>();
            Invoice i = await invServices.GetInvoiceByID(invID);
            Console.WriteLine($"Invoice ID: {i.InvoiceID}, Appointment ID: {i.AppointmentID?.ToString() ?? "NULL"}, Visit ID: {i.VisitID?.ToString() ?? "NULL"}, Date: {i.InvoiceDate.ToShortDateString()}, Patient ID: {i.Appointment?.PatientID.ToString() ?? "N/A"}, Patient Name: {i.Appointment?.Patient?.Person?.FirstName ?? "N/A"}, Total: {i.TotalAmount}, Insurance: {i.InsuranceCoveredAmount}, Patient Share: {i.PatientShareAmount}, Status: {i.PaymentStatus ?? "NULL"}"); 
            Console.WriteLine("--------------------------------------------------------------");

        }
        public static async Task GetInvoiceByAppointmentID(int invID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var invServices = scope.ServiceProvider.GetRequiredService<InvoiceServices>();
            Invoice i = await invServices.GetInvoiceByAppointmentID(invID);
            Console.WriteLine($"Invoice ID: {i.InvoiceID}, Appointment ID: {i.AppointmentID?.ToString() ?? "NULL"}, Visit ID: {i.VisitID?.ToString() ?? "NULL"}, Date: {i.InvoiceDate.ToShortDateString()}, Patient ID: {i.Appointment?.PatientID.ToString() ?? "N/A"}, Patient Name: {i.Appointment?.Patient?.Person?.FirstName ?? "N/A"}, Total: {i.TotalAmount}, Insurance: {i.InsuranceCoveredAmount}, Patient Share: {i.PatientShareAmount}, Status: {i.PaymentStatus ?? "NULL"}");
            Console.WriteLine("--------------------------------------------------------------");
        }





        //These Two Functions Are For Testing retrieving from Invlices Details Layers Without Adding, Updating, Deleting and Deleting By Invoice Details;;;
        public static async Task GetAllInvoicesDetails(CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var invDServices = scope.ServiceProvider.GetRequiredService<InvoicesDetailsServices>();
            List<InvoiceDetail> id = await invDServices.GetAllInvoiceDetails();
            foreach(var i in id)
            {
                Console.WriteLine($"Invoice Detail ID: {i.InvoiceDetailID}, Invoice ID: {i.InvoiceID}, Service Name: {i.Service.ServiceName}, Price: {i.Price}, Total: {i.LineTotal}");
            }
            Console.WriteLine("--------------------------------------------------------------");
        }
        public static async Task GetInvoiceDetailsByInvoiceID(int invID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var invDServices = scope.ServiceProvider.GetRequiredService<InvoicesDetailsServices>();
            List<InvoiceDetail> id = await invDServices.GetInvoiceDetailsByInvoiceID(invID);
            foreach (var i in id)
            {
                Console.WriteLine($"Invoice Detail ID: {i.InvoiceDetailID}, Invoice ID: {i.InvoiceID}, Service Name: {i.Service.ServiceName}, Price: {i.Price}, Total: {i.LineTotal}");
            }
            Console.WriteLine("--------------------------------------------------------------");
        }






        public static async Task AddNewPrescription(Prescription pres, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var presServices = scope.ServiceProvider.GetRequiredService<PrescriptionServices>();
            int id = await presServices.AddNewPrescription(pres);
            if(id>0)
            {
                Console.WriteLine($"New Prescription Has Been Addedd Successgfully With ID: {id}");
            }
            else
            {
                Console.WriteLine("Failed Adding New Prescription");
            }

            Console.WriteLine("-------------------------------------------------------------------------------------");
        }
        public static async Task UpdatePrescription(Prescription pres, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var presServices = scope.ServiceProvider.GetRequiredService<PrescriptionServices>();
            bool isUpdated = await presServices.UpdatePrescription(pres);
            if (isUpdated)
            {
                Console.WriteLine($"Prescription With ID: {pres.PrescriptionID} Has Been Successfully Updated");
            }
            else
            {
                Console.WriteLine("Failed Updating Prescription");
            }
            Console.WriteLine("-------------------------------------------------------------------------------------");
        }
        public static async Task DeletePrescription(int presID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var presServices = scope.ServiceProvider.GetRequiredService<PrescriptionServices>();
            bool isDeleted = await presServices.DeletePrescription(presID);
            if (isDeleted)
            {
                Console.WriteLine($"Prescription With ID: {presID} Has Been Successfully Deleted");
            }
            else
            {
                Console.WriteLine("Failed Deleting Prescription");
            }
            Console.WriteLine("-------------------------------------------------------------------------------------");
        }
        public static async Task GetPrescriptionByVisitID(int visitID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var presServices = scope.ServiceProvider.GetRequiredService<PrescriptionServices>();
            Prescription p = await presServices.GetPrescriptionInfoByVisitID(visitID);
            if(p!=null)
            {
                Console.WriteLine($"Prescription ID: {p.PrescriptionID}, Visit ID: {p.VisitID}, Notes: {(p?.Notes != null ? p.Notes : "Empty")}");
            }

            Console.WriteLine("-------------------------------------------------------------------------------------");
        }
        public static async Task GetAllPrescriptions(CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var presServices = scope.ServiceProvider.GetRequiredService<PrescriptionServices>();
            var ps = await presServices.GetAllPrescriptions();
            if(ps.Count > 0)
            {
                foreach(var p in ps)
                {
                    Console.WriteLine($"Prescription ID: {p.PrescriptionID}, Visit ID: {p.VisitID}, Notes: {(p?.Notes != null ? p.Notes : "Empty")}");
                }
            }
            Console.WriteLine("-------------------------------------------------------------------------------------");
        }
        public static async Task GetPrescriptionDetailsByPrescriptionID(int presID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var presdServices = scope.ServiceProvider.GetRequiredService<PrescriptionDetailsServices>();
            List<PrescriptionDetail> p = await presdServices.GetPrescriptionDetailsByPrescriptionID(presID);
            if(p.Count>0)
            {
                foreach(var s in p)
                {
                    Console.WriteLine($"Prescription Details ID: {s.PrescriptionDetailID}, Prescription ID {s.PrescriptionID}, Medicine Name: {s.Medicine.MedicineName}, Dosage: {s.Dosage}, Duration: {s.Duration}");
                }
            }
            Console.WriteLine("------------------------------------------------------------------------------");
        }
        public static async Task GetAllPrescriptionDetails(CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var presdServices = scope.ServiceProvider.GetRequiredService<PrescriptionDetailsServices>();
            List<PrescriptionDetail> p = await presdServices.GetAllPrescriptionDetails();
            if (p.Count > 0)
            {
                foreach (var s in p)
                {
                    Console.WriteLine($"Prescription Details ID: {s.PrescriptionDetailID}, Prescription ID {s.PrescriptionID}, Medicine Name: {s.Medicine.MedicineName}, Dosage: {s.Dosage}, Duration: {s.Duration}");
                }
            }
            Console.WriteLine("------------------------------------------------------------------------------");
        }
        public static async Task DeletePrescriptionDetailsByPrescriptionID(int presID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var presdServices = scope.ServiceProvider.GetRequiredService<PrescriptionDetailsServices>();
            bool IsDeleted = await presdServices.DeletePrescriptionDetailsByPrescriptionID(presID);
            if (IsDeleted)
            {
                Console.WriteLine($"Prescriptin Detail With Prescription ID: {presID} Has Been Deleted Successfully");
            }
            else
            {
                Console.WriteLine("Failed To Delete");
            }
            Console.WriteLine("------------------------------------------------------------------------------");
        }
        public static async Task AddNewPrescriptionDetail(PrescriptionDetail presD, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var presdServices = scope.ServiceProvider.GetRequiredService<PrescriptionDetailsServices>();
            int id = await presdServices.AddNewPrescriptionDetail(presD);
            if(id>0)
            {
                Console.WriteLine($"New Prescription Detail Has Been Added With ID: {id}");
            }
            Console.WriteLine("------------------------------------------------------------------------------");

        }
        public static async Task UpdatePrescriptionDetail(PrescriptionDetail presD, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var presdServices = scope.ServiceProvider.GetRequiredService<PrescriptionDetailsServices>();
            bool isupdated  = await presdServices.UpdatePrescriptionDetail(presD);
            if(isupdated)
            {
                Console.WriteLine("Prescription Detail Successfully Updated");
            }
            else
            {
                Console.WriteLine("Failed To update");
            }
            Console.WriteLine("------------------------------------------------------------------------------");

        }
        public static async Task DeletePrescriptionDetail(int presDID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var presdServices = scope.ServiceProvider.GetRequiredService<PrescriptionDetailsServices>();
            bool IsDeleted = await presdServices.DeletePrescriptionDetail(presDID);
            if(IsDeleted)
            {
                Console.WriteLine($"Prescriptin Detail With ID: {presDID} Has Been Deleted Successfully");
            }
            else
            {
                Console.WriteLine("Failed To Delete");
            }
            Console.WriteLine("------------------------------------------------------------------------------");

        }
        public static async Task GetMedicalServiceBySpecialtyID(int? specialtyID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var servServices = scope.ServiceProvider.GetRequiredService<MedicalServiceServices>();
            var ms = await servServices.GetMedicalServicesBySpecialty(specialtyID, ct);
            foreach(var m in ms)
            {
                Console.WriteLine($"Service ID: {m.ServiceID}, Service Name: {m.ServiceName}, Specialty Name: {m.Specialty?.SpecialtyName ?? "null"}, Price: {m.Price}");
            }

            Console.WriteLine("ــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ");
        }
        public static async Task GetMedicalServiceByID(int servID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var servServices = scope.ServiceProvider.GetRequiredService<MedicalServiceServices>();
            var m = await servServices.GetMedicalServiceByID(servID, ct);
            if (m != null)
            {
                Console.WriteLine($"Service ID: {m.ServiceID}, Service Name: {m.ServiceName}, Specialty Name: {m.Specialty?.SpecialtyName ?? "null"}, Price: {m.Price}");
            }
            else
            {
                Console.WriteLine($"There Is No Medical Service With This ID: {servID}");
            }

            Console.WriteLine("ــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ");
            Console.WriteLine("ــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ");
        }
        public static async Task GetAllMedicalServices(CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var servServices = scope.ServiceProvider.GetRequiredService<MedicalServiceServices>();
            var ms = await servServices.GetAllMedicalServices(ct);
            foreach(var m in ms)
            {
                Console.WriteLine($"Service ID: {m.ServiceID}, Service Name: {m.ServiceName}, Specialty Name: {m.Specialty?.SpecialtyName ?? "null"}, Price: {m.Price}");
            }
            Console.WriteLine("ــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ");
        }
        public static async Task AddNewMedicalService(MedicalService serv, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var servServices = scope.ServiceProvider.GetRequiredService<MedicalServiceServices>();
            int id = await servServices.AddNewMedicalService(serv, ct);
            if (id > 0)
            {
                Console.WriteLine($"New Medical Service Has Been Added Successfully With ID: {id}");
            }
            else
            {
                Console.WriteLine("Failed Adding New Medical Service");
            }
            Console.WriteLine("ــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ");
        }
        public static async Task UpdateMedicalService(MedicalService serv, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var servServices = scope.ServiceProvider.GetRequiredService<MedicalServiceServices>();
            bool updated = await servServices.UpdateMedicalService(serv, ct);
            if (updated)
            {
                Console.WriteLine($"Medical Service With ID: {serv.ServiceID} Has Been Successfully Updated");
            }
            else
            {
                Console.WriteLine($"Medical Service With ID: {serv.ServiceID} Failed To Update");
            }
            Console.WriteLine("ــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ");
        }
        public static async Task DeleteMedicalService(int servID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var servServices = scope.ServiceProvider.GetRequiredService<MedicalServiceServices>();
            bool deleted = await servServices.DeleteMedicalService(servID, ct);
            if (deleted)
            {
                Console.WriteLine($"Medical Service With ID: {servID} Has Been Successfully Deleted");
            }
            else
            {
                Console.WriteLine($"Medical Service With ID: {servID} Failed To Delete");
            }
            Console.WriteLine("ــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ");
        }
        public static async Task GetMedicineByID(int medID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var medServices = scope.ServiceProvider.GetRequiredService<MedicinesServices>();
            Medicine med = await medServices.GetMedicineByID(medID, ct);
            if(med!=null)
            {
                Console.WriteLine($"Medicine ID: {med.MedicineID}, Medicine Name: {med.MedicineName}, Active Ingredient: {med.ActiveIngredient}, Form: {med.Form}");
            }
            else
            {
                Console.WriteLine($"No Medicine Was Found With This ID: {medID}");
            }
            Console.WriteLine("ــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ");
        }
        public static async Task GetAllMedicines(CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var medServices = scope.ServiceProvider.GetRequiredService<MedicinesServices>();
            var meds = await medServices.GetAllMedicines();
            foreach(Medicine med in meds)
            {
                Console.WriteLine($"Medicine ID: {med.MedicineID}, Medicine Name: {med.MedicineName}, Active Ingredient: {med.ActiveIngredient}, Form: {med.Form}");

            }
            Console.WriteLine("ــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ");
        }
        public static async Task AddNewMedicine(Medicine med, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var medServices = scope.ServiceProvider.GetRequiredService<MedicinesServices>();
            int id = await medServices.AddNewMedicine(med ,ct);
            if(id>0)
            {
                Console.WriteLine($"New Medicine Has Been Added Successfully With ID: {id}");
            }
            else
            {
                Console.WriteLine("Failed Adding New Medicine");
            }
            Console.WriteLine("ــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ");
        }
        public static async Task UpdateNewMedicine(Medicine med, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var medServices = scope.ServiceProvider.GetRequiredService<MedicinesServices>();
            bool updated = await medServices.UpdateMedicine(med,ct);
            if(updated)
            {
                Console.WriteLine($"Med With ID: {med.MedicineID} Has Been Successfully Updated");
            }
            else
            {
                Console.WriteLine($"Med With ID: {med.MedicineID} Failed To Update");
            }
            Console.WriteLine("ــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ");
        }
        public static async Task DeleteMedicine(int medID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var medServices = scope.ServiceProvider.GetRequiredService<MedicinesServices>();
            bool deleted = await medServices.DeleteMedicine(medID,ct);
            if(deleted)
            {
                Console.WriteLine($"Medicine With ID: {medID} Has Been Successfully Deleted");
            }
            else
            {
                Console.WriteLine($"Medicine With ID: {medID} Failed To Delete");
            }
            Console.WriteLine("ــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ");
        }
        public static async Task GetPatientByID(int id, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var patServices = scope.ServiceProvider.GetRequiredService<PatientServices>();

            Patient pat = await patServices.GetPatientByID(id, ct);
            if(pat!=null)
            {
                string fullName = string.Join(" ", new[] {pat.Person?.FirstName, pat.Person?.SecondName, pat.Person?.ThirdName, pat.Person?.LastName}
                .Where(name => !string.IsNullOrWhiteSpace(name)));

                Console.WriteLine($"Patient ID: {pat.PatientID}, Person ID: {pat.PersonID}, Full Name: {fullName}, Blood Type: {pat.BloodType}, Insurance Company ID: {pat.InsuranceCompanyID?.ToString() ?? "Empty"}, Insurance Policy Number: {pat.InsurancePolicyNumber ?? "Empty"}, Emergency Contact Phone: {pat.EmergencyContactPhone}");
            }
            else
            {
                Console.WriteLine($"There Is No Patient With ID: {id} Was Found");
            }
            Console.WriteLine("--------------------------------------------------------------------------------");
        }
        public static async Task GetPatientByInsurancePolicyNumber(string policyNumber, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var patServices = scope.ServiceProvider.GetRequiredService<PatientServices>();

            Patient? pat = await patServices.GetPatientByInsurancePolicyNumber(policyNumber, ct);

            if (pat != null)
            {
                string fullName = string.Join(" ", new[]
                {
            pat.Person?.FirstName,
            pat.Person?.SecondName,
            pat.Person?.ThirdName,
            pat.Person?.LastName
        }.Where(name => !string.IsNullOrWhiteSpace(name)));

                Console.WriteLine($"Patient ID: {pat.PatientID}, Person ID: {pat.PersonID}, Full Name: {fullName}, Blood Type: {pat.BloodType}, Emergency Phone: {pat.EmergencyContactPhone}, Insurance Company ID: {pat.InsuranceCompanyID?.ToString() ?? "Empty"}, Policy Number: {pat.InsurancePolicyNumber ?? "Empty"}");
            }
            else
            {
                Console.WriteLine($"No patient found with Insurance Policy Number: '{policyNumber}'.");
            }

            Console.WriteLine("--------------------------------------------------------------------------------");
        }
        public static async Task IsPatientExistByPersonID(int personID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var patServices = scope.ServiceProvider.GetRequiredService<PatientServices>();

            bool exists = await patServices.IsPatientExistsByPersonID(personID, ct);

            Console.WriteLine($"Does patient exist with Person ID {personID}? {(exists ? "Yes" : "No")}");
            Console.WriteLine("--------------------------------------------------------------------------------");
        }
        public static async Task IsPatientExistByPolicyNumber(string policyNumber, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var patServices = scope.ServiceProvider.GetRequiredService<PatientServices>();

            bool exists = await patServices.IsPatientExistsByInsurancePolicyNumber(policyNumber, ct);

            Console.WriteLine($"Does patient exist with Policy Number '{policyNumber}'? {(exists ? "Yes" : "No")}");
            Console.WriteLine("--------------------------------------------------------------------------------");
        }
        public static async Task GetPatientByPersonID(int personID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var patServices = scope.ServiceProvider.GetRequiredService<PatientServices>();

            Patient? pat = await patServices.GetPatientByPersonID(personID, ct);

            if (pat != null)
            {
                string fullName = string.Join(" ", new[]
                {
            pat.Person?.FirstName,
            pat.Person?.SecondName,
            pat.Person?.ThirdName,
            pat.Person?.LastName
        }.Where(name => !string.IsNullOrWhiteSpace(name)));

                Console.WriteLine($"Patient ID: {pat.PatientID}, Person ID: {pat.PersonID}, Full Name: {fullName}, Blood Type: {pat.BloodType}, Emergency Phone: {pat.EmergencyContactPhone}, Insurance Company ID: {pat.InsuranceCompanyID?.ToString() ?? "Empty"}, Policy Number: {pat.InsurancePolicyNumber ?? "Empty"}");
            }
            else
            {
                Console.WriteLine($"No patient found with Person ID: {personID}.");
            }

            Console.WriteLine("--------------------------------------------------------------------------------");
        }
        public static async Task GetAllPatient(CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var patServices = scope.ServiceProvider.GetRequiredService<PatientServices>();

            List<PatientListDTO>? patients = await patServices.GetAllPatients(ct);

            if (patients != null && patients.Count > 0)
            {
                Console.WriteLine($"Total Patients Found: {patients.Count}");
                foreach (var item in patients)
                {
                    Console.WriteLine($"Patient ID: {item.PatientID}, Full Name: {item.FullName}, Blood Type: {item.BloodType}, Insurance Company: {item.InsuranceCompanyName ?? "Empty"}, Policy Number: {item.InsurancePolicyNumber ?? "Empty"}, Emergency Phone: {item.EmergencyContactPhone}");
                }
            }
            else if (patients != null)
            {
                Console.WriteLine("No patients found in the system.");
            }
            else
            {
                Console.WriteLine("Failed to retrieve patients list. Check console logs for details.");
            }

            Console.WriteLine("--------------------------------------------------------------------------------");
        }
        public static async Task AddNewPatient(Patient patient, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var patServices = scope.ServiceProvider.GetRequiredService<PatientServices>();
            int newPatientId = await patServices.AddNewPatient(patient, ct);

            if (newPatientId > 0)
            {
                Console.WriteLine($"Patient added successfully! New Patient ID: {newPatientId}, Person ID: {patient.PersonID}, Blood Type: {patient.BloodType}, Emergency Phone: {patient.EmergencyContactPhone}, Insurance Company ID: {patient.InsuranceCompanyID?.ToString() ?? "Empty"}, Policy Number: {patient.InsurancePolicyNumber ?? "Empty"}");
            }
            else
            {
                Console.WriteLine($"Failed to add patient for Person ID: {patient?.PersonID}. Check console logs for details.");
            }
            Console.WriteLine("--------------------------------------------------------------------------------");
        }
        public static async Task UpdatePatient(Patient patient, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var patServices = scope.ServiceProvider.GetRequiredService<PatientServices>();
            bool isUpdated = await patServices.UpdatePatient(patient, ct);

            if (isUpdated)
            {
                Console.WriteLine($"Patient updated successfully! Patient ID: {patient.PatientID}, Person ID: {patient.PersonID}, Blood Type: {patient.BloodType}, Emergency Phone: {patient.EmergencyContactPhone}, Insurance Company ID: {patient.InsuranceCompanyID?.ToString() ?? "Empty"}, Policy Number: {patient.InsurancePolicyNumber ?? "Empty"}");
            }
            else
            {
                Console.WriteLine($"Failed to update patient with ID: {patient?.PatientID}. Check console logs for details.");
            }
            Console.WriteLine("--------------------------------------------------------------------------------");
        }
        public static async Task DeletePatient(int id, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var patServices = scope.ServiceProvider.GetRequiredService<PatientServices>();

            bool isDeleted = await patServices.DeletePatient(id, ct);

            if (isDeleted)
            {
                Console.WriteLine($"Patient with ID: {id} deleted successfully.");
            }
            else
            {
                Console.WriteLine($"Failed to delete patient with ID: {id}. Check console logs for details.");
            }

            Console.WriteLine("--------------------------------------------------------------------------------");
        }
        public static async Task GetAllInsuranceCompanies(CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var companyServices = scope.ServiceProvider.GetRequiredService<InsuranceCompanyServices>();

            List<InsuranceCompany>? coms = await companyServices.GetAllInsuranceCompanies(ct);
            if (coms != null && coms.Count > 0)
            {
                foreach (InsuranceCompany com in coms)
                {
                    Console.WriteLine($"Insurance Company ID: {com.InsuranceCompanyID}, Company Name: {com.CompanyName}, Phone Number: {com.ContactPhone}, Email: {com.ContactEmail}, Coverage Percentage: {com.CoveragePercentage}");
                }
            }
            else
            {
                Console.WriteLine("No Insurance Companies Found");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task GetAllInsuranceCompanyByID(int id, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var companyServices = scope.ServiceProvider.GetRequiredService<InsuranceCompanyServices>();
            InsuranceCompany? com = await companyServices.GetInsuranceCompanyByID(id, ct);
            if (com != null)
            {
                Console.WriteLine($"Insurance Company ID: {com.InsuranceCompanyID}, Company Name: {com.CompanyName}, Phone Number: {com.ContactPhone}, Email: {com.ContactEmail}, Coverage Percentage: {com.CoveragePercentage}");
            }
            else
            {
                Console.WriteLine($"No Insurance Company With This ID: {id} Was Found");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task AddInsuranceCompany(CMSEntities.InsuranceCompany company, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var companyServices = scope.ServiceProvider.GetRequiredService<InsuranceCompanyServices>();

            int newID = await companyServices.AddNewInsuranceCompany(company, ct);
            if (newID > 0)
            {
                Console.WriteLine($"Insurance Company Added Successfully With ID: {newID}");
            }
            else
            {
                Console.WriteLine("Failed To Add Insurance Company");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task UpdateInsuranceCompany(CMSEntities.InsuranceCompany company, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var companyServices = scope.ServiceProvider.GetRequiredService<InsuranceCompanyServices>();

            bool isUpdated = await companyServices.UpdateInsuranceCompany(company, ct);
            if (isUpdated)
            {
                Console.WriteLine($"Insurance Company With ID: {company?.InsuranceCompanyID} Updated Successfully");
            }
            else
            {
                Console.WriteLine($"Failed To Update Insurance Company With ID: {company?.InsuranceCompanyID}");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task DeleteInsuranceCompany(int id, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var companyServices = scope.ServiceProvider.GetRequiredService<InsuranceCompanyServices>();

            bool isDeleted = await companyServices.DeleteInsuranceCompany(id, ct);
            if (isDeleted)
            {
                Console.WriteLine($"Insurance Company With ID: {id} Deleted Successfully");
            }
            else
            {
                Console.WriteLine($"Failed To Delete Insurance Company With ID: {id}");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task GetInsuranceCompaanyByName(string name, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var companyServices = scope.ServiceProvider.GetRequiredService<InsuranceCompanyServices>();
            InsuranceCompany? com = await companyServices.GetInsuranceCompanyByName(name, ct);
            if (com != null)
            {
                Console.WriteLine($"Insurance Company ID: {com.InsuranceCompanyID}, Company Name: {com.CompanyName}, Phone Number: {com.ContactPhone}, Email: {com.ContactEmail}, Coverage Percentage: {com.CoveragePercentage}");
            }
            else
            {
                Console.WriteLine($"No Insurance Company With This Name: {name} Was Found");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task IsInsuranceCompanyExistsByName(string name, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var companyServices = scope.ServiceProvider.GetRequiredService<InsuranceCompanyServices>();
            bool existByName = await companyServices.IsInsuranceCompanyExistsByName(name, ct);
            if (existByName)
            {
                Console.WriteLine($"Yes Company With This Name {name} Was Found");
            }
            else
            {
                Console.WriteLine($"No Company With This Name {name} Was Found");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task IsInsuranceCompanyExistsByEmail(string email, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var companyServices = scope.ServiceProvider.GetRequiredService<InsuranceCompanyServices>();
            bool existByEmail = await companyServices.IsInsuranceCompanyExistsByEmail(email, ct);
            if (existByEmail)
            {
                Console.WriteLine($"Yes Company With This Email {email} Was Found");
            }
            else
            {
                Console.WriteLine($"No Company With This Email {email} Was Found");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task IsInsuranceCompanyExistsByPhone(string phone, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var companyServices = scope.ServiceProvider.GetRequiredService<InsuranceCompanyServices>();
            bool existByPhone = await companyServices.IsInsuranceCompanyExistsByPhone(phone, ct);
            if (existByPhone)
            {
                Console.WriteLine($"Yes Company With This {phone} Was Found");
            }
            else
            {
                Console.WriteLine($"No Company With This Name {phone} Was Found");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task GetAllSpecialties(CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var specServices = scope.ServiceProvider.GetRequiredService<SpecialtyServices>();
            List<Specialty>? specs = await specServices.GetAllSpecialties(ct);
            if (specs != null && specs.Count > 0)
            {
                foreach (Specialty spec in specs)
                {
                    Console.WriteLine($"Specialty ID: {spec.SpecialtyID}, Specialty Name: {spec.SpecialtyName}, Specialty Description: {spec.Description}");
                }
            }
            else
            {
                Console.WriteLine("No Specialties Found");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task AddNewSpecialty(Specialty sepc, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var specServices = scope.ServiceProvider.GetRequiredService<SpecialtyServices>();

            int newID = await specServices.AddNewSpecialty(sepc, ct);
            if (newID > 0)
            {
                Console.WriteLine($"Specialty Added Successfully With ID: {newID}");
            }
            else
            {
                Console.WriteLine("Failed To Add Specialty");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task UpdateSpecialty(Specialty sepc, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var specServices = scope.ServiceProvider.GetRequiredService<SpecialtyServices>();

            bool isUpdated = await specServices.UpdateSpecialty(sepc, ct);
            if (isUpdated)
            {
                Console.WriteLine($"Specialty With ID: {sepc?.SpecialtyID} Updated Successfully");
            }
            else
            {
                Console.WriteLine($"Failed To Update Specialty With ID: {sepc?.SpecialtyID}");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task DeleteSpecialy(int specID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var specServices = scope.ServiceProvider.GetRequiredService<SpecialtyServices>();

            
            bool isDeleted = await specServices.DeleteSpecialty(specID, ct);
            if (isDeleted)
            {
                Console.WriteLine($"Specialty With ID: {specID} Deleted Successfully");
            }
            else
            {
                Console.WriteLine($"Failed To Delete Specialty With ID: {specID}");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task GetSpecialtyByID(int id, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var specServices = scope.ServiceProvider.GetRequiredService<SpecialtyServices>();

            Specialty? spec = await specServices.GetSpecialtyByID(id, ct);
            if (spec != null)
            {
                Console.WriteLine($"Specialty ID: {spec.SpecialtyID}, Specialty Name: {spec.SpecialtyName}, Specialty Description: {spec.Description}");
            }
            else
            {
                Console.WriteLine($"No Specialty With This ID: {id} Was Found");
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }
        public static async Task GetPeronsByID(int personID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var personsServices = scope.ServiceProvider.GetRequiredService<PersonServices>();
            Person per = await personsServices.GetPersonByID(personID, ct);
            if(per!=null)
            {
                Console.WriteLine($"PersonID: {per.PersonID}, Full Name: {per.FirstName + " " + per.SecondName + " " + per.ThirdName + " " + per.LastName}, Gender: {(per.Gender==0? "Female" : "Male")}, Date Of Birth: {per.DateOfBirth.ToShortDateString()}, Phone: {per.Phone}, Email: {per.Email}, Address: {per.Address}, CreatedAt: {per.CreatedAt.ToShortDateString()}");
            }
            else
            {
                Console.WriteLine($"There No Person With The ID: {personID} Was Found");
            }
            Console.WriteLine("-----------------------------------------------------------------------------------------------------\n\n");
        }
        public static async Task GetAllPersons(CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var personsServices = scope.ServiceProvider.GetRequiredService<PersonServices>();
            List<Person> list = await personsServices.GetAllPersons(ct);
            foreach(Person per in list)
            {
                Console.WriteLine($"PersonID: {per.PersonID}, Full Name: {per.FirstName + " " + per.SecondName + " " + per.ThirdName + " " + per.LastName}, Gender: {(per.Gender == 0 ? "Female" : "Male")}, Date Of Birth: {per.DateOfBirth.ToShortDateString()}, Phone: {per.Phone}, Email: {per.Email}, Address: {per.Address}, CreatedAt: {per.CreatedAt.ToShortDateString()}");

            }
            Console.WriteLine("-----------------------------------------------------------------------------------------------------\n\n");

        }
        public static async Task IsPersonExistByEmail(string email, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var personsServices = scope.ServiceProvider.GetRequiredService<PersonServices>();
            bool isExist = await personsServices.IsPersonExistsByEmail(email, ct);
            if (isExist)
            {
                Console.WriteLine($"Yes a person with a Email: {email} Exist");
            }
            else
            {
                Console.WriteLine($"No a person with a Email: {email} Does Not Exist");
            }

            Console.WriteLine("-----------------------------------------------------------------------------------------------------\n\n");

        }
        public static async Task IsPersonExistByPhone(string phone, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var personsServices = scope.ServiceProvider.GetRequiredService<PersonServices>();

            bool isExist = await personsServices.IsPersonExistsByPhone(phone, ct);
            if (isExist)
            {
                Console.WriteLine($"Yes a person with a Phone: {phone} Exist");
            }
            else
            {
                Console.WriteLine($"No a person with a Phone: {phone} Does Not Exist");
            }


            Console.WriteLine("-----------------------------------------------------------------------------------------------------\n\n");


        }
        public static async Task GetPersonByEmail(string email, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var personsServices = scope.ServiceProvider.GetRequiredService<PersonServices>();

            Person per = await personsServices.GetPersonByEmail(email, ct);
            if (per != null)
            {
                Console.WriteLine($"PersonID: {per.PersonID}, Full Name: {per.FirstName + " " + per.SecondName + " " + per.ThirdName + " " + per.LastName}, Gender: {(per.Gender == 0 ? "Female" : "Male")}, Date Of Birth: {per.DateOfBirth.ToShortDateString()}, Phone: {per.Phone}, Email: {per.Email}, Address: {per.Address}, CreatedAt: {per.CreatedAt.ToShortDateString()}");
            }
            else
            {
                Console.WriteLine($"There No Person With The Email: {email} Was Found");
            }

            Console.WriteLine("-----------------------------------------------------------------------------------------------------\n\n");

        }
        public static async Task AddNewPerson(Person person, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var personsServices = scope.ServiceProvider.GetRequiredService<PersonServices>();
            int NewPersonID = await personsServices.AddNewPerson(person, ct);
            if(NewPersonID>0)
            {
                Console.WriteLine($"New Person Has Been Added Successfully With ID: {NewPersonID}");
            }
            else
            {
                Console.WriteLine("Failed Adding New Person");
            }

            Console.WriteLine("-----------------------------------------------------------------------------------------------------\n\n");

        }
        public static async Task UpdatePerson(Person person, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var personsServices = scope.ServiceProvider.GetRequiredService<PersonServices>();
            bool updated =  await personsServices.UpdatePerson(person, ct);
            if(updated)
            {
                Console.WriteLine($"Person With ID: {person.PersonID} Has Been Updated Successfully");
            }
            else
            {
                Console.WriteLine($"Failed Updating Person With ID: {person.PersonID}");
            }

            Console.WriteLine("-----------------------------------------------------------------------------------------------------\n\n");

        }
        public static async Task DeletePerson(int personID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var personsServices = scope.ServiceProvider.GetRequiredService<PersonServices>();
            bool deleted = await personsServices.DeletePerson(personID, ct);
            if(deleted)
            {
                Console.WriteLine($"Person With ID: {personID} Has Been Successfully Deleted");
            }
            else
            {
                Console.WriteLine($"Failed Deleting Person With ID: {personID}");
            }
            Console.WriteLine("-----------------------------------------------------------------------------------------------------\n\n");

        }
        public static async Task GetRoleByID(int id, CancellationToken ct)
        {
            using var scope = Provider.CreateScope();
            var roleServices = scope.ServiceProvider.GetRequiredService<RoleServices>();
            Role role = await roleServices.GetRoleByID(id, ct);
            if(role!=null)
            {
                Console.WriteLine($"Role ID: {role.RoleID}, Role Name: {role.RoleName}");
            }
            else
            {
                Console.WriteLine($"No Role With This ID: {id} Was Found");
            }
            Console.WriteLine("-----------------------------------------------------------\n");

        }
        public static async Task GetAllRoles(CancellationToken ct)
        {
            using var scope = Provider.CreateScope();
            var roleServices = scope.ServiceProvider.GetRequiredService<RoleServices>();

            List<Role> roles = await roleServices.GetAllRoles(ct);
            foreach(Role r in roles)
            {
                Console.WriteLine($"Role ID: {r.RoleID}, Role Name: {r.RoleName}");
                Console.WriteLine("-----------------------------------------------------------\n");
            }
        }
        public static async Task GetdoctorByID(int id, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var docServices = scope.ServiceProvider.GetRequiredService<DoctorServices>();
            Doctor doct = await docServices.GetDoctorByID(id, ct);
            if(doct!=null)
            {
                Console.WriteLine($"Doctor ID: {doct.DoctorID}, Person ID: {doct.PersonID}, Specialty ID: {doct.SpecialtyID}, License Number: {doct.LicenseNumber}, Hiring Date: {doct.HireDate:yyyy-MM-dd}, Status: {(doct.IsActive ? "Active" : "Not Active")}");
            }
            Console.WriteLine("----------------------------------------------------------\n");

        }
        public static async Task GetdoctorByLicenseNumber(string licenseNumber, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var docServices = scope.ServiceProvider.GetRequiredService<DoctorServices>();
            Doctor doct = await docServices.GetDoctorByLicenseNumber(licenseNumber, ct);
            if (doct != null)
            {
                Console.WriteLine($"Doctor ID: {doct.DoctorID}, Person ID: {doct.PersonID}, Specialty ID: {doct.SpecialtyID}, License Number: {doct.LicenseNumber}, Hiring Date: {doct.HireDate:yyyy-MM-dd}, Status: {(doct.IsActive ? "Active" : "Not Active")}");
            }
            Console.WriteLine("----------------------------------------------------------\n");
        }
        public static async Task IsDoctorExistsByLicenseNumber(string licenseNumber, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var docServices = scope.ServiceProvider.GetRequiredService<DoctorServices>();
            bool IsExist = await docServices.IsDoctorExistsByLicenseNumber(licenseNumber, ct);
            if (IsExist)
            {
                Console.WriteLine($"Yes Doctor With Licesne Number {licenseNumber} Already Exist");
            }
            else
            {
                Console.WriteLine($"There Is No Doctor With Licesne Number: {licenseNumber}");
            }
            Console.WriteLine("----------------------------------------------------------\n");
        }
        public static async Task GetAllDoctors(CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var docServices = scope.ServiceProvider.GetRequiredService<DoctorServices>();
            List<DoctorsListDTO> docs = await docServices.GetAllDoctors(ct);
            foreach(DoctorsListDTO d in docs)
            {
                Console.WriteLine($"Doctor ID: {d.DoctorID}, Specialty ID: {d.SpecialtyID},Specialty: {d.SpecialtyName}, Person ID: {d.PersonID}, Specialty ID: {d.SpecialtyID}, License Number: {d.LicenseNumber}, Hiring Date: {d.HireDate:yyyy-MM-dd}, Status: {(d.IsActive ? "Active" : "Not Active")}");
            }
            Console.WriteLine("----------------------------------------------------------\n");
        }
        public static async Task AddNewDoctor(Doctor newDoctor, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var docServices = scope.ServiceProvider.GetRequiredService<DoctorServices>();
            int newDocID = await docServices.AddNewDoctor(newDoctor, ct);
            
            if(newDocID==-1)
            {
                Console.WriteLine($"Adding New Doctor Failed");
            }
            else if(newDocID == -2)
            {
                Console.WriteLine($"Doctor With The Same License Number Already Exist {newDoctor.LicenseNumber}");
            }
            else
            {
                Console.WriteLine($"New Doctor Added With ID {newDocID}");

            }


        }
        public static async Task UpdateDoctor(Doctor doc, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var docServices = scope.ServiceProvider.GetRequiredService<DoctorServices>();
            bool updated = await docServices.UpdateDoctor(doc, ct);
            if(updated)
            {
                Console.WriteLine($"Doctor With ID: {doc.DoctorID} Has Been Successfully Updated");
            }
            else
            {
                Console.WriteLine($"Failed Updating Doctor With ID: {doc.DoctorID}");
            }
        }
        public static async Task DeleteDoctor(int id, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var docServices = scope.ServiceProvider.GetRequiredService<DoctorServices>();
            bool deleted = await docServices.DeleteDoctor(id, ct);
            if(deleted)
            {
                Console.WriteLine($"Doctor With ID: {id} Has Been Successfully Deleted");
            }
            else
            {
                Console.WriteLine($"Failed Deleting Doctor With ID: {id}");
            }

        }
        public static async Task AddDoctorSchedule(List<DoctorSchedule> scheds, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var schedServs = scope.ServiceProvider.GetRequiredService<DoctorScheduleServices>();
            List<int> ids = await schedServs.AddDoctorScheduleAsync(scheds, ct);
            foreach(int i in ids)
            {
                Console.WriteLine(i);
            }

        }
        public static async Task UpdateDoctorSchedule(List<DoctorSchedule> sched, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var schedServs = scope.ServiceProvider.GetRequiredService<DoctorScheduleServices>();
            List<int> ids = await schedServs.UpdateDoctorScheduleAsync(sched, ct);
            foreach (int i in ids)
            {
                Console.WriteLine(i);
            }
        }
        public static async Task DeleteDoctorSchedule(int doctorID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var schedServs = scope.ServiceProvider.GetRequiredService<DoctorScheduleServices>();
            bool deleted = await schedServs.DeleteDoctorSchedulesByDoctorIDAsync(doctorID, ct);
            if(deleted)
            {
                Console.WriteLine($"Doctor Scheule Of Doctor With ID: {doctorID} Has Been Successfully Deleted");
            }

        }
        public static async Task GetDoctorScheduleByDoctorID(int doctorID, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var schedServs = scope.ServiceProvider.GetRequiredService<DoctorScheduleServices>();
            List<DoctorSchedule> sched = await schedServs.GetDoctorScheduleByDoctorIDAsync(doctorID, ct); 
            foreach(var s in sched)
            {
                Console.WriteLine($"Record: {s.ScheduleID} Is For Doctor With ID: {s.DoctorID} He Works At {s.DayOfWeek} Days Of The Week From: {s.StartTime} Untill {s.EndTime}");
            }

        }
        public static async Task PrintBookedSlots(int doctorID,DateTime appointmentDate,CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var aptService = scope.ServiceProvider.GetRequiredService<AppointmentServices>();


            List<string> bookedSlots = await aptService.GetBookedSlotsForDoctor(doctorID, appointmentDate, ct);

            Console.WriteLine($"Booked Appointments For Doctor With ID: {doctorID} At Date:{appointmentDate:yyyy-MM-dd}:");

            if (bookedSlots.Count == 0)
            {
                Console.WriteLine("There Are No Slots Appoitnemtns Booked In This Day");
                return;
            }

            foreach (string slot in bookedSlots)
            {
                Console.WriteLine($"  - {slot}");
            }
        }
        public static async Task<bool> UpdateAppointment(int appointmentID, CancellationToken ct = default)
        {
  
            using var scope = Provider.CreateScope();
            var aptService = scope.ServiceProvider.GetRequiredService<AppointmentServices>();

            var existing = await aptService.GetAppointmentByID(appointmentID, ct);
            if (existing == null)
            {
                Console.WriteLine($"Appointment #{appointmentID} not found.");
                return false;
            }

            existing.Notes = "Updated notes from Program.cs";
            existing.Status = enStatus.Completed.ToString();

            bool updated = await aptService.UpdateAppointment(existing, ct);
            Console.WriteLine($"Update result for Appointment #{appointmentID}: {updated}");
            return updated;
        }
        public static async Task<int> AddAppointment(Appointment app, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var aptService = scope.ServiceProvider.GetRequiredService<AppointmentServices>();
            int newID = await aptService.AddNewAppointment(app, ct);
            Console.WriteLine($"New AppointmentID returned: {newID}");
            return newID;
        }
        public static async Task<bool> CheckAptConflict(int doctorID, DateTime appointmentDate, int excludeAppointmentID = -1, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var aptService = scope.ServiceProvider.GetRequiredService<AppointmentServices>();
            bool hasConflict = await aptService.CheckAppointmentConflict(doctorID, appointmentDate, excludeAppointmentID, ct);
            return hasConflict;
        }
        public static async Task GetAppointmentByID(int id, CancellationToken ct)
        {
            using var scope = Provider.CreateScope();
            var aptService = scope.ServiceProvider.GetRequiredService<AppointmentServices>();
            Appointment a = await aptService.GetAppointmentByID(id, ct);
            if(a==null)
            {
                Console.WriteLine("There Is No Appoitnemt With ID: " + id);
                return;
            }

            Console.WriteLine($"{a.AppointmentID} | {a.DoctorID} | {a.PatientID} | {a.UserID} | {a.ServiceID} | {a.AppointmentDate:yyyy-MM-dd HH:mm} | {a.Status}");
        }
        public static async Task GetAllAppointments(CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var aptService = scope.ServiceProvider.GetRequiredService<AppointmentServices>();
            List<AppointmentListItem> appointments = await aptService.GetAllAppointments(ct);

            Console.WriteLine($"Total appointments: {appointments.Count}");
            foreach (var a in appointments)
            {
                Console.WriteLine($"{a.AppointmentID} | {a.PatientName} | {a.DoctorName} | {a.SpecialtyName} | {a.ServiceName} | {a.AppointmentDate:yyyy-MM-dd HH:mm} | {a.Status}");
            }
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