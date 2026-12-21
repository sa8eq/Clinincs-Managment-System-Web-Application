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

        public async Task<int> AddNewPatient(Patient patient, CancellationToken ct = default)
        {
            if (patient == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(patient)),
                    "Patient object is null in PatientRepo.AddNewPatient");
                return -1;
            }

            if (patient.PersonID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(patient.PersonID), patient.PersonID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PatientRepo.AddNewPatient (PersonID = {patient.PersonID})");
                return -1;
            }

            if (string.IsNullOrWhiteSpace(patient.BloodType) || string.IsNullOrWhiteSpace(patient.EmergencyContactPhone))
            {
                _logger.LogToConsole(
                    new ArgumentException("BloodType and EmergencyContactPhone are required."),
                    $"Missing required patient fields in PatientRepo.AddNewPatient (PersonID = {patient.PersonID})");
                return -1;
            }

            try
            {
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

                return patient.PatientID > 0 ? patient.PatientID : -1;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PatientRepo.AddNewPatient");
                return -1;
            }
        }

        public async Task<bool> UpdatePatient(Patient patient, CancellationToken ct = default)
        {
            if (patient == null || patient.PatientID <= 0)
            {
                _logger.LogToConsole(
                    patient == null
                        ? new ArgumentNullException(nameof(patient))
                        : new ArgumentOutOfRangeException(nameof(patient.PatientID), patient.PatientID, "PatientID must be greater than zero."),
                    $"Invalid Patient data in PatientRepo.UpdatePatient (PatientID = {patient?.PatientID})");
                return false;
            }

            if (string.IsNullOrWhiteSpace(patient.BloodType) || string.IsNullOrWhiteSpace(patient.EmergencyContactPhone))
            {
                _logger.LogToConsole(
                    new ArgumentException("BloodType and EmergencyContactPhone are required."),
                    $"Missing required patient fields in PatientRepo.UpdatePatient (PatientID = {patient.PatientID})");
                return false;
            }

            try
            {
                var pat = await _dbcontext.Patients
                    .FirstOrDefaultAsync(p => p.PatientID == patient.PatientID, ct);

                if (pat == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Patient with ID {patient.PatientID} was not found."),
                        $"Patient not found in PatientRepo.UpdatePatient (PatientID = {patient.PatientID})");
                    return false;
                }

                pat.BloodType = patient.BloodType.Trim();
                pat.EmergencyContactPhone = patient.EmergencyContactPhone.Trim();
                pat.InsurancePolicyNumber = string.IsNullOrWhiteSpace(patient.InsurancePolicyNumber)
                    ? null
                    : patient.InsurancePolicyNumber.Trim();
                pat.InsuranceCompanyID = patient.InsuranceCompanyID.HasValue && patient.InsuranceCompanyID.Value > 0
                    ? patient.InsuranceCompanyID
                    : null;

                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientRepo.UpdatePatient (PatientID = {patient?.PatientID})");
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

            try
            {
                return await _dbcontext.Patients
                    .Where(p => p.PatientID == id)
                    .ExecuteDeleteAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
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