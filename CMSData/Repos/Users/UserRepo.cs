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
        public async Task<int> AddNewUser(User user, CancellationToken ct = default)
        {
            if (user == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(user)),
                    "User object is null in UserRepo.AddNewUser");
                return -1;
            }

            if (user.PersonID <= 0 || user.RoleID <= 0 || string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                _logger.LogToConsole(
                    new ArgumentException("PersonID, RoleID, Username, and PasswordHash are required."),
                    $"Invalid User data in UserRepo.AddNewUser (PersonID = {user.PersonID}, RoleID = {user.RoleID}, Username = {user.Username})");
                return -1;
            }

            try
            {
                user.Username = user.Username.Trim();

                await _dbcontext.Users.AddAsync(user, ct);
                await _dbcontext.SaveChangesAsync(ct);
                return user.UserID;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in UserRepo.AddNewUser");
                return -1;
            }
        }

        public async Task<bool> UpdateUser(User user, CancellationToken ct = default)
        {
            if (user == null || user.UserID <= 0)
            {
                _logger.LogToConsole(
                    user == null
                        ? new ArgumentNullException(nameof(user))
                        : new ArgumentOutOfRangeException(nameof(user.UserID), user.UserID, "UserID must be greater than zero."),
                    $"Invalid User data in UserRepo.UpdateUser (UserID = {user?.UserID})");
                return false;
            }

            if (user.RoleID <= 0 || string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                _logger.LogToConsole(
                    new ArgumentException("RoleID, Username, and PasswordHash are required."),
                    $"Invalid User fields in UserRepo.UpdateUser (UserID = {user.UserID})");
                return false;
            }

            try
            {
                User? existing = await _dbcontext.Users
                    .FirstOrDefaultAsync(u => u.UserID == user.UserID, ct);

                if (existing == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"User with ID {user.UserID} was not found."),
                        $"User not found in UserRepo.UpdateUser (UserID = {user.UserID})");
                    return false;
                }

                existing.Username = user.Username.Trim();
                existing.PasswordHash = user.PasswordHash;
                existing.RoleID = user.RoleID;
                existing.IsActive = user.IsActive;

                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserRepo.UpdateUser (UserID = {user.UserID})");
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

            try
            {
                return await _dbcontext.Users
                    .Where(u => u.UserID == userID)
                    .ExecuteDeleteAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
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
