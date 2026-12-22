using CMSEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.Patients
{
    public class PatientRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public PatientRepo(CMSDbContext dbcontext, clsConsoleLogger logger)
        {
            _dbcontext = dbcontext;
            _logger = logger;
        }

        public async Task<Patient?> GetPatientByID(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(id), id, "Id must be greater than zero."),
                    $"Invalid Id in PatientRepo.GetPatientByID (Id = {id})");
                return null;
            }

            try
            {
                return await _dbcontext.Patients
                    .AsNoTracking()
                    .Include(p => p.Person)
                    .Include(p => p.InsuranceCompany)
                    .FirstOrDefaultAsync(p => p.PatientID == id, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientRepo.GetPatientByID (Id = {id})");
                return null;
            }
        }

        public async Task<int> AddNewPatient(Patient patient, Person person, CancellationToken ct = default)
        {
            if (patient == null || person == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(person == null ? nameof(person) : nameof(patient)),
                    "Patient or person object is null in PatientRepo.AddNewPatient");
                return -1;
            }

            if (string.IsNullOrWhiteSpace(person.FirstName) ||
                string.IsNullOrWhiteSpace(person.LastName) ||
                string.IsNullOrWhiteSpace(person.Phone) ||
                string.IsNullOrWhiteSpace(person.Email) ||
                string.IsNullOrWhiteSpace(person.Address))
            {
                _logger.LogToConsole(
                    new ArgumentException("Required person fields are missing."),
                    "Missing required person fields in PatientRepo.AddNewPatient");
                return -1;
            }

            if (string.IsNullOrWhiteSpace(patient.BloodType) || string.IsNullOrWhiteSpace(patient.EmergencyContactPhone))
            {
                _logger.LogToConsole(
                    new ArgumentException("BloodType and EmergencyContactPhone are required."),
                    "Missing required patient fields in PatientRepo.AddNewPatient");
                return -1;
            }

            await using var transaction = await _dbcontext.Database.BeginTransactionAsync(ct);

            try
            {
                person.PersonID = 0;
                person.FirstName = person.FirstName.Trim();
                person.SecondName = string.IsNullOrWhiteSpace(person.SecondName) ? null : person.SecondName.Trim();
                person.ThirdName = string.IsNullOrWhiteSpace(person.ThirdName) ? null : person.ThirdName.Trim();
                person.LastName = person.LastName.Trim();
                person.Phone = person.Phone.Trim();
                person.Email = person.Email.Trim();
                person.Address = person.Address.Trim();

                if (person.CreatedAt == default)
                {
                    person.CreatedAt = DateTime.UtcNow;
                }

                await _dbcontext.Persons.AddAsync(person, ct);
                await _dbcontext.SaveChangesAsync(ct);

                if (person.PersonID <= 0)
                {
                    await transaction.RollbackAsync(ct);
                    _logger.LogToConsole(
                        new InvalidOperationException("PersonID was not generated after saving Person."),
                        "Failed to generate PersonID in PatientRepo.AddNewPatient");
                    return -1;
                }

                patient.PatientID = 0;
                patient.PersonID = person.PersonID;
                patient.BloodType = patient.BloodType.Trim();
                patient.EmergencyContactPhone = patient.EmergencyContactPhone.Trim();
                patient.InsurancePolicyNumber = string.IsNullOrWhiteSpace(patient.InsurancePolicyNumber)
                    ? null
                    : patient.InsurancePolicyNumber.Trim();
                patient.InsuranceCompanyID = patient.InsuranceCompanyID.HasValue && patient.InsuranceCompanyID.Value > 0
                    ? patient.InsuranceCompanyID
                    : null;

                await _dbcontext.Patients.AddAsync(patient, ct);
                await _dbcontext.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);

                return patient.PatientID > 0 ? patient.PatientID : -1;
            }
            catch (OperationCanceledException)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                _logger.LogToConsole(ex, "Error in PatientRepo.AddNewPatient");
                return -1;
            }
        }

        public async Task<bool> UpdatePatient(Patient patient, Person person, CancellationToken ct = default)
        {
            if (patient == null || person == null || patient.PatientID <= 0 || person.PersonID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid Patient or Person data in PatientRepo.UpdatePatient."),
                    $"Invalid input in PatientRepo.UpdatePatient (PatientID = {patient?.PatientID}, PersonID = {person?.PersonID})");
                return false;
            }

            if (string.IsNullOrWhiteSpace(patient.BloodType) || string.IsNullOrWhiteSpace(patient.EmergencyContactPhone))
            {
                _logger.LogToConsole(
                    new ArgumentException("BloodType and EmergencyContactPhone are required."),
                    $"Missing required patient fields in PatientRepo.UpdatePatient (PatientID = {patient.PatientID})");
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
                    $"Missing required person fields in PatientRepo.UpdatePatient (PersonID = {person.PersonID})");
                return false;
            }

            await using var transaction = await _dbcontext.Database.BeginTransactionAsync(ct);

            try
            {
                var pat = await _dbcontext.Patients
                    .FirstOrDefaultAsync(p => p.PatientID == patient.PatientID, ct);

                if (pat == null)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Patient with ID {patient.PatientID} was not found."),
                        $"Patient not found in PatientRepo.UpdatePatient (PatientID = {patient.PatientID})");
                    return false;
                }

                int targetPersonId = pat.PersonID > 0 ? pat.PersonID : person.PersonID;
                if (targetPersonId != person.PersonID)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    _logger.LogToConsole(
                        new InvalidOperationException("PersonID does not match the patient's linked PersonID."),
                        $"PersonID mismatch in PatientRepo.UpdatePatient (PatientID = {patient.PatientID}, DbPersonID = {pat.PersonID}, InputPersonID = {person.PersonID})");
                    return false;
                }

                var per = await _dbcontext.Persons
                    .FirstOrDefaultAsync(x => x.PersonID == targetPersonId, ct);

                if (per == null)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Person with ID {targetPersonId} was not found."),
                        $"Person not found in PatientRepo.UpdatePatient (PersonID = {targetPersonId})");
                    return false;
                }

                per.FirstName = person.FirstName.Trim();
                per.SecondName = string.IsNullOrWhiteSpace(person.SecondName) ? null : person.SecondName.Trim();
                per.ThirdName = string.IsNullOrWhiteSpace(person.ThirdName) ? null : person.ThirdName.Trim();
                per.LastName = person.LastName.Trim();
                per.Phone = person.Phone.Trim();
                per.Email = person.Email.Trim();
                per.Address = person.Address.Trim();

                pat.BloodType = patient.BloodType.Trim();
                pat.EmergencyContactPhone = patient.EmergencyContactPhone.Trim();
                pat.InsurancePolicyNumber = string.IsNullOrWhiteSpace(patient.InsurancePolicyNumber)
                    ? null
                    : patient.InsurancePolicyNumber.Trim();
                pat.InsuranceCompanyID = patient.InsuranceCompanyID.HasValue && patient.InsuranceCompanyID.Value > 0
                    ? patient.InsuranceCompanyID
                    : null;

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
                _logger.LogToConsole(ex, $"Error in PatientRepo.UpdatePatient (PatientID = {patient?.PatientID}, PersonID = {person?.PersonID})");
                return false;
            }
        }

        public async Task<bool> DeletePatient(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(id), id, "Id must be greater than zero."),
                    $"Invalid Id in PatientRepo.DeletePatient (Id = {id})");
                return false;
            }

            await using var transaction = await _dbcontext.Database.BeginTransactionAsync(ct);

            try
            {
                var patientLink = await _dbcontext.Patients
                    .AsNoTracking()
                    .Where(p => p.PatientID == id)
                    .Select(p => new { p.PatientID, p.PersonID })
                    .FirstOrDefaultAsync(ct);

                if (patientLink == null)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Patient with ID {id} was not found."),
                        $"Patient not found in PatientRepo.DeletePatient (Id = {id})");
                    return false;
                }

                int deletedPatients = await _dbcontext.Patients
                    .Where(p => p.PatientID == id)
                    .ExecuteDeleteAsync(ct);

                if (deletedPatients == 0)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return false;
                }

                int deletedPersons = await _dbcontext.Persons
                    .Where(per => per.PersonID == patientLink.PersonID)
                    .ExecuteDeleteAsync(ct);

                if (deletedPersons == 0)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    _logger.LogToConsole(
                        new InvalidOperationException($"Person with ID {patientLink.PersonID} could not be deleted."),
                        $"Person delete failed in PatientRepo.DeletePatient (PatientID = {id}, PersonID = {patientLink.PersonID})");
                    return false;
                }

                await transaction.CommitAsync(ct);
                return true;
            }
            catch (OperationCanceledException)
            {
                try { await transaction.RollbackAsync(CancellationToken.None); } catch { /* ignore */ }
                throw;
            }
            catch (Exception ex)
            {
                try { await transaction.RollbackAsync(CancellationToken.None); } catch { /* ignore */ }
                _logger.LogToConsole(ex, $"Error in PatientRepo.DeletePatient (Id = {id})");
                return false;
            }
        }

        public async Task<List<PatientListDTO>?> GetAllPatients(int pageNumber = 1, int pageSize = 10, CancellationToken ct = default)
        {
            try
            {
                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1) pageSize = 10;

                return await _dbcontext.Patients
                    .AsNoTracking()
                    .OrderBy(p => p.PatientID)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new PatientListDTO
                    {
                        PatientID = p.PatientID,
                        FullName = (p.Person.FirstName + " " + p.Person.SecondName + " " + p.Person.ThirdName + " " + p.Person.LastName).Trim(),
                        BloodType = p.BloodType ?? string.Empty,
                        InsuranceCompanyName = p.InsuranceCompany != null
                            ? p.InsuranceCompany.CompanyName
                            : null,
                        InsurancePolicyNumber = p.InsurancePolicyNumber,
                        EmergencyContactPhone = p.EmergencyContactPhone ?? string.Empty
                    })
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PatientRepo.GetAllPatients");
                return null;
            }
        }

        public async Task<Patient?> GetPatientByPersonID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PatientRepo.GetPatientByPersonID (PersonID = {personID})");
                return null;
            }

            try
            {
                return await _dbcontext.Patients
                    .AsNoTracking()
                    .Include(p => p.Person)
                    .FirstOrDefaultAsync(p => p.PersonID == personID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientRepo.GetPatientByPersonID (PersonID = {personID})");
                return null;
            }
        }

        public async Task<Patient?> GetPatientByInsurancePolicyNumber(string policyNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(policyNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("PolicyNumber cannot be null or whitespace.", nameof(policyNumber)),
                    $"Invalid PolicyNumber in PatientRepo.GetPatientByInsurancePolicyNumber (PolicyNumber = '{policyNumber}')");
                return null;
            }

            try
            {
                string cleanPolicyNumber = policyNumber.Trim();
                return await _dbcontext.Patients
                    .AsNoTracking()
                    .Include(p => p.Person)
                    .FirstOrDefaultAsync(p => p.InsurancePolicyNumber == cleanPolicyNumber, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientRepo.GetPatientByInsurancePolicyNumber (PolicyNumber = '{policyNumber}')");
                return null;
            }
        }

        public async Task<bool> IsPatientExistsByPersonID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PatientRepo.IsPatientExistsByPersonID (PersonID = {personID})");
                return false;
            }

            try
            {
                return await _dbcontext.Patients
                    .AnyAsync(p => p.PersonID == personID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientRepo.IsPatientExistsByPersonID (PersonID = {personID})");
                return false;
            }
        }

        public async Task<bool> IsPatientExistsByInsurancePolicyNumber(string policyNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(policyNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("PolicyNumber cannot be null or whitespace.", nameof(policyNumber)),
                    $"Invalid PolicyNumber in PatientRepo.IsPatientExistsByInsurancePolicyNumber (PolicyNumber = '{policyNumber}')");
                return false;
            }

            try
            {
                string cleanPolicyNumber = policyNumber.Trim();
                return await _dbcontext.Patients
                    .AnyAsync(p => p.InsurancePolicyNumber == cleanPolicyNumber, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientRepo.IsPatientExistsByInsurancePolicyNumber (PolicyNumber = '{policyNumber}')");
                return false;
            }
        }
    }
}