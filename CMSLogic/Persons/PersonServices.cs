using CMSData.Repos.Persons;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.Persons
{
    public class PersonServices
    {
        private readonly PersonRepo _repo;
        private readonly clsConsoleLogger _logger;

        public PersonServices(PersonRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<ServiceResult<Person>> GetPersonByID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PersonServices.GetPersonByID (PersonID = {personID})");
                return ServiceResult<Person>.Failure("Person ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                Person? person = await _repo.GetPersonByID(personID, ct);
                if (person == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Person with ID {personID} was not found."),
                        $"PersonServices.GetPersonByID: PersonID = {personID} not found");
                    return ServiceResult<Person>.Failure($"Person with ID {personID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Person>.Success(person);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonService.GetPersonByID(PersonID = {personID}) Failed");
                return ServiceResult<Person>.Failure("An unexpected error occurred while retrieving the person.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<int>> AddNewPerson(Person person, CancellationToken ct = default)
        {
            if (!ValidatePerson(person, isUpdate: false, out string validationError))
            {
                return ServiceResult<int>.Failure(validationError, enServiceErrorType.Validation);
            }

            try
            {
                NormalizePerson(person!);

                var emailCheck = await IsPersonExistsByEmail(person!.Email, ct);
                if (!emailCheck.IsSuccess)
                    return ServiceResult<int>.Failure(emailCheck.ErrorMessage, emailCheck.ErrorType);
                if (emailCheck.Data)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Email '{person.Email}' is already in use."),
                        $"Duplicate Email in PersonServices.AddNewPerson (Email = '{person.Email}')");
                    return ServiceResult<int>.Failure($"A person with email '{person.Email}' already exists.", enServiceErrorType.Conflict);
                }

                var phoneCheck = await IsPersonExistsByPhone(person.Phone, ct);
                if (!phoneCheck.IsSuccess)
                    return ServiceResult<int>.Failure(phoneCheck.ErrorMessage, phoneCheck.ErrorType);
                if (phoneCheck.Data)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Phone '{person.Phone}' is already in use."),
                        $"Duplicate Phone in PersonServices.AddNewPerson (Phone = '{person.Phone}')");
                    return ServiceResult<int>.Failure($"A person with phone '{person.Phone}' already exists.", enServiceErrorType.Conflict);
                }

                person.CreatedAt = DateTime.Now;
                int newId = await _repo.AddNewPerson(person, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewPerson"),
                        "PersonService.AddNewPerson Failed to insert person");
                    return ServiceResult<int>.Failure("Failed to add the person.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<int>.Success(newId);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "PersonService.AddNewPerson Failed");
                return ServiceResult<int>.Failure("An unexpected error occurred while adding the person.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> UpdatePerson(Person person, CancellationToken ct = default)
        {
            if (!ValidatePerson(person, isUpdate: true, out string validationError))
            {
                return ServiceResult.Failure(validationError, enServiceErrorType.Validation);
            }

            try
            {
                Person? existing = await _repo.GetPersonByID(person!.PersonID, ct);
                if (existing == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Person with ID {person.PersonID} was not found."),
                        $"Person not found in PersonServices.UpdatePerson (PersonID = {person.PersonID})");
                    return ServiceResult.Failure($"Person with ID {person.PersonID} was not found.", enServiceErrorType.NotFound);
                }

                NormalizePerson(person);

                if (!string.Equals(existing.Email, person.Email, StringComparison.OrdinalIgnoreCase))
                {
                    var emailCheck = await IsPersonExistsByEmail(person.Email, ct);
                    if (!emailCheck.IsSuccess)
                        return ServiceResult.Failure(emailCheck.ErrorMessage, emailCheck.ErrorType);
                    if (emailCheck.Data)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"Email '{person.Email}' is already used by another person."),
                            $"Duplicate Email in PersonServices.UpdatePerson (PersonID = {person.PersonID})");
                        return ServiceResult.Failure($"Email '{person.Email}' is already used by another person.", enServiceErrorType.Conflict);
                    }
                }

                if (!string.Equals(existing.Phone, person.Phone, StringComparison.OrdinalIgnoreCase))
                {
                    var phoneCheck = await IsPersonExistsByPhone(person.Phone, ct);
                    if (!phoneCheck.IsSuccess)
                        return ServiceResult.Failure(phoneCheck.ErrorMessage, phoneCheck.ErrorType);
                    if (phoneCheck.Data)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"Phone '{person.Phone}' is already used by another person."),
                            $"Duplicate Phone in PersonServices.UpdatePerson (PersonID = {person.PersonID})");
                        return ServiceResult.Failure($"Phone '{person.Phone}' is already used by another person.", enServiceErrorType.Conflict);
                    }
                }

                person.CreatedAt = existing.CreatedAt;
                bool updated = await _repo.UpdatePerson(person, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to update Person with ID {person.PersonID}"),
                        $"PersonService.UpdatePerson: Repository returned false for PersonID = {person.PersonID}");
                    return ServiceResult.Failure($"Failed to update person with ID {person.PersonID}.", enServiceErrorType.Unexpected);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonService.UpdatePerson(PersonID = {person?.PersonID}) Failed");
                return ServiceResult.Failure("An unexpected error occurred while updating the person.", enServiceErrorType.Unexpected);
            }
        }

        private bool ValidatePerson(Person? p, bool isUpdate, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (p == null)
            {
                errorMessage = "Person data is required.";
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(p)),
                    $"Person object is null in PersonServices.{(isUpdate ? "UpdatePerson" : "AddNewPerson")}");
                return false;
            }

            if (isUpdate && p.PersonID <= 0)
            {
                errorMessage = "Person ID must be greater than zero.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(p.PersonID), p.PersonID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PersonServices.UpdatePerson (PersonID = {p.PersonID})");
                return false;
            }

            string firstName = p.FirstName?.Trim() ?? string.Empty;
            string? secondName = string.IsNullOrWhiteSpace(p.SecondName) ? null : p.SecondName.Trim();
            string? thirdName = string.IsNullOrWhiteSpace(p.ThirdName) ? null : p.ThirdName.Trim();
            string lastName = p.LastName?.Trim() ?? string.Empty;
            string phone = p.Phone?.Trim() ?? string.Empty;
            string email = p.Email?.Trim() ?? string.Empty;
            string address = p.Address?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(firstName) || firstName.Length > 50 ||
                string.IsNullOrEmpty(lastName) || lastName.Length > 50)
            {
                errorMessage = "First name and last name are required and must be 50 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("FirstName and LastName are required and must be 50 characters or fewer."),
                    $"Invalid FirstName/LastName in PersonServices (PersonID = {p.PersonID})");
                return false;
            }

            if ((secondName != null && secondName.Length > 50) ||
                (thirdName != null && thirdName.Length > 50))
            {
                errorMessage = "Second name and third name must be 50 characters or fewer when provided.";
                _logger.LogToConsole(
                    new ArgumentException("SecondName and ThirdName must be 50 characters or fewer when provided."),
                    $"Invalid SecondName/ThirdName length in PersonServices (PersonID = {p.PersonID})");
                return false;
            }

            if (string.IsNullOrEmpty(phone) || phone.Length > 20)
            {
                errorMessage = "Phone number is required and must be 20 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("Phone is required and must be 20 characters or fewer.", nameof(p.Phone)),
                    $"Invalid Phone in PersonServices (PersonID = {p.PersonID})");
                return false;
            }

            if (string.IsNullOrEmpty(email) || email.Length > 100)
            {
                errorMessage = "Email is required and must be 100 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("Email is required and must be 100 characters or fewer.", nameof(p.Email)),
                    $"Invalid Email in PersonServices (PersonID = {p.PersonID})");
                return false;
            }

            if (string.IsNullOrEmpty(address) || address.Length > 250)
            {
                errorMessage = "Address is required and must be 250 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("Address is required and must be 250 characters or fewer.", nameof(p.Address)),
                    $"Invalid Address in PersonServices (PersonID = {p.PersonID})");
                return false;
            }

            if (p.Gender > 1)
            {
                errorMessage = "Gender must be 0 or 1.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(p.Gender), p.Gender, "Gender must be 0 or 1."),
                    $"Invalid Gender in PersonServices (Gender = {p.Gender})");
                return false;
            }

            if (p.DateOfBirth == default || p.DateOfBirth.Date >= DateTime.Today)
            {
                errorMessage = "Date of birth must be in the past.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(p.DateOfBirth), p.DateOfBirth, "DateOfBirth must be in the past."),
                    $"Invalid DateOfBirth in PersonServices (DateOfBirth = {p.DateOfBirth})");
                return false;
            }

            return true;
        }

        private static void NormalizePerson(Person p)
        {
            p.FirstName = p.FirstName.Trim();
            p.SecondName = string.IsNullOrWhiteSpace(p.SecondName) ? null : p.SecondName.Trim();
            p.ThirdName = string.IsNullOrWhiteSpace(p.ThirdName) ? null : p.ThirdName.Trim();
            p.LastName = p.LastName.Trim();
            p.Phone = p.Phone.Trim();
            p.Email = p.Email.Trim();
            p.Address = p.Address.Trim();
        }

        public async Task<ServiceResult> DeletePerson(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PersonServices.DeletePerson (PersonID = {personID})");
                return ServiceResult.Failure("Person ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                // TODO: إضافة التحقق من ارتباط الشخص بـ Patient بعد اكتمال جدول وخدمة المريض
                // TODO: إضافة التحقق من ارتباط الشخص بـ User بعد اكتمال جدول وخدمة المستخدم
                bool deleted = await _repo.DeletePerson(personID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Person with ID {personID} was not found or could not be deleted."),
                        $"PersonService.DeletePerson: Repository returned false for PersonID = {personID}");
                    return ServiceResult.Failure($"Person with ID {personID} was not found or could not be deleted.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonService.DeletePerson(PersonID = {personID}) Failed");
                return ServiceResult.Failure("An unexpected error occurred while deleting the person.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<Person>>> GetAllPersons(CancellationToken ct = default)
        {
            try
            {
                List<Person> persons = await _repo.GetAllPersons(ct);
                return ServiceResult<List<Person>>.Success(persons);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "PersonService.GetAllPersons Failed");
                return ServiceResult<List<Person>>.Failure("An unexpected error occurred while retrieving persons.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<Person>> GetPersonByEmail(string email, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                _logger.LogToConsole(
                    new ArgumentException("Email cannot be null or whitespace.", nameof(email)),
                    $"Invalid Email in PersonServices.GetPersonByEmail (Email = '{email}')");
                return ServiceResult<Person>.Failure("Email is required.", enServiceErrorType.Validation);
            }

            try
            {
                string cleanEmail = email.Trim();
                Person? person = await _repo.GetPersonByEmail(cleanEmail, ct);
                if (person == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Person with Email '{cleanEmail}' was not found."),
                        $"PersonServices.GetPersonByEmail: Email = '{cleanEmail}' not found");
                    return ServiceResult<Person>.Failure($"Person with email '{cleanEmail}' was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Person>.Success(person);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonService.GetPersonByEmail(Email = '{email}') Failed");
                return ServiceResult<Person>.Failure("An unexpected error occurred while retrieving the person.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<bool>> IsPersonExistsByEmail(string email, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                _logger.LogToConsole(
                    new ArgumentException("Email cannot be null or whitespace.", nameof(email)),
                    $"Invalid Email in PersonServices.IsPersonExistsByEmail (Email = '{email}')");
                return ServiceResult<bool>.Failure("Email is required.", enServiceErrorType.Validation);
            }

            try
            {
                string cleanEmail = email.Trim();
                bool exists = await _repo.IsPersonExistsByEmail(cleanEmail, ct);
                return ServiceResult<bool>.Success(exists);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonService.IsPersonExistsByEmail(Email = '{email}') Failed");
                return ServiceResult<bool>.Failure("An unexpected error occurred while checking email existence.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<bool>> IsPersonExistsByPhone(string phone, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                _logger.LogToConsole(
                    new ArgumentException("Phone cannot be null or whitespace.", nameof(phone)),
                    $"Invalid Phone in PersonServices.IsPersonExistsByPhone (Phone = '{phone}')");
                return ServiceResult<bool>.Failure("Phone number is required.", enServiceErrorType.Validation);
            }

            try
            {
                string cleanPhone = phone.Trim();
                bool exists = await _repo.IsPersonExistsByPhone(cleanPhone, ct);
                return ServiceResult<bool>.Success(exists);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonService.IsPersonExistsByPhone(Phone = '{phone}') Failed");
                return ServiceResult<bool>.Failure("An unexpected error occurred while checking phone existence.", enServiceErrorType.Unexpected);
            }
        }
    }
}