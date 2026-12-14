using CMSEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.Doctors
{
    public class DoctorRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public DoctorRepo(CMSDbContext dbContext, clsConsoleLogger logger)
        {
            _dbcontext = dbContext;
            _logger = logger;
        }

        public async Task<Doctor?> GetDoctorByID(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
            {
                return null;
            }
            try
            {
                return await _dbcontext.Doctors
                    .AsNoTracking()
                    .FirstOrDefaultAsync(d => d.DoctorID == doctorID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"GetDoctorByID(Doctor ID = {doctorID}) Failed");
                return null;
            }
        }

        public async Task<int> AddNewDoctor(Doctor doc, CancellationToken ct = default)
        {
            if (doc == null || doc.PersonID <= 0 || doc.SpecialtyID <= 0 || string.IsNullOrWhiteSpace(doc.LicenseNumber))
                return -1;

            try
            {
                var newDoctor = new Doctor
                {
                    PersonID = doc.PersonID,
                    SpecialtyID = doc.SpecialtyID,
                    LicenseNumber = doc.LicenseNumber.Trim(),
                    HireDate = doc.HireDate,
                    IsActive = doc.IsActive
                };

                await _dbcontext.Doctors.AddAsync(newDoctor, ct);
                await _dbcontext.SaveChangesAsync(ct);
                return newDoctor.DoctorID > 0 ? newDoctor.DoctorID : -1;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"AddNewDoctor(Person ID = {doc.PersonID}, License = {doc.LicenseNumber}) Failed");
                return -1;
            }
        }

        public async Task<bool> UpdateDoctor(Doctor doc, CancellationToken ct = default)
        {
            if (doc == null || doc.DoctorID <= 0 || doc.PersonID <= 0 || doc.SpecialtyID <= 0 || string.IsNullOrWhiteSpace(doc.LicenseNumber))
            {
                return false;
            }

            try
            {
                var ndoc = await _dbcontext.Doctors.FirstOrDefaultAsync(d => d.DoctorID == doc.DoctorID, ct);
                if (ndoc == null)
                {
                    return false;
                }

                ndoc.PersonID = doc.PersonID;
                ndoc.SpecialtyID = doc.SpecialtyID;
                ndoc.LicenseNumber = doc.LicenseNumber.Trim();
                ndoc.HireDate = doc.HireDate;
                ndoc.IsActive = doc.IsActive;

                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"UpdateDoctor(Doctor ID = {doc.DoctorID}) Failed");
                return false;
            }
        }

        public async Task<bool> DeleteDoctor(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
                return false;

            try
            {
                int rowsAffected = await _dbcontext.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC dbo.SP_DeleteDoctor @DoctorID = {doctorID}",
                    ct);

                return rowsAffected > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Deleting Doctor With ID: {doctorID} failed");
                return false;
            }
        }

        public async Task<List<DoctorsListDTO>?> GetAllDoctors(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.Database.SqlQuery<DoctorsListDTO>($"EXEC dbo.SP_GetAllDoctors").ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"GetAllDoctors Function Failed");
                return null;
            }
        }

        public async Task<bool> IsDoctorExistsByLicenseNumber(string licenseNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(licenseNumber))
                return false;

            try
            {
                string cleanLicense = licenseNumber.Trim();

                return await _dbcontext.Doctors
                    .AsNoTracking()
                    .AnyAsync(d => d.LicenseNumber == cleanLicense, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(
                    ex,
                    $"IsDoctorExistsByLicenseNumber( Doctor License Number = {licenseNumber}) Failed");
                return false;
            }
        }

        public async Task<Doctor?> GetDoctorByLicenseNumber(string licenseNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(licenseNumber))
            {
                return null;
            }
            try
            {
                string cleanLicense = licenseNumber.Trim();

                return await _dbcontext.Doctors
                    .AsNoTracking()
                    .FirstOrDefaultAsync(d => d.LicenseNumber == cleanLicense, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"GetDoctorByLicenseNumber(doctor license number = {licenseNumber})");
                return null;
            }
        }
    }
}