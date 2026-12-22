using CMSData.Repos.Patients;
using CMSData.Repos.Persons;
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
        private readonly PersonRepo _personRepo;

        public PatientServices(PatientRepo repo, PersonRepo personrepo,clsConsoleLogger logger)
        {
            _repo = repo;
            _personRepo = personrepo;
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
        public async Task<ServiceResult<int>> AddNewPatient(Patient patient, Person person, CancellationToken ct = default)
        {
            if (patient == null || person == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(person == null ? nameof(person) : nameof(patient)),
                    "Patient or person object is null in PatientServices.AddNewPatient");
                return ServiceResult<int>.Failure("Patient or person data is required.", enServiceErrorType.Validation);
            }

            if (!ValidatePatientFields(patient, "AddNewPatient", out string patientValidationError))
            {
                return ServiceResult<int>.Failure(patientValidationError, enServiceErrorType.Validation);
            }

            if (!ValidatePersonFields(person, "AddNewPatient", out string personValidationError))
            {
                return ServiceResult<int>.Failure(personValidationError, enServiceErrorType.Validation);
            }

            try
            {
                string firstName = person.FirstName.Trim();
                string? secondName = string.IsNullOrWhiteSpace(person.SecondName) ? null : person.SecondName.Trim();
                string? thirdName = string.IsNullOrWhiteSpace(person.ThirdName) ? null : person.ThirdName.Trim();
                string lastName = person.LastName.Trim();
                string phone = person.Phone.Trim();
                string email = person.Email.Trim();
                string address = person.Address.Trim();

                string bloodType = patient.BloodType.Trim();
                string emergencyPhone = patient.EmergencyContactPhone.Trim();
                string? policyNumber = string.IsNullOrWhiteSpace(patient.InsurancePolicyNumber)
                    ? null
                    : patient.InsurancePolicyNumber.Trim();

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

                person.PersonID = 0;
                person.FirstName = firstName;
                person.SecondName = secondName;
                person.ThirdName = thirdName;
                person.LastName = lastName;
                person.Phone = phone;
                person.Email = email;
                person.Address = address;

                patient.PatientID = 0;
                patient.PersonID = 0;
                patient.BloodType = bloodType;
                patient.EmergencyContactPhone = emergencyPhone;
                patient.InsuranceCompanyID = patient.InsuranceCompanyID is > 0 ? patient.InsuranceCompanyID : null;
                patient.InsurancePolicyNumber = policyNumber;

                bool emailExists = await _personRepo.IsPersonExistsByEmail(email, ct); 
                if (emailExists)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Email '{email}' is already in use."),
                        $"Duplicate Email in PatientServices.AddNewPatient (Email = '{email}')");
                    return ServiceResult<int>.Failure($"Email '{email}' is already in use.", enServiceErrorType.Conflict);
                }

                bool phoneExists = await _personRepo.IsPersonExistsByPhone(phone, ct);
                if (phoneExists)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Phone '{phone}' is already in use."),
                        $"Duplicate Phone in PatientServices.AddNewPatient (Phone = '{phone}')");
                    return ServiceResult<int>.Failure($"Phone '{phone}' is already in use.", enServiceErrorType.Conflict);
                }

                int newId = await _repo.AddNewPatient(patient, person, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewPatient"),
                        $"Failed to insert patient in PatientServices.AddNewPatient (Email = '{person.Email}', BloodType = '{patient.BloodType}')");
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
        public async Task<ServiceResult> UpdatePatient(Patient patient, Person person, CancellationToken ct = default)
        {
            if (patient == null || person == null || patient.PatientID <= 0 || person.PersonID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid Patient or Person data for update."),
                    $"Invalid input in PatientServices.UpdatePatient (PatientID = {patient?.PatientID}, PersonID = {person?.PersonID})");
                return ServiceResult.Failure("Valid patient and person IDs are required for update.", enServiceErrorType.Validation);
            }

            if (patient.PersonID != person.PersonID)
            {
                _logger.LogToConsole(
                    new ArgumentException("Patient PersonID does not match Person ID."),
                    $"PersonID mismatch in PatientServices.UpdatePatient (Patient.PersonID = {patient.PersonID}, Person.PersonID = {person.PersonID})");
                return ServiceResult.Failure("Patient PersonID does not match Person ID.", enServiceErrorType.Validation);
            }

            if (!ValidatePatientFields(patient, "UpdatePatient", out string patientValidationError))
            {
                return ServiceResult.Failure(patientValidationError, enServiceErrorType.Validation);
            }

            if (!ValidatePersonUpdateFields(person, "UpdatePatient", out string personValidationError))
            {
                return ServiceResult.Failure(personValidationError, enServiceErrorType.Validation);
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

                person.FirstName = person.FirstName.Trim();
                person.SecondName = string.IsNullOrWhiteSpace(person.SecondName) ? null : person.SecondName.Trim();
                person.ThirdName = string.IsNullOrWhiteSpace(person.ThirdName) ? null : person.ThirdName.Trim();
                person.LastName = person.LastName.Trim();
                person.Phone = person.Phone.Trim();
                person.Email = person.Email.Trim();
                person.Address = person.Address.Trim();

                patient.PersonID = person.PersonID;
                patient.BloodType = bloodType;
                patient.EmergencyContactPhone = emergencyPhone;
                patient.InsurancePolicyNumber = policyNumber;
                patient.InsuranceCompanyID = patient.InsuranceCompanyID is > 0 ? patient.InsuranceCompanyID : null;

                // داخل try في UpdatePatient بعد عمل Trim لـ phone و email:
                var personByEmail = await _personRepo.GetPersonByEmail(person.Email, ct); // أو IsEmailUsedByOtherPersonAsync
                if (personByEmail != null && personByEmail.PersonID != person.PersonID)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Email '{person.Email}' belongs to another person."),
                        $"Duplicate Email in PatientServices.UpdatePatient (PatientID = {patient.PatientID}, PersonID = {person.PersonID})");
                    return ServiceResult.Failure($"Email '{person.Email}' belongs to another person.", enServiceErrorType.Conflict);
                }

                var personByPhone = await _personRepo.GetPersonByPhone(person.Phone, ct);
                if (personByPhone != null && personByPhone.PersonID != person.PersonID)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Phone '{person.Phone}' belongs to another person."),
                        $"Duplicate Phone in PatientServices.UpdatePatient (PatientID = {patient.PatientID}, PersonID = {person.PersonID})");
                    return ServiceResult.Failure($"Phone '{person.Phone}' belongs to another person.", enServiceErrorType.Conflict);
                }

                bool updated = await _repo.UpdatePatient(patient, person, ct);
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
        private bool ValidatePersonFields(Person person, string methodName, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (person == null)
            {
                errorMessage = "Person data is required.";
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(person)),
                    $"Person is null in PatientServices.{methodName}");
                return false;
            }

            string firstName = person.FirstName?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(firstName) || firstName.Length > 50)
            {
                errorMessage = "First name is required and must be 50 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("FirstName is required and must be 50 characters or fewer.", nameof(person.FirstName)),
                    $"Invalid FirstName in PatientServices.{methodName} (FirstName = '{person.FirstName}')");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(person.SecondName) && person.SecondName.Trim().Length > 50)
            {
                errorMessage = "Second name must be 50 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("SecondName must be 50 characters or fewer.", nameof(person.SecondName)),
                    $"Invalid SecondName in PatientServices.{methodName} (SecondName = '{person.SecondName}')");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(person.ThirdName) && person.ThirdName.Trim().Length > 50)
            {
                errorMessage = "Third name must be 50 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("ThirdName must be 50 characters or fewer.", nameof(person.ThirdName)),
                    $"Invalid ThirdName in PatientServices.{methodName} (ThirdName = '{person.ThirdName}')");
                return false;
            }

            string lastName = person.LastName?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(lastName) || lastName.Length > 50)
            {
                errorMessage = "Last name is required and must be 50 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("LastName is required and must be 50 characters or fewer.", nameof(person.LastName)),
                    $"Invalid LastName in PatientServices.{methodName} (LastName = '{person.LastName}')");
                return false;
            }

            // في SQL الجدول يحدد Gender كـ tinyint (NOT NULL)
            if (person.Gender != 0 && person.Gender != 1)
            {
                errorMessage = "Gender is required.";
                _logger.LogToConsole(
                    new ArgumentException("Gender is required.", nameof(person.Gender)),
                    $"Invalid Gender in PatientServices.{methodName} (Gender = '{person.Gender}')");
                return false;
            }

            if (person.DateOfBirth == default || person.DateOfBirth > DateTime.Today)
            {
                errorMessage = "Date of birth is required and cannot be in the future.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(person.DateOfBirth), person.DateOfBirth, "Invalid DateOfBirth."),
                    $"Invalid DateOfBirth in PatientServices.{methodName} (DateOfBirth = '{person.DateOfBirth}')");
                return false;
            }

            string phone = person.Phone?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(phone) || phone.Length > 20)
            {
                errorMessage = "Phone is required and must be 20 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("Phone is required and must be 20 characters or fewer.", nameof(person.Phone)),
                    $"Invalid Phone in PatientServices.{methodName} (Phone = '{person.Phone}')");
                return false;
            }

            string email = person.Email?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(email) || email.Length > 100)
            {
                errorMessage = "Email is required and must be 100 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("Email is required and must be 100 characters or fewer.", nameof(person.Email)),
                    $"Invalid Email in PatientServices.{methodName} (Email = '{person.Email}')");
                return false;
            }

            string address = person.Address?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(address) || address.Length > 250)
            {
                errorMessage = "Address is required and must be 250 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("Address is required and must be 250 characters or fewer.", nameof(person.Address)),
                    $"Invalid Address in PatientServices.{methodName} (Address = '{person.Address}')");
                return false;
            }

            return true;
        }
        private bool ValidatePersonUpdateFields(Person person, string methodName, out string errorMessage)
        {
            errorMessage = string.Empty;

            string firstName = person.FirstName?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(firstName) || firstName.Length > 50)
            {
                errorMessage = "First name is required and must be 50 characters or fewer.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(person.SecondName) && person.SecondName.Trim().Length > 50)
            {
                errorMessage = "Second name must be 50 characters or fewer.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(person.ThirdName) && person.ThirdName.Trim().Length > 50)
            {
                errorMessage = "Third name must be 50 characters or fewer.";
                return false;
            }

            string lastName = person.LastName?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(lastName) || lastName.Length > 50)
            {
                errorMessage = "Last name is required and must be 50 characters or fewer.";
                return false;
            }

            string phone = person.Phone?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(phone) || phone.Length > 20)
            {
                errorMessage = "Phone is required and must be 20 characters or fewer.";
                return false;
            }

            string email = person.Email?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(email) || email.Length > 100)
            {
                errorMessage = "Email is required and must be 100 characters or fewer.";
                return false;
            }

            string address = person.Address?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(address) || address.Length > 250)
            {
                errorMessage = "Address is required and must be 250 characters or fewer.";
                return false;
            }

            return true;
        }
    }
}