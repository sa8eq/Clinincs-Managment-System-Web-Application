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

        public async Task<ServiceResult<User>> GetUserByID(int userID, CancellationToken ct = default)
        {
            if (userID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(userID), userID, "UserID must be greater than zero."),
                    $"Invalid UserID in UserServices.GetUserByID (UserID = {userID})");
                return ServiceResult<User>.Failure("User ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                User? user = await _repo.GetUserByID(userID, ct);
                if (user == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"User with ID {userID} was not found."),
                        $"UserServices.GetUserByID: UserID = {userID} not found");
                    return ServiceResult<User>.Failure($"User with ID {userID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<User>.Success(user);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.GetUserByID (UserID = {userID})");
                return ServiceResult<User>.Failure("An unexpected error occurred while retrieving the user.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<User>>> GetAllUsers(CancellationToken ct = default)
        {
            try
            {
                List<User> users = await _repo.GetAllUsers(ct);
                return ServiceResult<List<User>>.Success(users);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in UserServices.GetAllUsers");
                return ServiceResult<List<User>>.Failure("An unexpected error occurred while retrieving users.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<User>> GetUserByUsername(string username, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                _logger.LogToConsole(
                    new ArgumentException("Username cannot be null or empty.", nameof(username)),
                    "Invalid username in UserServices.GetUserByUsername");
                return ServiceResult<User>.Failure("Username is required.", enServiceErrorType.Validation);
            }

            try
            {
                string cleanUsername = username.Trim();
                User? user = await _repo.GetUserByUsername(cleanUsername, ct);
                if (user == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"User with Username '{cleanUsername}' was not found."),
                        $"UserServices.GetUserByUsername: Username = '{cleanUsername}' not found");
                    return ServiceResult<User>.Failure($"User with username '{cleanUsername}' was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<User>.Success(user);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.GetUserByUsername (Username = {username})");
                return ServiceResult<User>.Failure("An unexpected error occurred while retrieving the user.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<User>> GetUserByPersonID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in UserServices.GetUserByPersonID (PersonID = {personID})");
                return ServiceResult<User>.Failure("Person ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                User? user = await _repo.GetUserByPersonID(personID, ct);
                if (user == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"User for PersonID {personID} was not found."),
                        $"UserServices.GetUserByPersonID: PersonID = {personID} not found");
                    return ServiceResult<User>.Failure($"User for person ID {personID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<User>.Success(user);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.GetUserByPersonID (PersonID = {personID})");
                return ServiceResult<User>.Failure("An unexpected error occurred while retrieving the user.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<bool>> IsUserExistsByUsername(string username, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                _logger.LogToConsole(
                    new ArgumentException("Username cannot be null or empty.", nameof(username)),
                    "Invalid username in UserServices.IsUserExistsByUsername");
                return ServiceResult<bool>.Failure("Username is required.", enServiceErrorType.Validation);
            }

            try
            {
                string cleanUsername = username.Trim();
                bool exists = await _repo.IsUserExistsByUsername(cleanUsername, ct);
                return ServiceResult<bool>.Success(exists);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.IsUserExistsByUsername (Username = {username})");
                return ServiceResult<bool>.Failure("An unexpected error occurred while checking username existence.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<bool>> IsUserExistsByPersonID(int personID, CancellationToken ct = default)
        {
            if (personID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(personID), personID, "PersonID must be greater than zero."),
                    $"Invalid PersonID in UserServices.IsUserExistsByPersonID (PersonID = {personID})");
                return ServiceResult<bool>.Failure("Person ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                bool exists = await _repo.IsUserExistsByPersonID(personID, ct);
                return ServiceResult<bool>.Success(exists);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.IsUserExistsByPersonID (PersonID = {personID})");
                return ServiceResult<bool>.Failure("An unexpected error occurred while checking user existence by person ID.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<int>> AddNewUser(User user, CancellationToken ct = default)
        {
            if (!ValidateUser(user, isUpdate: false, out string validationError))
                return ServiceResult<int>.Failure(validationError, enServiceErrorType.Validation);

            try
            {
                string normalizedUsername = user!.Username.Trim();
                user.Username = normalizedUsername;

                var usernameExistsCheck = await IsUserExistsByUsername(normalizedUsername, ct);
                if (!usernameExistsCheck.IsSuccess)
                    return ServiceResult<int>.Failure(usernameExistsCheck.ErrorMessage, usernameExistsCheck.ErrorType);
                if (usernameExistsCheck.Data)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Username '{normalizedUsername}' is already in use."),
                        $"Duplicate username in UserServices.AddNewUser (Username = {normalizedUsername})");
                    return ServiceResult<int>.Failure($"Username '{normalizedUsername}' is already in use.", enServiceErrorType.Conflict);
                }

                var personExistsCheck = await IsUserExistsByPersonID(user.PersonID, ct);
                if (!personExistsCheck.IsSuccess)
                    return ServiceResult<int>.Failure(personExistsCheck.ErrorMessage, personExistsCheck.ErrorType);
                if (personExistsCheck.Data)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"PersonID {user.PersonID} already has a user account."),
                        $"Duplicate PersonID in UserServices.AddNewUser (PersonID = {user.PersonID})");
                    return ServiceResult<int>.Failure($"Person with ID {user.PersonID} already has a user account.", enServiceErrorType.Conflict);
                }

                // TODO: Apply password Hashing & Salting here during the API / pre-frontend security phase.
                int newId = await _repo.AddNewUser(user, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewUser"),
                        $"Failed to insert user in UserServices.AddNewUser (Username = {normalizedUsername})");
                    return ServiceResult<int>.Failure("Failed to create the user.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<int>.Success(newId);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in UserServices.AddNewUser");
                return ServiceResult<int>.Failure("An unexpected error occurred while creating the user.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> UpdateUser(User user, CancellationToken ct = default)
        {
            if (!ValidateUser(user, isUpdate: true, out string validationError))
                return ServiceResult.Failure(validationError, enServiceErrorType.Validation);

            try
            {
                User? existingUser = await _repo.GetUserByID(user!.UserID, ct);
                if (existingUser == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"User with ID {user.UserID} was not found."),
                        $"User not found in UserServices.UpdateUser (UserID = {user.UserID})");
                    return ServiceResult.Failure($"User with ID {user.UserID} was not found.", enServiceErrorType.NotFound);
                }

                string normalizedUsername = user.Username.Trim();
                user.Username = normalizedUsername;

                User? userWithSameUsername = await _repo.GetUserByUsername(normalizedUsername, ct);
                if (userWithSameUsername != null && userWithSameUsername.UserID != user.UserID)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Username '{normalizedUsername}' is already used by another user."),
                        $"Duplicate username in UserServices.UpdateUser (UserID = {user.UserID}, Username = {normalizedUsername})");
                    return ServiceResult.Failure($"Username '{normalizedUsername}' is already used by another user.", enServiceErrorType.Conflict);
                }

                User? userWithSamePerson = await _repo.GetUserByPersonID(user.PersonID, ct);
                if (userWithSamePerson != null && userWithSamePerson.UserID != user.UserID)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"PersonID {user.PersonID} is already linked to another user."),
                        $"Duplicate PersonID in UserServices.UpdateUser (UserID = {user.UserID}, PersonID = {user.PersonID})");
                    return ServiceResult.Failure($"Person with ID {user.PersonID} is already linked to another user.", enServiceErrorType.Conflict);
                }

                // TODO: Handle password Hashing & Salting safely when password changes during the API / pre-frontend security phase.
                bool updated = await _repo.UpdateUser(user, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to update User with ID {user.UserID}"),
                        $"UserServices.UpdateUser: Repository returned false for UserID = {user.UserID}");
                    return ServiceResult.Failure($"Failed to update user with ID {user.UserID}.", enServiceErrorType.Unexpected);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.UpdateUser (UserID = {user.UserID})");
                return ServiceResult.Failure("An unexpected error occurred while updating the user.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeleteUser(int userID, CancellationToken ct = default)
        {
            if (userID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(userID), userID, "UserID must be greater than zero."),
                    $"Invalid UserID in UserServices.DeleteUser (UserID = {userID})");
                return ServiceResult.Failure("User ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                bool deleted = await _repo.DeleteUser(userID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"User with ID {userID} was not found or could not be deleted."),
                        $"UserServices.DeleteUser: Repository returned false for UserID = {userID}");
                    return ServiceResult.Failure($"User with ID {userID} was not found or could not be deleted.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in UserServices.DeleteUser (UserID = {userID})");
                return ServiceResult.Failure("An unexpected error occurred while deleting the user.", enServiceErrorType.Unexpected);
            }
        }

        private bool ValidateUser(User? user, bool isUpdate, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (user == null)
            {
                errorMessage = "User data is required.";
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(user)),
                    $"User object is null in UserServices.{(isUpdate ? "UpdateUser" : "AddNewUser")}");
                return false;
            }

            if (isUpdate && user.UserID <= 0)
            {
                errorMessage = "User ID must be greater than zero.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(user.UserID), user.UserID, "UserID must be greater than zero."),
                    $"Invalid UserID in UserServices.UpdateUser (UserID = {user.UserID})");
                return false;
            }

            if (user.PersonID <= 0 || user.RoleID <= 0)
            {
                errorMessage = "Person ID and role ID must be greater than zero.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(user), "PersonID and RoleID must be greater than zero."),
                    $"Invalid PersonID or RoleID in UserServices (PersonID = {user.PersonID}, RoleID = {user.RoleID})");
                return false;
            }

            string normalizedUsername = user.Username?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(normalizedUsername) || normalizedUsername.Length > 50)
            {
                errorMessage = "Username is required and must be 50 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("Username is required and must be 50 characters or fewer.", nameof(user.Username)),
                    $"Invalid Username in UserServices (Username = '{user.Username}')");
                return false;
            }

            if (string.IsNullOrWhiteSpace(user.PasswordHash) || user.PasswordHash.Length > 255)
            {
                errorMessage = "Password hash is required and must be 255 characters or fewer.";
                _logger.LogToConsole(
                    new ArgumentException("PasswordHash is required and must be 255 characters or fewer.", nameof(user.PasswordHash)),
                    $"Invalid PasswordHash length in UserServices (Length = {user.PasswordHash?.Length ?? 0})");
                return false;
            }

            return true;
        }
    }
}