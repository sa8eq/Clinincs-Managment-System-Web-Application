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

            if (string.IsNullOrWhiteSpace(patient.BloodType))
            {
                _logger.LogToConsole(
                    new ArgumentException("BloodType is required.", nameof(patient.BloodType)),
                    "BloodType is null or whitespace in PatientServices.AddNewPatient");
                return -1;
            }

            if (string.IsNullOrWhiteSpace(patient.EmergencyContactPhone))
            {
                _logger.LogToConsole(
                    new ArgumentException("EmergencyContactPhone is required.", nameof(patient.EmergencyContactPhone)),
                    "EmergencyContactPhone is null or whitespace in PatientServices.AddNewPatient");
                return -1;
            }

            try
            {
                bool isPersonAlreadyPatient = await IsPatientExistsByPersonID(patient.PersonID, ct);
                if (isPersonAlreadyPatient)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"PersonID {patient.PersonID} is already registered as a patient."),
                        $"Duplicate PersonID in PatientServices.AddNewPatient (PersonID = {patient.PersonID})");
                    return -1;
                }

                if (!string.IsNullOrWhiteSpace(patient.InsurancePolicyNumber))
                {
                    patient.InsurancePolicyNumber = patient.InsurancePolicyNumber.Trim();
                    bool isPolicyExists = await IsPatientExistsByInsurancePolicyNumber(patient.InsurancePolicyNumber, ct);
                    if (isPolicyExists)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"InsurancePolicyNumber '{patient.InsurancePolicyNumber}' is already in use."),
                            $"Duplicate PolicyNumber in PatientServices.AddNewPatient (PolicyNumber = '{patient.InsurancePolicyNumber}')");
                        return -1;
                    }
                }
                else
                {
                    patient.InsurancePolicyNumber = null;
                }

                patient.BloodType = patient.BloodType.Trim();
                patient.EmergencyContactPhone = patient.EmergencyContactPhone.Trim();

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

            if (string.IsNullOrWhiteSpace(patient.BloodType))
            {
                _logger.LogToConsole(
                    new ArgumentException("BloodType is required.", nameof(patient.BloodType)),
                    $"BloodType is null or whitespace in PatientServices.UpdatePatient (PatientID = {patient.PatientID})");
                return false;
            }

            if (string.IsNullOrWhiteSpace(patient.EmergencyContactPhone))
            {
                _logger.LogToConsole(
                    new ArgumentException("EmergencyContactPhone is required.", nameof(patient.EmergencyContactPhone)),
                    $"EmergencyContactPhone is null or whitespace in PatientServices.UpdatePatient (PatientID = {patient.PatientID})");
                return false;
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(patient.InsurancePolicyNumber))
                {
                    patient.InsurancePolicyNumber = patient.InsurancePolicyNumber.Trim();
                    var existingByPolicy = await GetPatientByInsurancePolicyNumber(patient.InsurancePolicyNumber, ct);
                    if (existingByPolicy != null && existingByPolicy.PatientID != patient.PatientID)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"InsurancePolicyNumber '{patient.InsurancePolicyNumber}' belongs to another patient."),
                            $"Duplicate PolicyNumber in PatientServices.UpdatePatient (PatientID = {patient.PatientID})");
                        return false;
                    }
                }
                else
                {
                    patient.InsurancePolicyNumber = null;
                }

                patient.BloodType = patient.BloodType.Trim();
                patient.EmergencyContactPhone = patient.EmergencyContactPhone.Trim();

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
    }
}