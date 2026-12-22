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
                    .Include(p=>p.Person)
                    .Include(s=>s.Specialty)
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

        public async Task<int> AddNewDoctor(Doctor doc, Person per, CancellationToken ct = default)
        {
            if (doc == null || per == null)
                return -1;

            await using var transaction = await _dbcontext.Database.BeginTransactionAsync(ct);

            try
            {
                per.PersonID = 0;
                await _dbcontext.Persons.AddAsync(per, ct);
                await _dbcontext.SaveChangesAsync(ct);

                if (per.PersonID <= 0)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return -1;
                }

                doc.DoctorID = 0;
                doc.PersonID = per.PersonID;

                await _dbcontext.Doctors.AddAsync(doc, ct);
                await _dbcontext.SaveChangesAsync(ct);

                if (doc.DoctorID <= 0)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return -1;
                }

                await transaction.CommitAsync(ct);
                return doc.DoctorID;
            }
            catch (OperationCanceledException)
            {
                try { await transaction.RollbackAsync(CancellationToken.None); } catch { /* ignore */ }
                throw;
            }
            catch (Exception ex)
            {
                try { await transaction.RollbackAsync(CancellationToken.None); } catch { /* ignore */ }
                _logger.LogToConsole(ex, $"AddNewDoctor(License = {doc.LicenseNumber}, Email = {per.Email}) Failed");
                return -1;
            }
        }
        public async Task<bool> UpdateDoctor(Doctor doctor, Person person, CancellationToken ct = default)
        {
            if (doctor == null || person == null || doctor.DoctorID <= 0 || person.PersonID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid Doctor or Person data in DoctorRepo.UpdateDoctor."),
                    $"Invalid input in DoctorRepo.UpdateDoctor (DoctorID = {doctor?.DoctorID}, PersonID = {person?.PersonID})");
                return false;
            }

            if (doctor.SpecialtyID <= 0 || string.IsNullOrWhiteSpace(doctor.LicenseNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("SpecialtyID and LicenseNumber are required."),
                    $"Missing required doctor fields in DoctorRepo.UpdateDoctor (DoctorID = {doctor.DoctorID})");
                return false;
            }

            if (string.IsNullOrWhiteSpace(person.FirstName) ||
                string.IsNullOrWhiteSpace(person.LastName) ||
                string.IsNullOrWhiteSpace(person.Phone) ||
                string.IsNullOrWhiteSpace(person.Email) ||
                string.IsNullOrWhiteSpace(person.Address))
            {
                _logger.LogToConsole(
                    new ArgumentException("Required person fields are missing."),
                    $"Missing required person fields in DoctorRepo.UpdateDoctor (PersonID = {person.PersonID})");
                return false;
            }

            await using var transaction = await _dbcontext.Database.BeginTransactionAsync(ct);

            try
            {
                var doc = await _dbcontext.Doctors
                    .FirstOrDefaultAsync(d => d.DoctorID == doctor.DoctorID, ct);

                if (doc == null)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Doctor with ID {doctor.DoctorID} was not found."),
                        $"Doctor not found in DoctorRepo.UpdateDoctor (DoctorID = {doctor.DoctorID})");
                    return false;
                }

                int targetPersonId = doc.PersonID > 0 ? doc.PersonID : person.PersonID;
                if (targetPersonId != person.PersonID)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    _logger.LogToConsole(
                        new InvalidOperationException("PersonID does not match the doctor's linked PersonID."),
                        $"PersonID mismatch in DoctorRepo.UpdateDoctor (DoctorID = {doctor.DoctorID}, DbPersonID = {doc.PersonID}, InputPersonID = {person.PersonID})");
                    return false;
                }

                var per = await _dbcontext.Persons
                    .FirstOrDefaultAsync(x => x.PersonID == targetPersonId, ct);

                if (per == null)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Person with ID {targetPersonId} was not found."),
                        $"Person not found in DoctorRepo.UpdateDoctor (PersonID = {targetPersonId})");
                    return false;
                }

                per.FirstName = person.FirstName.Trim();
                per.SecondName = string.IsNullOrWhiteSpace(person.SecondName) ? null : person.SecondName.Trim();
                per.ThirdName = string.IsNullOrWhiteSpace(person.ThirdName) ? null : person.ThirdName.Trim();
                per.LastName = person.LastName.Trim();
                per.Gender = person.Gender;
                per.DateOfBirth = person.DateOfBirth;
                per.Phone = person.Phone.Trim();
                per.Email = person.Email.Trim();
                per.Address = person.Address.Trim();

                doc.SpecialtyID = doctor.SpecialtyID;
                doc.LicenseNumber = doctor.LicenseNumber.Trim();
                doc.HireDate = doctor.HireDate;
                doc.IsActive = doctor.IsActive;

                await _dbcontext.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                return true;
            }
            catch (OperationCanceledException)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                _logger.LogToConsole(ex, $"Error in DoctorRepo.UpdateDoctor (DoctorID = {doctor?.DoctorID}, PersonID = {person?.PersonID})");
                return false;
            }
        }
        public async Task<bool> DeleteDoctor(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(id), id, "Id must be greater than zero."),
                    $"Invalid Id in DoctorRepo.DeleteDoctor (Id = {id})");
                return false;
            }

            await using var transaction = await _dbcontext.Database.BeginTransactionAsync(ct);
            try
            {
                var doctorLink = await _dbcontext.Doctors
                    .AsNoTracking()
                    .Where(d => d.DoctorID == id)
                    .Select(d => new { d.DoctorID, d.PersonID })
                    .FirstOrDefaultAsync(ct);

                if (doctorLink == null)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return false;
                }

                int rowsAffected = await _dbcontext.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC dbo.SP_DeleteDoctor @DoctorID = {id}",
                    ct);

                if (rowsAffected == 0)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return false;
                }

                int deletedRows = await _dbcontext.Persons
                    .Where(p => p.PersonID == doctorLink.PersonID)
                    .ExecuteDeleteAsync(ct);

                if (deletedRows == 0)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    _logger.LogToConsole(
                        new InvalidOperationException($"Person with ID {doctorLink.PersonID} could not be deleted."),
                        $"Person delete failed in DoctorRepo.DeleteDoctor (DoctorID = {id}, PersonID = {doctorLink.PersonID})");
                    return false;
                }

                await transaction.CommitAsync(ct);
                return true;
            }
            catch (OperationCanceledException)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                _logger.LogToConsole(ex, $"Deleting Doctor With ID: {id} failed");
                return false;
            }
        }

        public async Task<List<DoctorsListDTO>?> GetAllDoctors(int pageNumber = 1, int pageSize = 1, CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.Database.SqlQuery<DoctorsListDTO>($"EXEC dbo.SP_GetAllDoctors @PageNumber = {pageNumber}, @PageSize = {pageSize}").ToListAsync(ct);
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
                    .Include(p=>p.Person)
                    .Include(s=>s.Specialty)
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