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

        public async Task<ServiceResult<Patient>> GetPatientByID(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(id), id, "Id must be greater than zero."),
                    $"Invalid Id in PatientServices.GetPatientByID (Id = {id})");
                return ServiceResult<Patient>.Failure("Patient ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                Patient? patient = await _repo.GetPatientByID(id, ct);
                if (patient == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Patient with ID {id} was not found"),
                        $"PatientServices.GetPatientByID: Id = {id} not found");
                    return ServiceResult<Patient>.Failure($"Patient with ID {id} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Patient>.Success(patient);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.GetPatientByID (Id = {id})");
                return ServiceResult<Patient>.Failure("An unexpected error occurred while retrieving the patient.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<int>> AddNewPatient(Patient patient, CancellationToken ct = default)
        {
            if (patient == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(patient)),
                    "Patient object is null in PatientServices.AddNewPatient");
                return ServiceResult<int>.Failure("Patient data is required.", enServiceErrorType.Validation);
            }

            if (patient.PersonID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(patient.PersonID), patient.PersonID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PatientServices.AddNewPatient (PersonID = {patient.PersonID})");
                return ServiceResult<int>.Failure("Person ID must be greater than zero.", enServiceErrorType.Validation);
            }

            if (!ValidatePatientFields(patient, "AddNewPatient", out string validationError))
            {
                return ServiceResult<int>.Failure(validationError, enServiceErrorType.Validation);
            }

            try
            {
                string bloodType = patient.BloodType.Trim();
                string emergencyPhone = patient.EmergencyContactPhone.Trim();
                string? policyNumber = string.IsNullOrWhiteSpace(patient.InsurancePolicyNumber)
                    ? null
                    : patient.InsurancePolicyNumber.Trim();

                var personExistsCheck = await IsPatientExistsByPersonID(patient.PersonID, ct);
                if (!personExistsCheck.IsSuccess)
                    return ServiceResult<int>.Failure(personExistsCheck.ErrorMessage, personExistsCheck.ErrorType);
                if (personExistsCheck.Data)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"PersonID {patient.PersonID} is already registered as a patient."),
                        $"Duplicate PersonID in PatientServices.AddNewPatient (PersonID = {patient.PersonID})");
                    return ServiceResult<int>.Failure($"Person with ID {patient.PersonID} is already registered as a patient.", enServiceErrorType.Conflict);
                }

                if (policyNumber != null)
                {
                    var policyExistsCheck = await IsPatientExistsByInsurancePolicyNumber(policyNumber, ct);
                    if (!policyExistsCheck.IsSuccess)
                        return ServiceResult<int>.Failure(policyExistsCheck.ErrorMessage, policyExistsCheck.ErrorType);
                    if (policyExistsCheck.Data)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"InsurancePolicyNumber '{policyNumber}' is already in use."),
                            $"Duplicate PolicyNumber in PatientServices.AddNewPatient (PolicyNumber = '{policyNumber}')");
                        return ServiceResult<int>.Failure($"Insurance policy number '{policyNumber}' is already in use.", enServiceErrorType.Conflict);
                    }
                }

                patient.BloodType = bloodType;
                patient.EmergencyContactPhone = emergencyPhone;
                patient.InsurancePolicyNumber = policyNumber;

                int newId = await _repo.AddNewPatient(patient, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewPatient"),
                        $"Failed to insert patient in PatientServices.AddNewPatient (PersonID = {patient.PersonID})");
                    return ServiceResult<int>.Failure("Failed to add the patient.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<int>.Success(newId);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PatientServices.AddNewPatient");
                return ServiceResult<int>.Failure("An unexpected error occurred while adding the patient.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> UpdatePatient(Patient patient, CancellationToken ct = default)
        {
            if (patient == null || patient.PatientID <= 0)
            {
                _logger.LogToConsole(
                    patient == null
                        ? new ArgumentNullException(nameof(patient))
                        : new ArgumentOutOfRangeException(nameof(patient.PatientID), patient.PatientID, "PatientID must be greater than zero."),
                    $"Invalid Patient data in PatientServices.UpdatePatient (PatientID = {patient?.PatientID})");
                return ServiceResult.Failure("Valid patient ID is required for update.", enServiceErrorType.Validation);
            }

            if (patient.PersonID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(patient.PersonID), patient.PersonID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PatientServices.UpdatePatient (PatientID = {patient.PatientID}, PersonID = {patient.PersonID})");
                return ServiceResult.Failure("Person ID must be greater than zero.", enServiceErrorType.Validation);
            }

            if (!ValidatePatientFields(patient, "UpdatePatient", out string validationError))
            {
                return ServiceResult.Failure(validationError, enServiceErrorType.Validation);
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
                    var existingByPolicyResult = await GetPatientByInsurancePolicyNumber(policyNumber, ct);
                    if (!existingByPolicyResult.IsSuccess && existingByPolicyResult.ErrorType != enServiceErrorType.NotFound)
                    {
                        return ServiceResult.Failure(existingByPolicyResult.ErrorMessage, existingByPolicyResult.ErrorType);
                    }

                    if (existingByPolicyResult.IsSuccess &&
                        existingByPolicyResult.Data != null &&
                        existingByPolicyResult.Data.PatientID != patient.PatientID)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"InsurancePolicyNumber '{policyNumber}' belongs to another patient."),
                            $"Duplicate PolicyNumber in PatientServices.UpdatePatient (PatientID = {patient.PatientID})");
                        return ServiceResult.Failure($"Insurance policy number '{policyNumber}' belongs to another patient.", enServiceErrorType.Conflict);
                    }
                }

                patient.BloodType = bloodType;
                patient.EmergencyContactPhone = emergencyPhone;
                patient.InsurancePolicyNumber = policyNumber;

                bool updated = await _repo.UpdatePatient(patient, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Patient with ID {patient.PatientID} was not found or could not be updated"),
                        $"PatientServices.UpdatePatient: Repository returned false for PatientID = {patient.PatientID}");
                    return ServiceResult.Failure($"Patient with ID {patient.PatientID} was not found or could not be updated.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.UpdatePatient (PatientID = {patient.PatientID})");
                return ServiceResult.Failure("An unexpected error occurred while updating the patient.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeletePatient(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(id), id, "Id must be greater than zero."),
                    $"Invalid Id in PatientServices.DeletePatient (Id = {id})");
                return ServiceResult.Failure("Patient ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                bool deleted = await _repo.DeletePatient(id, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Patient with ID {id} was not found or could not be deleted"),
                        $"PatientServices.DeletePatient: Repository returned false for Id = {id}");
                    return ServiceResult.Failure($"Patient with ID {id} was not found or could not be deleted.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.DeletePatient (Id = {id})");
                return ServiceResult.Failure("An unexpected error occurred while deleting the patient.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<PatientListDTO>>> GetAllPatients(int pageNumber = 1, int pageSize = 10, CancellationToken ct = default)
        {
            try
            {
                if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                {
                    return ServiceResult<List<PatientListDTO>>.Failure(
                        "Invalid pagination parameters.",
                        enServiceErrorType.Validation);
                }

                List<PatientListDTO>? patients = await _repo.GetAllPatients(pageNumber, pageSize, ct);

                if (patients == null)
                {
                    return ServiceResult<List<PatientListDTO>>.Failure(
                        "Failed to retrieve patients.",
                        enServiceErrorType.Unexpected);
                }

                return ServiceResult<List<PatientListDTO>>.Success(patients);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in PatientServices.GetAllPatients");
                return ServiceResult<List<PatientListDTO>>.Failure(
                    "An unexpected error occurred while retrieving patients.",
                    enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<Patient>> GetPatientByPersonID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PatientServices.GetPatientByPersonID (PersonID = {personID})");
                return ServiceResult<Patient>.Failure("Person ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                Patient? patient = await _repo.GetPatientByPersonID(personID, ct);
                if (patient == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Patient for PersonID {personID} was not found"),
                        $"PatientServices.GetPatientByPersonID: PersonID = {personID} not found");
                    return ServiceResult<Patient>.Failure($"Patient for person ID {personID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Patient>.Success(patient);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.GetPatientByPersonID (PersonID = {personID})");
                return ServiceResult<Patient>.Failure("An unexpected error occurred while retrieving the patient.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<Patient>> GetPatientByInsurancePolicyNumber(string policyNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(policyNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("PolicyNumber cannot be null or whitespace.", nameof(policyNumber)),
                    $"Invalid PolicyNumber in PatientServices.GetPatientByInsurancePolicyNumber (PolicyNumber = '{policyNumber}')");
                return ServiceResult<Patient>.Failure("Insurance policy number is required.", enServiceErrorType.Validation);
            }

            try
            {
                string cleanPolicy = policyNumber.Trim();
                Patient? patient = await _repo.GetPatientByInsurancePolicyNumber(cleanPolicy, ct);
                if (patient == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Patient with InsurancePolicyNumber '{cleanPolicy}' was not found"),
                        $"PatientServices.GetPatientByInsurancePolicyNumber: PolicyNumber = '{cleanPolicy}' not found");
                    return ServiceResult<Patient>.Failure($"Patient with insurance policy number '{cleanPolicy}' was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Patient>.Success(patient);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.GetPatientByInsurancePolicyNumber (PolicyNumber = '{policyNumber}')");
                return ServiceResult<Patient>.Failure("An unexpected error occurred while retrieving the patient.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<bool>> IsPatientExistsByPersonID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PatientServices.IsPatientExistsByPersonID (PersonID = {personID})");
                return ServiceResult<bool>.Failure("Person ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                bool exists = await _repo.IsPatientExistsByPersonID(personID, ct);
                return ServiceResult<bool>.Success(exists);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.IsPatientExistsByPersonID (PersonID = {personID})");
                return ServiceResult<bool>.Failure("An unexpected error occurred while checking patient existence by person ID.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<bool>> IsPatientExistsByInsurancePolicyNumber(string policyNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(policyNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("PolicyNumber cannot be null or whitespace.", nameof(policyNumber)),
                    $"Invalid PolicyNumber in PatientServices.IsPatientExistsByInsurancePolicyNumber (PolicyNumber = '{policyNumber}')");
                return ServiceResult<bool>.Failure("Insurance policy number is required.", enServiceErrorType.Validation);
            }

            try
            {
                string cleanPolicy = policyNumber.Trim();
                bool exists = await _repo.IsPatientExistsByInsurancePolicyNumber(cleanPolicy, ct);
                return ServiceResult<bool>.Success(exists);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in PatientServices.IsPatientExistsByInsurancePolicyNumber (PolicyNumber = '{policyNumber}')");
                return ServiceResult<bool>.Failure("An unexpected error occurred while checking insurance policy number existence.", enServiceErrorType.Unexpected);
            }
        }

        private bool ValidatePatientFields(Patient patient, string methodName, out string errorMessage)
        {
            errorMessage = string.Empty;

            string bloodType = patient.BloodType?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(bloodType) || bloodType.Length > 5)
            {
                errorMessage = "Blood type is required and must be 5 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("BloodType is required and must be 5 characters or fewer.", nameof(patient.BloodType)),
                    $"Invalid BloodType in PatientServices.{methodName} (BloodType = '{patient.BloodType}')");
                return false;
            }

            string emergencyPhone = patient.EmergencyContactPhone?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(emergencyPhone) || emergencyPhone.Length > 20)
            {
                errorMessage = "Emergency contact phone is required and must be 20 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("EmergencyContactPhone is required and must be 20 characters or fewer.", nameof(patient.EmergencyContactPhone)),
                    $"Invalid EmergencyContactPhone in PatientServices.{methodName} (EmergencyContactPhone = '{patient.EmergencyContactPhone}')");
                return false;
            }

            if (patient.InsuranceCompanyID.HasValue && patient.InsuranceCompanyID.Value <= 0)
            {
                errorMessage = "Insurance company ID must be greater than zero when provided.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(patient.InsuranceCompanyID), patient.InsuranceCompanyID, "InsuranceCompanyID must be greater than zero when provided."),
                    $"Invalid InsuranceCompanyID in PatientServices.{methodName} (InsuranceCompanyID = {patient.InsuranceCompanyID})");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(patient.InsurancePolicyNumber) && patient.InsurancePolicyNumber.Trim().Length > 50)
            {
                errorMessage = "Insurance policy number must be 50 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("InsurancePolicyNumber must be 50 characters or fewer.", nameof(patient.InsurancePolicyNumber)),
                    $"InsurancePolicyNumber length exceeded in PatientServices.{methodName} (PolicyNumber = '{patient.InsurancePolicyNumber}')");
                return false;
            }

            return true;
        }
    }
}