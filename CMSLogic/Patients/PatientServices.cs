using CMSData.Repos.Patients;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.Patients
{
    public class PatientServices
    {
        private readonly PatientRepo _repo;
        private readonly clsConsoleLogger _logger;

        public PatientServices(PatientRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<Patient?> GetPatientByID(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(id), id, "Id must be greater than zero."),
                    $"Invalid Id in PatientServices.GetPatientByID (Id = {id})");
                return null;
            }

            try
            {
                return await _repo.GetPatientByID(id, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.GetPatientByID (Id = {id})");
                return null;
            }
        }

        public async Task<int> AddNewPatient(Patient patient, CancellationToken ct = default)
        {
            if (patient == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(patient)),
                    "Patient object is null in PatientServices.AddNewPatient");
                return -1;
            }

            if (patient.PersonID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(patient.PersonID), patient.PersonID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PatientServices.AddNewPatient (PersonID = {patient.PersonID})");
                return -1;
            }

            if (!ValidatePatientFields(patient, "AddNewPatient"))
            {
                return -1;
            }

            try
            {
                string bloodType = patient.BloodType.Trim();
                string emergencyPhone = patient.EmergencyContactPhone.Trim();
                string? policyNumber = string.IsNullOrWhiteSpace(patient.InsurancePolicyNumber)
                    ? null
                    : patient.InsurancePolicyNumber.Trim();

                bool isPersonAlreadyPatient = await IsPatientExistsByPersonID(patient.PersonID, ct);
                if (isPersonAlreadyPatient)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"PersonID {patient.PersonID} is already registered as a patient."),
                        $"Duplicate PersonID in PatientServices.AddNewPatient (PersonID = {patient.PersonID})");
                    return -1;
                }

                if (policyNumber != null)
                {
                    bool isPolicyExists = await IsPatientExistsByInsurancePolicyNumber(policyNumber, ct);
                    if (isPolicyExists)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"InsurancePolicyNumber '{policyNumber}' is already in use."),
                            $"Duplicate PolicyNumber in PatientServices.AddNewPatient (PolicyNumber = '{policyNumber}')");
                        return -1;
                    }
                }

                patient.BloodType = bloodType;
                patient.EmergencyContactPhone = emergencyPhone;
                patient.InsurancePolicyNumber = policyNumber;

                return await _repo.AddNewPatient(patient, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PatientServices.AddNewPatient");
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
                    $"Invalid Patient data in PatientServices.UpdatePatient (PatientID = {patient?.PatientID})");
                return false;
            }

            if (patient.PersonID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(patient.PersonID), patient.PersonID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PatientServices.UpdatePatient (PatientID = {patient.PatientID}, PersonID = {patient.PersonID})");
                return false;
            }

            if (!ValidatePatientFields(patient, "UpdatePatient"))
            {
                return false;
            }

            try
            {
                string bloodType = patient.BloodType.Trim();
                string emergencyPhone = patient.EmergencyContactPhone.Trim();
                string? policyNumber = string.IsNullOrWhiteSpace(patient.InsurancePolicyNumber)
                    ? null
                    : patient.InsurancePolicyNumber.Trim();

                if (policyNumber != null)
                {
                    var existingByPolicy = await GetPatientByInsurancePolicyNumber(policyNumber, ct);
                    if (existingByPolicy != null && existingByPolicy.PatientID != patient.PatientID)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"InsurancePolicyNumber '{policyNumber}' belongs to another patient."),
                            $"Duplicate PolicyNumber in PatientServices.UpdatePatient (PatientID = {patient.PatientID})");
                        return false;
                    }
                }

                patient.BloodType = bloodType;
                patient.EmergencyContactPhone = emergencyPhone;
                patient.InsurancePolicyNumber = policyNumber;

                return await _repo.UpdatePatient(patient, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.UpdatePatient (PatientID = {patient.PatientID})");
                return false;
            }
        }

        public async Task<bool> DeletePatient(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(id), id, "Id must be greater than zero."),
                    $"Invalid Id in PatientServices.DeletePatient (Id = {id})");
                return false;
            }

            try
            {
                return await _repo.DeletePatient(id, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.DeletePatient (Id = {id})");
                return false;
            }
        }

        public async Task<List<PatientListDTO>?> GetAllPatients(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllPatients(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PatientServices.GetAllPatients");
                return null;
            }
        }

        public async Task<Patient?> GetPatientByPersonID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PatientServices.GetPatientByPersonID (PersonID = {personID})");
                return null;
            }

            try
            {
                return await _repo.GetPatientByPersonID(personID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.GetPatientByPersonID (PersonID = {personID})");
                return null;
            }
        }

        public async Task<Patient?> GetPatientByInsurancePolicyNumber(string policyNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(policyNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("PolicyNumber cannot be null or whitespace.", nameof(policyNumber)),
                    $"Invalid PolicyNumber in PatientServices.GetPatientByInsurancePolicyNumber (PolicyNumber = '{policyNumber}')");
                return null;
            }

            try
            {
                return await _repo.GetPatientByInsurancePolicyNumber(policyNumber.Trim(), ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.GetPatientByInsurancePolicyNumber (PolicyNumber = '{policyNumber}')");
                return null;
            }
        }

        public async Task<bool> IsPatientExistsByPersonID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PatientServices.IsPatientExistsByPersonID (PersonID = {personID})");
                return false;
            }

            try
            {
                return await _repo.IsPatientExistsByPersonID(personID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.IsPatientExistsByPersonID (PersonID = {personID})");
                return false;
            }
        }

        public async Task<bool> IsPatientExistsByInsurancePolicyNumber(string policyNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(policyNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("PolicyNumber cannot be null or whitespace.", nameof(policyNumber)),
                    $"Invalid PolicyNumber in PatientServices.IsPatientExistsByInsurancePolicyNumber (PolicyNumber = '{policyNumber}')");
                return false;
            }

            try
            {
                return await _repo.IsPatientExistsByInsurancePolicyNumber(policyNumber.Trim(), ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.IsPatientExistsByInsurancePolicyNumber (PolicyNumber = '{policyNumber}')");
                return false;
            }
        }

        private bool ValidatePatientFields(Patient patient, string methodName)
        {
            string bloodType = patient.BloodType?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(bloodType) || bloodType.Length > 5)
            {
                _logger.LogToConsole(
                    new ArgumentException("BloodType is required and must be 5 characters or fewer.", nameof(patient.BloodType)),
                    $"Invalid BloodType in PatientServices.{methodName} (BloodType = '{patient.BloodType}')");
                return false;
            }

            string emergencyPhone = patient.EmergencyContactPhone?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(emergencyPhone) || emergencyPhone.Length > 20)
            {
                _logger.LogToConsole(
                    new ArgumentException("EmergencyContactPhone is required and must be 20 characters or fewer.", nameof(patient.EmergencyContactPhone)),
                    $"Invalid EmergencyContactPhone in PatientServices.{methodName} (EmergencyContactPhone = '{patient.EmergencyContactPhone}')");
                return false;
            }

            if (patient.InsuranceCompanyID.HasValue && patient.InsuranceCompanyID.Value <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(patient.InsuranceCompanyID), patient.InsuranceCompanyID, "InsuranceCompanyID must be greater than zero when provided."),
                    $"Invalid InsuranceCompanyID in PatientServices.{methodName} (InsuranceCompanyID = {patient.InsuranceCompanyID})");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(patient.InsurancePolicyNumber) && patient.InsurancePolicyNumber.Trim().Length > 50)
            {
                _logger.LogToConsole(
                    new ArgumentException("InsurancePolicyNumber must be 50 characters or fewer.", nameof(patient.InsurancePolicyNumber)),
                    $"InsurancePolicyNumber length exceeded in PatientServices.{methodName} (PolicyNumber = '{patient.InsurancePolicyNumber}')");
                return false;
            }

            return true;
        }
    }
}
