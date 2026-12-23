using CMSEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.Users
{
    public class UserRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;
        public UserRepo(CMSDbContext dbcontext, clsConsoleLogger logger)
        {
            _dbcontext = dbcontext;
            _logger = logger;
        }
        public async Task<int> AddNewUser(User user, Person person, CancellationToken ct = default)
        {
            if (user == null || person == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(user == null ? nameof(user) : nameof(person)),
                    "User or Person object is null in UserRepo.AddNewUser");
                return -1;
            }

            if (user.RoleID <= 0 ||
                string.IsNullOrWhiteSpace(user.Username) ||
                string.IsNullOrWhiteSpace(user.PasswordHash) ||
                string.IsNullOrWhiteSpace(person.FirstName) ||
                string.IsNullOrWhiteSpace(person.LastName) ||
                string.IsNullOrWhiteSpace(person.Phone) ||
                string.IsNullOrWhiteSpace(person.Email) ||
                string.IsNullOrWhiteSpace(person.Address))
            {
                _logger.LogToConsole(
                    new ArgumentException("Required User or Person fields are missing."),
                    $"Invalid User/Person data in UserRepo.AddNewUser (RoleID = {user.RoleID}, Username = {user.Username})");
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
                person.CreatedAt = person.CreatedAt == default ? DateTime.Now : person.CreatedAt;

                await _dbcontext.Persons.AddAsync(person, ct);
                await _dbcontext.SaveChangesAsync(ct);

                if (person.PersonID <= 0)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return -1;
                }

                user.UserID = 0;
                user.PersonID = person.PersonID;
                user.Username = user.Username.Trim();

                await _dbcontext.Users.AddAsync(user, ct);
                await _dbcontext.SaveChangesAsync(ct);

                if (user.UserID <= 0)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return -1;
                }

                await transaction.CommitAsync(ct);
                return user.UserID;
            }
            catch (OperationCanceledException)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                _logger.LogToConsole(ex, "Error in UserRepo.AddNewUser");
                return -1;
            }
        }

        public async Task<bool> UpdateUser(User user, Person person, CancellationToken ct = default)
        {
            if (user == null || person == null || user.UserID <= 0 || person.PersonID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("User, Person, UserID, and PersonID are required."),
                    $"Invalid User/Person data in UserRepo.UpdateUser (UserID = {user?.UserID}, PersonID = {person?.PersonID})");
                return false;
            }

            if (user.RoleID <= 0 ||
                string.IsNullOrWhiteSpace(user.Username) ||
                string.IsNullOrWhiteSpace(user.PasswordHash) ||
                string.IsNullOrWhiteSpace(person.FirstName) ||
                string.IsNullOrWhiteSpace(person.LastName) ||
                string.IsNullOrWhiteSpace(person.Phone) ||
                string.IsNullOrWhiteSpace(person.Email) ||
                string.IsNullOrWhiteSpace(person.Address))
            {
                _logger.LogToConsole(
                    new ArgumentException("Required User or Person fields are missing."),
                    $"Invalid User/Person fields in UserRepo.UpdateUser (UserID = {user.UserID}, PersonID = {person.PersonID})");
                return false;
            }

            await using var transaction = await _dbcontext.Database.BeginTransactionAsync(ct);
            try
            {
                // 1. جلب وتحديث الشخص أولاً
                Person? existingPerson = await _dbcontext.Persons
                    .FirstOrDefaultAsync(p => p.PersonID == person.PersonID, ct);

                if (existingPerson == null)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Person with ID {person.PersonID} was not found."),
                        $"Person not found in UserRepo.UpdateUser (PersonID = {person.PersonID})");
                    return false;
                }

                existingPerson.FirstName = person.FirstName.Trim();
                existingPerson.SecondName = string.IsNullOrWhiteSpace(person.SecondName) ? null : person.SecondName.Trim();
                existingPerson.ThirdName = string.IsNullOrWhiteSpace(person.ThirdName) ? null : person.ThirdName.Trim();
                existingPerson.LastName = person.LastName.Trim();
                existingPerson.Gender = person.Gender;
                existingPerson.DateOfBirth = person.DateOfBirth;
                existingPerson.Phone = person.Phone.Trim();
                existingPerson.Email = person.Email.Trim();
                existingPerson.Address = person.Address.Trim();

                await _dbcontext.SaveChangesAsync(ct);

                // 2. جلب وتحديث المستخدم ثانياً
                User? existingUser = await _dbcontext.Users
                    .FirstOrDefaultAsync(u => u.UserID == user.UserID, ct);

                if (existingUser == null)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    _logger.LogToConsole(
                        new KeyNotFoundException($"User with ID {user.UserID} was not found."),
                        $"User not found in UserRepo.UpdateUser (UserID = {user.UserID})");
                    return false;
                }

                existingUser.PersonID = existingPerson.PersonID;
                existingUser.Username = user.Username.Trim();
                existingUser.PasswordHash = user.PasswordHash;
                existingUser.RoleID = user.RoleID;
                existingUser.IsActive = user.IsActive;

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
                _logger.LogToConsole(ex, $"Error in UserRepo.UpdateUser (UserID = {user.UserID}, PersonID = {person.PersonID})");
                return false;
            }
        }
        public async Task<bool> DeleteUser(int userID, CancellationToken ct = default)
        {
            if (userID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(userID), userID, "UserID must be greater than zero."),
                    $"Invalid UserID in UserRepo.DeleteUser (UserID = {userID})");
                return false;
            }

            await using var transaction = await _dbcontext.Database.BeginTransactionAsync(ct);
            try
            {
                // 1. جلب المستخدم أولاً للحصول على PersonID
                var userInfo = await _dbcontext.Users
                    .Where(u => u.UserID == userID)
                    .Select(u => new { u.UserID, u.PersonID })
                    .FirstOrDefaultAsync(ct);

                if (userInfo == null)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return false;
                }

                // 2. حذف المستخدم أولاً (لفك ارتباط Foreign Key قبل حذف الشخص)
                int deletedUsers = await _dbcontext.Users
                    .Where(u => u.UserID == userID)
                    .ExecuteDeleteAsync(ct);

                if (deletedUsers <= 0)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return false;
                }

                // 3. حذف الشخص المرتبط ثانياً
                if (userInfo.PersonID > 0)
                {
                    int deletedPersons = await _dbcontext.Persons
                        .Where(p => p.PersonID == userInfo.PersonID)
                        .ExecuteDeleteAsync(ct);

                    if (deletedPersons <= 0)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        return false;
                    }
                }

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
                _logger.LogToConsole(ex, $"Error in UserRepo.DeleteUser (UserID = {userID})");
                return false;
            }
        }
        public async Task<User?> GetUserByID(int userID, CancellationToken ct = default)
        {
            if (userID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(userID), userID, "UserID must be greater than zero."),
                    $"Invalid UserID in UserRepo.GetUserByID (UserID = {userID})");
                return null;
            }

            try
            {
                return await _dbcontext.Users
                    .Include(u => u.Person)
                    .Include(u => u.Role)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.UserID == userID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserRepo.GetUserByID (UserID = {userID})");
                return null;
            }
        }
        public async Task<List<User>?> GetAllUsers(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.Users
                    .AsNoTracking()
                    .Include(p => p.Person)
                    .Include(r => r.Role)
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in UserRepo.GetAllUsers");
                return null;
            }
        }
        public async Task<User?> GetUserByUsername(string username, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                _logger.LogToConsole(
                    new ArgumentException("Username cannot be null or empty.", nameof(username)),
                    "Invalid username in UserRepo.GetUserByUsername");
                return null;
            }

            try
            {
                string normalizedUsername = username.Trim();
                return await _dbcontext.Users
                    .AsNoTracking()
                    .Include(p=>p.Person)
                    .Include(r => r.Role)
                    .FirstOrDefaultAsync(u => u.Username == normalizedUsername, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserRepo.GetUserByUsername (Username = {username})");
                return null;
            }
        }
        public async Task<User?> GetUserByPersonID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in UserRepo.GetUserByPersonID (PersonID = {personID})");
                return null;
            }

            try
            {
                return await _dbcontext.Users
                    .AsNoTracking()
                    .Include(p => p.Person)
                    .Include(r=>r.Role)
                    .FirstOrDefaultAsync(u => u.PersonID == personID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserRepo.GetUserByPersonID (PersonID = {personID})");
                return null;
            }
        }
        public async Task<bool> IsUserExistsByUsername(string username, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                _logger.LogToConsole(
                    new ArgumentException("Username cannot be null or empty.", nameof(username)),
                    "Invalid username in UserRepo.IsUserExistsByUsername");
                return false;
            }

            try
            {
                string normalizedUsername = username.Trim();
                return await _dbcontext.Users
                    .AsNoTracking()
                    .AnyAsync(u => u.Username == normalizedUsername, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserRepo.IsUserExistsByUsername (Username = {username})");
                return false;
            }
        }
        public async Task<bool> IsUserExistsByPersonID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in UserRepo.IsUserExistsByPersonID (PersonID = {personID})");
                return false;
            }

            try
            {
                return await _dbcontext.Users
                    .AsNoTracking()
                    .AnyAsync(u => u.PersonID == personID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserRepo.IsUserExistsByPersonID (PersonID = {personID})");
                return false;
            }
        }
    }
}
