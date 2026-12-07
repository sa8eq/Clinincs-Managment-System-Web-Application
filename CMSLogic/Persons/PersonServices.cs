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
            if (person == null || !IsValidPerson(person))
            {
                return -1;
            }

            try
            {
                NormalizePerson(person);

                if (await IsPersonExistsByEmail(person.Email, ct) || await IsPersonExistsByPhone(person.Phone, ct))
                {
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
            if (person == null || person.PersonID <= 0 || !IsValidPerson(person))
            {
                return false;
            }

            try
            {
                Person? existing = await _repo.GetPersonByID(person.PersonID, ct);
                if (existing == null)
                {
                    return false;
                }

                NormalizePerson(person);

                if (!string.Equals(existing.Email, person.Email, StringComparison.OrdinalIgnoreCase) && await IsPersonExistsByEmail(person.Email, ct))
                {
                    return false;
                }

                if (!string.Equals(existing.Phone, person.Phone, StringComparison.OrdinalIgnoreCase) && await IsPersonExistsByPhone(person.Phone, ct))
                {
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
                _logger.LogToConsole(ex, $"PersonService.UpdatePerson(PersonID = {person.PersonID}) Failed");
                return false;
            }
        }
        private static bool IsValidPerson(Person p)
        {
            return !string.IsNullOrWhiteSpace(p.FirstName) &&
                   !string.IsNullOrWhiteSpace(p.LastName) &&
                   !string.IsNullOrWhiteSpace(p.Phone) &&
                   !string.IsNullOrWhiteSpace(p.Email) &&
                   !string.IsNullOrWhiteSpace(p.Address) &&
                   (p.Gender == 0 || p.Gender == 1) &&
                   p.DateOfBirth != default &&
                   p.DateOfBirth.Date < DateTime.Today;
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
