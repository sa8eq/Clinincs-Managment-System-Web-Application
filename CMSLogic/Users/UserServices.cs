using CMSData.Repos.Users;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.Users
{
    public class UserServices
    {
        private readonly UserRepo _repo;
        private readonly clsConsoleLogger _logger;

        public UserServices(UserRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<User?> GetUserByID(int userID, CancellationToken ct = default)
        {
            if (userID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(userID), userID, "UserID must be greater than zero."),
                    $"Invalid UserID in UserServices.GetUserByID (UserID = {userID})");
                return null;
            }

            try
            {
                return await _repo.GetUserByID(userID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.GetUserByID (UserID = {userID})");
                return null;
            }
        }

        public async Task<List<User>?> GetAllUsers(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllUsers(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in UserServices.GetAllUsers");
                return null;
            }
        }

        public async Task<User?> GetUserByUsername(string username, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                _logger.LogToConsole(
                    new ArgumentException("Username cannot be null or empty.", nameof(username)),
                    "Invalid username in UserServices.GetUserByUsername");
                return null;
            }

            try
            {
                return await _repo.GetUserByUsername(username.Trim(), ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.GetUserByUsername (Username = {username})");
                return null;
            }
        }

        public async Task<User?> GetUserByPersonID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in UserServices.GetUserByPersonID (PersonID = {personID})");
                return null;
            }

            try
            {
                return await _repo.GetUserByPersonID(personID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.GetUserByPersonID (PersonID = {personID})");
                return null;
            }
        }

        public async Task<bool> IsUserExistsByUsername(string username, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                _logger.LogToConsole(
                    new ArgumentException("Username cannot be null or empty.", nameof(username)),
                    "Invalid username in UserServices.IsUserExistsByUsername");
                return false;
            }

            try
            {
                return await _repo.IsUserExistsByUsername(username.Trim(), ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.IsUserExistsByUsername (Username = {username})");
                return false;
            }
        }

        public async Task<bool> IsUserExistsByPersonID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in UserServices.IsUserExistsByPersonID (PersonID = {personID})");
                return false;
            }

            try
            {
                return await _repo.IsUserExistsByPersonID(personID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.IsUserExistsByPersonID (PersonID = {personID})");
                return false;
            }
        }

        public async Task<int> AddNewUser(User user, CancellationToken ct = default)
        {
            if (!ValidateUser(user, isUpdate: false))
                return -1;

            try
            {
                string normalizedUsername = user!.Username.Trim();
                user.Username = normalizedUsername;

                if (await _repo.IsUserExistsByUsername(normalizedUsername, ct))
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Username '{normalizedUsername}' is already in use."),
                        $"Duplicate username in UserServices.AddNewUser (Username = {normalizedUsername})");
                    return -1;
                }

                if (await _repo.IsUserExistsByPersonID(user.PersonID, ct))
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"PersonID {user.PersonID} already has a user account."),
                        $"Duplicate PersonID in UserServices.AddNewUser (PersonID = {user.PersonID})");
                    return -1;
                }

                // TODO: Apply password Hashing & Salting here during the API / pre-frontend security phase.
                return await _repo.AddNewUser(user, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in UserServices.AddNewUser");
                return -1;
            }
        }

        public async Task<bool> UpdateUser(User user, CancellationToken ct = default)
        {
            if (!ValidateUser(user, isUpdate: true))
                return false;

            try
            {
                User? existingUser = await _repo.GetUserByID(user!.UserID, ct);
                if (existingUser == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"User with ID {user.UserID} was not found."),
                        $"User not found in UserServices.UpdateUser (UserID = {user.UserID})");
                    return false;
                }

                string normalizedUsername = user.Username.Trim();
                user.Username = normalizedUsername;

                User? userWithSameUsername = await _repo.GetUserByUsername(normalizedUsername, ct);
                if (userWithSameUsername != null && userWithSameUsername.UserID != user.UserID)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Username '{normalizedUsername}' is already used by another user."),
                        $"Duplicate username in UserServices.UpdateUser (UserID = {user.UserID}, Username = {normalizedUsername})");
                    return false;
                }

                User? userWithSamePerson = await _repo.GetUserByPersonID(user.PersonID, ct);
                if (userWithSamePerson != null && userWithSamePerson.UserID != user.UserID)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"PersonID {user.PersonID} is already linked to another user."),
                        $"Duplicate PersonID in UserServices.UpdateUser (UserID = {user.UserID}, PersonID = {user.PersonID})");
                    return false;
                }

                // TODO: Handle password Hashing & Salting safely when password changes during the API / pre-frontend security phase.
                return await _repo.UpdateUser(user, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.UpdateUser (UserID = {user.UserID})");
                return false;
            }
        }

        public async Task<bool> DeleteUser(int userID, CancellationToken ct = default)
        {
            if (userID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(userID), userID, "UserID must be greater than zero."),
                    $"Invalid UserID in UserServices.DeleteUser (UserID = {userID})");
                return false;
            }

            try
            {
                return await _repo.DeleteUser(userID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.DeleteUser (UserID = {userID})");
                return false;
            }
        }

        private bool ValidateUser(User? user, bool isUpdate)
        {
            if (user == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(user)),
                    $"User object is null in UserServices.{(isUpdate ? "UpdateUser" : "AddNewUser")}");
                return false;
            }

            if (isUpdate && user.UserID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(user.UserID), user.UserID, "UserID must be greater than zero."),
                    $"Invalid UserID in UserServices.UpdateUser (UserID = {user.UserID})");
                return false;
            }

            if (user.PersonID <= 0 || user.RoleID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(user), "PersonID and RoleID must be greater than zero."),
                    $"Invalid PersonID or RoleID in UserServices (PersonID = {user.PersonID}, RoleID = {user.RoleID})");
                return false;
            }

            string normalizedUsername = user.Username?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(normalizedUsername) || normalizedUsername.Length > 50)
            {
                _logger.LogToConsole(
                    new ArgumentException("Username is required and must be 50 characters or fewer.", nameof(user.Username)),
                    $"Invalid Username in UserServices (Username = '{user.Username}')");
                return false;
            }

            if (string.IsNullOrWhiteSpace(user.PasswordHash) || user.PasswordHash.Length > 255)
            {
                _logger.LogToConsole(
                    new ArgumentException("PasswordHash is required and must be 255 characters or fewer.", nameof(user.PasswordHash)),
                    $"Invalid PasswordHash length in UserServices (Length = {user.PasswordHash?.Length ?? 0})");
                return false;
            }

            return true;
        }
    }
}