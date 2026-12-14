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

        public async Task<Person?> GetPersonByID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PersonServices.GetPersonByID (PersonID = {personID})");
                return null;
            }

            try
            {
                return await _repo.GetPersonByID(personID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonService.GetPersonByID(PersonID = {personID}) Failed");
                return null;
            }
        }

        public async Task<int> AddNewPerson(Person person, CancellationToken ct = default)
        {
            if (!ValidatePerson(person, isUpdate: false))
            {
                return -1;
            }

            try
            {
                NormalizePerson(person!);

                if (await IsPersonExistsByEmail(person!.Email, ct))
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Email '{person.Email}' is already in use."),
                        $"Duplicate Email in PersonServices.AddNewPerson (Email = '{person.Email}')");
                    return -1;
                }

                if (await IsPersonExistsByPhone(person.Phone, ct))
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Phone '{person.Phone}' is already in use."),
                        $"Duplicate Phone in PersonServices.AddNewPerson (Phone = '{person.Phone}')");
                    return -1;
                }

                person.CreatedAt = DateTime.Now;
                return await _repo.AddNewPerson(person, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "PersonService.AddNewPerson Failed");
                return -1;
            }
        }

        public async Task<bool> UpdatePerson(Person person, CancellationToken ct = default)
        {
            if (!ValidatePerson(person, isUpdate: true))
            {
                return false;
            }

            try
            {
                Person? existing = await _repo.GetPersonByID(person!.PersonID, ct);
                if (existing == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Person with ID {person.PersonID} was not found."),
                        $"Person not found in PersonServices.UpdatePerson (PersonID = {person.PersonID})");
                    return false;
                }

                NormalizePerson(person);

                if (!string.Equals(existing.Email, person.Email, StringComparison.OrdinalIgnoreCase) &&
                    await IsPersonExistsByEmail(person.Email, ct))
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Email '{person.Email}' is already used by another person."),
                        $"Duplicate Email in PersonServices.UpdatePerson (PersonID = {person.PersonID})");
                    return false;
                }

                if (!string.Equals(existing.Phone, person.Phone, StringComparison.OrdinalIgnoreCase) &&
                    await IsPersonExistsByPhone(person.Phone, ct))
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Phone '{person.Phone}' is already used by another person."),
                        $"Duplicate Phone in PersonServices.UpdatePerson (PersonID = {person.PersonID})");
                    return false;
                }

                person.CreatedAt = existing.CreatedAt;
                return await _repo.UpdatePerson(person, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonService.UpdatePerson(PersonID = {person?.PersonID}) Failed");
                return false;
            }
        }

        private bool ValidatePerson(Person? p, bool isUpdate)
        {
            if (p == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(p)),
                    $"Person object is null in PersonServices.{(isUpdate ? "UpdatePerson" : "AddNewPerson")}");
                return false;
            }

            if (isUpdate && p.PersonID <= 0)
            {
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
                _logger.LogToConsole(
                    new ArgumentException("FirstName and LastName are required and must be 50 characters or fewer."),
                    $"Invalid FirstName/LastName in PersonServices (PersonID = {p.PersonID})");
                return false;
            }

            if ((secondName != null && secondName.Length > 50) ||
                (thirdName != null && thirdName.Length > 50))
            {
                _logger.LogToConsole(
                    new ArgumentException("SecondName and ThirdName must be 50 characters or fewer when provided."),
                    $"Invalid SecondName/ThirdName length in PersonServices (PersonID = {p.PersonID})");
                return false;
            }

            if (string.IsNullOrEmpty(phone) || phone.Length > 20)
            {
                _logger.LogToConsole(
                    new ArgumentException("Phone is required and must be 20 characters or fewer.", nameof(p.Phone)),
                    $"Invalid Phone in PersonServices (PersonID = {p.PersonID})");
                return false;
            }

            if (string.IsNullOrEmpty(email) || email.Length > 100)
            {
                _logger.LogToConsole(
                    new ArgumentException("Email is required and must be 100 characters or fewer.", nameof(p.Email)),
                    $"Invalid Email in PersonServices (PersonID = {p.PersonID})");
                return false;
            }

            if (string.IsNullOrEmpty(address) || address.Length > 250)
            {
                _logger.LogToConsole(
                    new ArgumentException("Address is required and must be 250 characters or fewer.", nameof(p.Address)),
                    $"Invalid Address in PersonServices (PersonID = {p.PersonID})");
                return false;
            }

            if (p.Gender > 1)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(p.Gender), p.Gender, "Gender must be 0 or 1."),
                    $"Invalid Gender in PersonServices (Gender = {p.Gender})");
                return false;
            }

            if (p.DateOfBirth == default || p.DateOfBirth.Date >= DateTime.Today)
            {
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

        public async Task<bool> DeletePerson(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PersonServices.DeletePerson (PersonID = {personID})");
                return false;
            }

            try
            {
                // TODO: إضافة التحقق من ارتباط الشخص بـ Patient بعد اكتمال جدول وخدمة المريض
                // TODO: إضافة التحقق من ارتباط الشخص بـ User بعد اكتمال جدول وخدمة المستخدم
                return await _repo.DeletePerson(personID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonService.DeletePerson(PersonID = {personID}) Failed");
                return false;
            }
        }

        public async Task<List<Person>?> GetAllPersons(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllPersons(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "PersonService.GetAllPersons Failed");
                return null;
            }
        }

        public async Task<Person?> GetPersonByEmail(string email, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                _logger.LogToConsole(
                    new ArgumentException("Email cannot be null or whitespace.", nameof(email)),
                    $"Invalid Email in PersonServices.GetPersonByEmail (Email = '{email}')");
                return null;
            }

            try
            {
                string cleanEmail = email.Trim();
                return await _repo.GetPersonByEmail(cleanEmail, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonService.GetPersonByEmail(Email = '{email}') Failed");
                return null;
            }
        }

        public async Task<bool> IsPersonExistsByEmail(string email, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                _logger.LogToConsole(
                    new ArgumentException("Email cannot be null or whitespace.", nameof(email)),
                    $"Invalid Email in PersonServices.IsPersonExistsByEmail (Email = '{email}')");
                return false;
            }

            try
            {
                string cleanEmail = email.Trim();
                return await _repo.IsPersonExistsByEmail(cleanEmail, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonService.IsPersonExistsByEmail(Email = '{email}') Failed");
                return false;
            }
        }

        public async Task<bool> IsPersonExistsByPhone(string phone, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                _logger.LogToConsole(
                    new ArgumentException("Phone cannot be null or whitespace.", nameof(phone)),
                    $"Invalid Phone in PersonServices.IsPersonExistsByPhone (Phone = '{phone}')");
                return false;
            }

            try
            {
                string cleanPhone = phone.Trim();
                return await _repo.IsPersonExistsByPhone(cleanPhone, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonService.IsPersonExistsByPhone(Phone = '{phone}') Failed");
                return false;
            }
        }
    }
}