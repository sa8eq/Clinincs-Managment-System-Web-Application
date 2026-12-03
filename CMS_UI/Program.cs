using CMSData;
using CMSEntities;
using CMSLogic;
using CMSLogic.Appointments;
using CMSLogic.DoctorSchedules;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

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

            //await GetAllAppointments(ct.Token);
            //Console.WriteLine("----------------------------------------------------------\n");
            //await GetAppointmentByID(47, ct.Token);
            //Console.WriteLine("----------------------------------------------------------\n");
            //int doctorID = 5;
            //DateTime date = new DateTime(2026, 7, 27, 14, 20, 0);
            //bool hasConflict = await CheckAptConflict(doctorID, date, -1, ct.Token);
            //if (hasConflict)
            //{
            //    Console.WriteLine("There Is A Previous Appoitnment In The Same Time");
            //}
            //else
            //{
            //    Console.WriteLine("There Is No Previous Appoitnment In The Same Time, You Can Book The Appoitnemtn At The Chosen Time");
            //}
            //Console.WriteLine("----------------------------------------------------------\n");
            //await PrintBookedSlots(6, new DateTime(2026, 7, 28), ct.Token);
            //Console.WriteLine("----------------------------------------------------------\n");
            //var newAppointment = new Appointment
            //{
            //    PatientID = 4,
            //    DoctorID = 6,
            //    UserID = 2,
            //    ServiceID = 6,
            //    AppointmentDate = new DateTime(2026, 10, 28, 12, 30, 0),
            //    Status = enStatus.Pending.ToString()
            //};
            //await AddAppointment(newAppointment, ct.Token);
            //Console.WriteLine("----------------------------------------------------------\n");
            //bool IsUpdated = await UpdateAppointment(49);
            //if (IsUpdated)
            //{
            //    Console.WriteLine("Appointment Has Successfully Updated");
            //}
            //else
            //{
            //    Console.WriteLine("Failed Updating Appointment");
            //}


            List<DoctorSchedule> scheds = new List<DoctorSchedule>
            {
                new DoctorSchedule
                {
                    DoctorID = 5,
                    DayOfWeek = 1,
                    StartTime = new TimeSpan(9, 0,0),
                    EndTime = new TimeSpan(17, 0,0)
                },
                new DoctorSchedule
                {
                    DoctorID = 5,
                    DayOfWeek = 2,
                    StartTime = new TimeSpan(10, 0,0),
                    EndTime = new TimeSpan(16, 0,0)
                },
                new DoctorSchedule
                {
                    DoctorID = 5,
                    DayOfWeek = 3,
                    StartTime = new TimeSpan(9, 30,0),
                    EndTime = new TimeSpan(15, 30,0)
                }
            };
            //await AddDoctorSchedule(scheds, ct.Token);
            //await GetDoctorScheduleByDoctorID(5, ct.Token);
            //await DeleteDoctorSchedule(5, ct.Token);
            //await UpdateDoctorSchedule(scheds, ct.Token);
            //foreach (var item in scheds)
            //{
            //    item.ScheduleID = 0;
            //}
            //await UpdateDoctorSchedule(scheds, ct.Token);
            //foreach (var item in scheds)
            //{
            //    item.ScheduleID = 0;
            //}
            //await UpdateDoctorSchedule(scheds, ct.Token);
            //foreach (var item in scheds)
            //{
            //    item.ScheduleID = 0;
            //}
            //await UpdateDoctorSchedule(scheds, ct.Token);
            //foreach (var item in scheds)
            //{
            //    item.ScheduleID = 0;
            //}
            //await UpdateDoctorSchedule(scheds, ct.Token);
        }

        public static async Task AddDoctorSchedule(List<DoctorSchedule> scheds, CancellationToken ct)
        {
            using var scope = Provider.CreateScope();
            var schedServs = scope.ServiceProvider.GetRequiredService<DoctorScheduleService>();
            List<int> ids = await schedServs.AddDoctorScheduleAsync(scheds, ct);
            foreach(int i in ids)
            {
                Console.WriteLine(i);
            }

        }
        public static async Task UpdateDoctorSchedule(List<DoctorSchedule> sched, CancellationToken ct)
        {
            using var scope = Provider.CreateScope();
            var schedServs = scope.ServiceProvider.GetRequiredService<DoctorScheduleService>();
            List<int> ids = await schedServs.UpdateDoctorScheduleAsync(sched, ct);
            foreach (int i in ids)
            {
                Console.WriteLine(i);
            }
        }
        public static async Task DeleteDoctorSchedule(int doctorID, CancellationToken ct)
        {
            using var scope = Provider.CreateScope();
            var schedServs = scope.ServiceProvider.GetRequiredService<DoctorScheduleService>();
            bool deleted = await schedServs.DeleteDoctorSchedulesByDoctorIDAsync(doctorID, ct);
            if(deleted)
            {
                Console.WriteLine($"Doctor Scheule Of Doctor With ID: {doctorID} Has Been Successfully Deleted");
            }

        }
        public static async Task GetDoctorScheduleByDoctorID(int doctorID, CancellationToken ct)
        {
            using var scope = Provider.CreateScope();
            var schedServs = scope.ServiceProvider.GetRequiredService<DoctorScheduleService>();
            List<DoctorSchedule> sched = await schedServs.GetDoctorScheduleByDoctorIDAsync(doctorID, ct); 
            foreach(var s in sched)
            {
                Console.WriteLine($"Record: {s.ScheduleID} Is For Doctor With ID: {s.DoctorID} He Works At {s.DayOfWeek} Days Of The Week From: {s.StartTime} Untill {s.EndTime}");
            }

        }
        public static async Task PrintBookedSlots(int doctorID,DateTime appointmentDate,CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var aptService = scope.ServiceProvider.GetRequiredService<AppointmentService>();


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
            var aptService = scope.ServiceProvider.GetRequiredService<AppointmentService>();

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
            var aptService = scope.ServiceProvider.GetRequiredService<AppointmentService>();
            int newID = await aptService.AddNewAppointment(app, ct);
            Console.WriteLine($"New AppointmentID returned: {newID}");
            return newID;
        }
        public static async Task<bool> CheckAptConflict(int doctorID, DateTime appointmentDate, int excludeAppointmentID = -1, CancellationToken ct = default)
        {
            using var scope = Provider.CreateScope();
            var aptService = scope.ServiceProvider.GetRequiredService<AppointmentService>();
            bool hasConflict = await aptService.CheckAppointmentConflict(doctorID, appointmentDate, excludeAppointmentID, ct);
            return hasConflict;
        }
        public static async Task GetAppointmentByID(int id, CancellationToken ct)
        {
            using var scope = Provider.CreateScope();
            var aptService = scope.ServiceProvider.GetRequiredService<AppointmentService>();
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
            var aptService = scope.ServiceProvider.GetRequiredService<AppointmentService>();
            var appointments = await aptService.GetAllAppointments(ct);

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