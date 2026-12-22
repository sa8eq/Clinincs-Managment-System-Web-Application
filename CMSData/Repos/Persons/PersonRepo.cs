using CMSEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.Persons
{
    public class PersonRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public PersonRepo(CMSDbContext dbcontext, clsConsoleLogger logger)
        {
            _dbcontext = dbcontext;
            _logger = logger;
        }

        public async Task<Person?> GetPersonByID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PersonRepo.GetPersonByID (personID = {personID})");
                return null;
            }

            try
            {
                return await _dbcontext.Persons
                    .AsNoTracking()
                    .FirstOrDefaultAsync(i => i.PersonID == personID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonRepo.GetPersonByID(PersonID = {personID}) Failed");
                return null;
            }
        }

        public async Task<int> AddNewPerson(Person person, CancellationToken ct = default)
        {
            if (person == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(person)),
                    "Person object is null in PersonRepo.AddNewPerson");
                return -1;
            }

            try
            {
                await _dbcontext.Persons.AddAsync(person, ct);
                int affectedRows = await _dbcontext.SaveChangesAsync(ct);

                if (affectedRows <= 0)
                {
                    return -1;
                }

                return person.PersonID;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonRepo.AddNewPerson(PersonID = {person?.PersonID}) Failed");
                return -1;
            }
        }

        public async Task<bool> UpdatePerson(Person person, CancellationToken ct = default)
        {
            if (person == null || person.PersonID <= 0)
            {
                _logger.LogToConsole(
                    person == null
                        ? new ArgumentNullException(nameof(person))
                        : new ArgumentOutOfRangeException(nameof(person.PersonID), person.PersonID, "PersonID must be greater than zero."),
                    $"Invalid Person data in PersonRepo.UpdatePerson (PersonID = {person?.PersonID})");
                return false;
            }

            try
            {
                var existing = await _dbcontext.Persons
                    .FirstOrDefaultAsync(p => p.PersonID == person.PersonID, ct);

                if (existing == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Person with ID {person.PersonID} was not found."),
                        $"Person not found in PersonRepo.UpdatePerson (PersonID = {person.PersonID})");
                    return false;
                }

                existing.FirstName = person.FirstName;
                existing.SecondName = person.SecondName;
                existing.ThirdName = person.ThirdName;
                existing.LastName = person.LastName;
                existing.Gender = person.Gender;
                existing.DateOfBirth = person.DateOfBirth;
                existing.Phone = person.Phone;
                existing.Email = person.Email;
                existing.Address = person.Address;

                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonRepo.UpdatePerson(PersonID = {person?.PersonID}) Failed");
                return false;
            }
        }

        public async Task<bool> DeletePerson(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in PersonRepo.DeletePerson (personID = {personID})");
                return false;
            }

            try
            {
                int affectedRows = await _dbcontext.Persons
                    .Where(p => p.PersonID == personID)
                    .ExecuteDeleteAsync(ct);

                return affectedRows > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonRepo.DeletePerson(PersonID = {personID}) Failed");
                return false;
            }
        }

        public async Task<List<Person>?> GetAllPersons(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.Persons
                    .AsNoTracking()
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "PersonRepo.GetAllPersons Failed");
                return null;
            }
        }

        public async Task<Person?> GetPersonByEmail(string email, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                _logger.LogToConsole(
                    new ArgumentException("Email is required.", nameof(email)),
                    $"Invalid Email in PersonRepo.GetPersonByEmail (email = '{email}')");
                return null;
            }

            try
            {
                string cleanEmail = email.Trim();
                return await _dbcontext.Persons
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Email == cleanEmail, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonRepo.GetPersonByEmail(Email = '{email}') Failed");
                return null;
            }
        }

        public async Task<bool> IsPersonExistsByEmail(string email, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                _logger.LogToConsole(
                    new ArgumentException("Email is required.", nameof(email)),
                    $"Invalid Email in PersonRepo.IsPersonExistsByEmail (email = '{email}')");
                return false;
            }

            try
            {
                string cleanEmail = email.Trim();
                return await _dbcontext.Persons
                    .AsNoTracking()
                    .AnyAsync(p => p.Email == cleanEmail, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonRepo.IsPersonExistsByEmail(Email = '{email}') Failed");
                return false;
            }
        }

        public async Task<bool> IsPersonExistsByPhone(string phone, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                _logger.LogToConsole(
                    new ArgumentException("Phone is required.", nameof(phone)),
                    $"Invalid Phone in PersonRepo.IsPersonExistsByPhone (phone = '{phone}')");
                return false;
            }

            try
            {
                string cleanPhone = phone.Trim();
                return await _dbcontext.Persons
                    .AsNoTracking()
                    .AnyAsync(p => p.Phone == cleanPhone, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"PersonRepo.IsPersonExistsByPhone(Phone = '{phone}') Failed");
                return false;
            }
        }
        public async Task<Person?> GetPersonByPhone(string phone, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return null;

            string cleanPhone = phone.Trim();
            return await _dbcontext.Persons
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Phone == cleanPhone, ct);
        }
    }
}