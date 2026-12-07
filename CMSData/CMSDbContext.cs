using CMSEntities;
using Microsoft.EntityFrameworkCore;

namespace CMSData
{
    public class CMSDbContext : DbContext
    {
        public CMSDbContext(DbContextOptions<CMSDbContext> options)
            : base(options)
        {
        }

        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<InsuranceCompany> InsuranceCompanies { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceDetail> InvoiceDetails { get; set; }
        public DbSet<MedicalService> MedicalServices { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Person> Persons { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<PrescriptionDetail> PrescriptionDetails { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Specialty> Specialties { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Visit> Visits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.ToTable("Appointments");
                entity.HasKey(e => e.AppointmentID);

                entity.Property(e => e.AppointmentDate).HasColumnType("datetime");
                entity.Property(e => e.Status).HasColumnType("nvarchar(20)");
                entity.Property(e => e.Notes).HasColumnType("nvarchar(500)");

                entity.HasOne(e => e.Doctor)
                .WithMany(a => a.Appointments)
                .HasForeignKey(e => e.DoctorID)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Patient)
                .WithMany(e => e.Appointments)
                .HasForeignKey(e => e.PatientID)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.MedicalService)
                .WithMany(e => e.Appointments)
                .HasForeignKey(e => e.ServiceID)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.User)
                .WithMany(e => e.Appointments)
                .HasForeignKey(e => e.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            });
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.ToTable("Doctors");
                entity.HasKey(e => e.DoctorID);

                entity.HasIndex(e => e.PersonID, "UQ__Doctors__AA2FFB84B08A3044").IsUnique();
                entity.HasIndex(e => e.LicenseNumber, "UQ__Doctors__E8890166F27FEB1D").IsUnique();

                entity.Property(e => e.LicenseNumber).HasColumnType("nvarchar(50)");
                entity.Property(e => e.HireDate).HasColumnType("date");
                entity.Property(e => e.IsActive).HasColumnType("bit");

                entity.HasOne(e => e.Person)
                .WithOne(p => p.Doctor)
                .HasForeignKey<Doctor>(e => e.PersonID)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Specialty)
                .WithMany(s => s.Doctors)
                .HasForeignKey(e => e.SpecialtyID)
                .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<DoctorSchedule>(entity =>
            {
                entity.ToTable("DoctorSchedules");
                entity.HasKey(e => e.ScheduleID);


                entity.Property(e => e.StartTime).HasColumnType("time(7)");
                entity.Property(e => e.EndTime).HasColumnType("time(7)");

                entity.HasOne(e => e.Doctor)
                .WithMany(s => s.DoctorSchedules)
                .HasForeignKey(e => e.DoctorID)
                .OnDelete(DeleteBehavior.Restrict);

            });
            modelBuilder.Entity<InsuranceCompany>(entity =>
            {
                entity.ToTable("InsuranceCompanies");
                entity.HasKey(e => e.InsuranceCompanyID);

                entity.HasIndex(e => e.CompanyName, "UQ__Insuranc__9BCE05DCC12C44ED").IsUnique();

                entity.Property(e => e.CompanyName).HasColumnType("nvarchar(100)");
                entity.Property(e => e.ContactPhone).HasColumnType("nvarchar(20)");
                entity.Property(e => e.ContactEmail).HasColumnType("nvarchar(50)");
                entity.Property(e=>e.CoveragePercentage).HasColumnType("decimal(5, 2)");
            });
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.ToTable("Invoices");
                entity.HasKey(e => e.InvoiceID);

                entity.HasIndex(e => e.VisitID, "UQ_Invoices_VisitID_NotNull").IsUnique();

                entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(10, 2)");
                entity.Property(e => e.InsuranceCoveredAmount).HasColumnType("decimal(10, 2)");
                entity.Property(e => e.PatientShareAmount).HasColumnType("decimal(10, 2)");
                entity.Property(e => e.PaymentStatus).HasColumnType("nvarchar(20)");


                entity.HasOne(i => i.Visit)
                      .WithOne()
                      .HasForeignKey<Invoice>(i => i.VisitID)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.Restrict);



            });
            modelBuilder.Entity<InvoiceDetail>(entity =>
            {
                entity.ToTable("InvoiceDetails");
                entity.HasKey(e => e.InvoiceDetailID);

                entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
                entity.Property(e => e.LineTotal).HasColumnType("decimal(10, 2)");

                entity.HasOne(e => e.Invoice)
                .WithMany(d => d.InvoiceDetails)
                .HasForeignKey(e => e.InvoiceID)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.Service)
                .WithMany(s => s.InvoiceDetails)
                .HasForeignKey(s => s.ServiceID)
                .OnDelete(DeleteBehavior.Restrict);
            
            });
            modelBuilder.Entity<MedicalService>(entity =>
            {
                entity.ToTable("MedicalServices");
                entity.HasKey(e => e.ServiceID);

                entity.HasIndex(e => e.ServiceName, "UQ__MedicalS__A42B5F99B6DC7A90").IsUnique();

                entity.Property(e => e.ServiceName).HasColumnType("nvarchar(100)");
                entity.Property(e => e.Price).HasColumnType("decimal(10,2)");

                entity.HasOne(s => s.Specialty)
                .WithMany(m => m.MedicalServices)
                .HasForeignKey(s => s.SpecialtyID)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

          
            });
            modelBuilder.Entity<Medicine>(entity =>
            {
                entity.ToTable("Medicines");
                entity.HasKey(e => e.MedicineID);

                entity.HasIndex(e=>e.MedicineName, "UQ__Medicine__D61E2C0E1F05C873").IsUnique();

                entity.Property(e => e.MedicineName).HasColumnType("nvarchar(100)");
                entity.Property(e => e.ActiveIngredient).HasColumnType("nvarchar(100)");
                entity.Property(e => e.Form).HasColumnType("nvarchar(50)");

            });
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.ToTable("Patients");
                entity.HasKey(e => e.PatientID);

                entity.HasIndex(e=>e.PersonID, "UQ__Patients__AA2FFB84C8F6D143").IsUnique();

                entity.Property(e => e.BloodType).HasColumnType("varchar(5)");

                entity.Property(e => e.InsurancePolicyNumber).HasColumnType("nvarchar(50)");
                entity.Property(e => e.EmergencyContactPhone).HasColumnType("nvarchar(20)");

                entity.HasOne(i => i.InsuranceCompany)
                .WithMany(p => p.Patients)
                .HasForeignKey(i => i.InsuranceCompanyID)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Person)
                .WithOne(p => p.Patient)
                .HasForeignKey<Patient>(p => p.PersonID)
                .OnDelete(DeleteBehavior.Restrict);
               

            });
            modelBuilder.Entity<Person>(entity =>
            {
                entity.ToTable("Persons");
                entity.HasKey(e => e.PersonID);

                entity.HasIndex(e=>e.Phone, "UQ__Persons__5C7E359E052E0C06").IsUnique();
                entity.HasIndex(e=>e.Email, "UQ__Persons__A9D10534BD5F8E4A").IsUnique();

                entity.Property(e => e.FirstName).HasColumnType("nvarchar(50)");
                entity.Property(e => e.SecondName).HasColumnType("nvarchar(50)");
                entity.Property(e => e.ThirdName).HasColumnType("nvarchar(50)");
                entity.Property(e => e.LastName).HasColumnType("nvarchar(50)");
                entity.Property(e => e.Gender).HasColumnType("tinyint");
                entity.Property(e => e.DateOfBirth).HasColumnType("date");
                entity.Property(e => e.Phone).HasColumnType("nvarchar(20)");
                entity.Property(e => e.Email).HasColumnType("nvarchar(100)");
                entity.Property(e => e.Address).HasColumnType("nvarchar(250)");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            });
            modelBuilder.Entity<Prescription>(entity =>
            {
                entity.ToTable("Prescriptions");
                entity.HasKey(e => e.PrescriptionID);

                entity.HasIndex(e=>e.VisitID, "UQ__Prescrip__4D3AA1BF1634CA2F").IsUnique();
                entity.Property(e => e.Notes).HasColumnType("nvarchar(500)");

                entity.HasOne(v => v.Visit)
                .WithOne(p => p.Prescription)
                .HasForeignKey<Prescription>(p => p.VisitID)
                .OnDelete(DeleteBehavior.Restrict);

         
            });
            modelBuilder.Entity<PrescriptionDetail>(entity =>
            {
                entity.ToTable("PrescriptionDetails");
                entity.HasKey(e => e.PrescriptionDetailID);

                entity.Property(e => e.Dosage).HasColumnType("nvarchar(100)");
                entity.Property(e => e.Duration).HasColumnType("nvarchar(50)");

                entity.HasOne(m => m.Medicine)
                .WithMany(p => p.PrescriptionDetails)
                .HasForeignKey(m => m.MedicineID)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(m => m.Prescription)
                .WithMany(p => p.PrescriptionDetails)
                .HasForeignKey(m => m.PrescriptionID)
                .OnDelete(DeleteBehavior.Restrict);

            });
            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("Roles");
                entity.HasKey(e => e.RoleID);

                entity.HasIndex(e=>e.RoleName, "UQ__Roles__8A2B6160087BC400").IsUnique();

                entity.Property(e=>e.RoleName).HasColumnType("nvarchar(50)");
            });
            modelBuilder.Entity<Specialty>(entity =>
            {
                entity.ToTable("Specialties");
                entity.HasKey(e => e.SpecialtyID);

                entity.HasIndex(e => e.SpecialtyName, "UQ__Specialt__7DCA574863104765").IsUnique();

                entity.Property(e => e.SpecialtyName).HasColumnType("nvarchar(100)");
                entity.Property(e => e.Description).HasColumnType("nvarchar(MAX)");


            });
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.UserID);



                entity.HasIndex(e => e.Username, "UQ__Users__536C85E48460EAF4").IsUnique();
                entity.HasIndex(e => e.PersonID, "UQ__Users__AA2FFB84E48861B1").IsUnique();

                entity.Property(e => e.Username).HasColumnType("nvarchar(50)");
                entity.Property(e => e.PasswordHash).HasColumnType("nvarchar(255)");
                entity.Property(e => e.IsActive).HasColumnType("bit");

                entity.HasOne(p => p.Person)
                .WithOne(u => u.User)
                .HasForeignKey<User>(p => p.PersonID)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Role)
                .WithMany(u => u.Users)
                .HasForeignKey(r => r.RoleID)
                .OnDelete(DeleteBehavior.Restrict);



            });
            modelBuilder.Entity<Visit>(entity =>
            {
                entity.ToTable("Visits");
                entity.HasKey(e => e.VisitID);

                entity.Property(e => e.VisitDate).HasColumnType("datetime");
                entity.Property(e => e.Symptoms).HasColumnType("nvarchar(MAX)");
                entity.Property(e => e.Diagnosis).HasColumnType("nvarchar(MAX)");
                entity.Property(e => e.VitalSigns_BP).HasColumnType("varchar(20)");
                entity.Property(e => e.VitalSigns_Temp).HasColumnType("decimal(4, 1)");

                entity.HasOne(v => v.Appointment)
                      .WithMany()
                      .HasForeignKey(v => v.AppointmentID)
                      .OnDelete(DeleteBehavior.Restrict);


            });
        }
    }
}