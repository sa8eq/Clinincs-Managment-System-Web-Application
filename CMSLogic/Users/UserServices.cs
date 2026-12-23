using CMSData.Repos.Persons;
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
        private readonly PersonRepo _personRepo;
        private readonly clsConsoleLogger _logger;

        public UserServices(UserRepo repo, PersonRepo personRepo, clsConsoleLogger logger)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _personRepo = personRepo ?? throw new ArgumentNullException(nameof(personRepo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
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

        public async Task<ServiceResult<int>> AddNewUser(User user, Person person, CancellationToken ct = default)
        {
            if (person == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(person)),
                    "Person object is null in UserServices.AddNewUser");
                return ServiceResult<int>.Failure("Person data is required.", enServiceErrorType.Validation);
            }

            // ضبط مؤقت للتحقق من صحة حقول User قبل حفظ Person الجديد
            int originalPersonId = user?.PersonID ?? 0;
            if (user != null && user.PersonID <= 0)
            {
                user.PersonID = 1;
            }

            if (!ValidateUser(user, isUpdate: false, out string validationError))
                return ServiceResult<int>.Failure(validationError, enServiceErrorType.Validation);

            try
            {
                string normalizedUsername = user!.Username.Trim();
                string normalizedEmail = person.Email?.Trim() ?? string.Empty;
                string normalizedPhone = person.Phone?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(normalizedEmail) || normalizedEmail.Length > 100)
                {
                    return ServiceResult<int>.Failure("Email is required and must be 100 characters or fewer.", enServiceErrorType.Validation);
                }

                if (string.IsNullOrWhiteSpace(normalizedPhone) || normalizedPhone.Length > 20)
                {
                    return ServiceResult<int>.Failure("Phone number is required and must be 20 characters or fewer.", enServiceErrorType.Validation);
                }

                user.Username = normalizedUsername;
                user.PersonID = originalPersonId;

                person.PersonID = 0;
                person.FirstName = person.FirstName.Trim();
                person.SecondName = string.IsNullOrWhiteSpace(person.SecondName) ? null : person.SecondName.Trim();
                person.ThirdName = string.IsNullOrWhiteSpace(person.ThirdName) ? null : person.ThirdName.Trim();
                person.LastName = person.LastName.Trim();
                person.Email = normalizedEmail;
                person.Phone = normalizedPhone;
                person.Address = person.Address.Trim();
                person.CreatedAt = person.CreatedAt == default ? DateTime.Now : person.CreatedAt;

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

                bool emailExists = await _personRepo.IsPersonExistsByEmail(normalizedEmail, ct);
                if (emailExists)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Email '{normalizedEmail}' is already in use."),
                        $"Duplicate Email in UserServices.AddNewUser (Email = '{normalizedEmail}')");
                    return ServiceResult<int>.Failure($"A person with email '{normalizedEmail}' already exists.", enServiceErrorType.Conflict);
                }

                bool phoneExists = await _personRepo.IsPersonExistsByPhone(normalizedPhone, ct);
                if (phoneExists)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Phone '{normalizedPhone}' is already in use."),
                        $"Duplicate Phone in UserServices.AddNewUser (Phone = '{normalizedPhone}')");
                    return ServiceResult<int>.Failure($"A person with phone '{normalizedPhone}' already exists.", enServiceErrorType.Conflict);
                }

                // TODO: Apply password Hashing & Salting here during the API / pre-frontend security phase.
                int newId = await _repo.AddNewUser(user, person, ct);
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

        public async Task<ServiceResult> UpdateUser(User user, Person person, CancellationToken ct = default)
        {
            if (person == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(person)),
                    "Person object is null in UserServices.UpdateUser");
                return ServiceResult.Failure("Person data is required.", enServiceErrorType.Validation);
            }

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

                int targetPersonId = existingUser.PersonID > 0 ? existingUser.PersonID : person.PersonID;
                if (targetPersonId <= 0)
                    return ServiceResult.Failure("Valid Person ID is required.", enServiceErrorType.Validation);

                Person? existingPerson = await _personRepo.GetPersonByID(targetPersonId, ct);
                if (existingPerson == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Person with ID {targetPersonId} was not found."),
                        $"Person not found in UserServices.UpdateUser (PersonID = {targetPersonId})");
                    return ServiceResult.Failure($"Person with ID {targetPersonId} was not found.", enServiceErrorType.NotFound);
                }

                string normalizedUsername = user.Username.Trim();
                string normalizedEmail = person.Email?.Trim() ?? string.Empty;
                string normalizedPhone = person.Phone?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(normalizedEmail) || normalizedEmail.Length > 100)
                    return ServiceResult.Failure("Email is required and must be 100 characters or fewer.", enServiceErrorType.Validation);

                if (string.IsNullOrWhiteSpace(normalizedPhone) || normalizedPhone.Length > 20)
                    return ServiceResult.Failure("Phone number is required and must be 20 characters or fewer.", enServiceErrorType.Validation);

                // 1. التحقق من تكرار Username مع تجاهل المستخدم الحالي
                if (!string.Equals(existingUser.Username, normalizedUsername, StringComparison.OrdinalIgnoreCase))
                {
                    User? userWithSameUsername = await _repo.GetUserByUsername(normalizedUsername, ct);
                    if (userWithSameUsername != null && userWithSameUsername.UserID != user.UserID)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"Username '{normalizedUsername}' is already used by another user."),
                            $"Duplicate username in UserServices.UpdateUser (UserID = {user.UserID}, Username = {normalizedUsername})");
                        return ServiceResult.Failure($"Username '{normalizedUsername}' is already used by another user.", enServiceErrorType.Conflict);
                    }
                }

                // 2. التحقق من تكرار Email مع تجاهل الشخص المرتبط بالمستخدم الحالي
                if (!string.Equals(existingPerson.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase))
                {
                    Person? personWithSameEmail = await _personRepo.GetPersonByEmail(normalizedEmail, ct);
                    if (personWithSameEmail != null && personWithSameEmail.PersonID != existingPerson.PersonID)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"Email '{normalizedEmail}' is already used by another person."),
                            $"Duplicate Email in UserServices.UpdateUser (UserID = {user.UserID}, Email = '{normalizedEmail}')");
                        return ServiceResult.Failure($"Email '{normalizedEmail}' is already used by another person.", enServiceErrorType.Conflict);
                    }
                }

                // 3. التحقق من تكرار Phone مع تجاهل الشخص المرتبط بالمستخدم الحالي
                if (!string.Equals(existingPerson.Phone, normalizedPhone, StringComparison.OrdinalIgnoreCase))
                {
                    bool phoneExists = await _personRepo.IsPersonExistsByPhone(normalizedPhone, ct);
                    if (phoneExists)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"Phone '{normalizedPhone}' is already used by another person."),
                            $"Duplicate Phone in UserServices.UpdateUser (UserID = {user.UserID}, Phone = '{normalizedPhone}')");
                        return ServiceResult.Failure($"Phone '{normalizedPhone}' is already used by another person.", enServiceErrorType.Conflict);
                    }
                }

                // 4. التحقق من عدم ربط PersonID بمستخدم آخر
                User? userWithSamePerson = await _repo.GetUserByPersonID(existingPerson.PersonID, ct);
                if (userWithSamePerson != null && userWithSamePerson.UserID != user.UserID)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"PersonID {existingPerson.PersonID} is already linked to another user."),
                        $"Duplicate PersonID in UserServices.UpdateUser (UserID = {user.UserID}, PersonID = {existingPerson.PersonID})");
                    return ServiceResult.Failure($"Person with ID {existingPerson.PersonID} is already linked to another user.", enServiceErrorType.Conflict);
                }

                // تنظيف وتجهيز كيان Person
                person.PersonID = existingPerson.PersonID;
                person.FirstName = string.IsNullOrWhiteSpace(person.FirstName) ? existingPerson.FirstName : person.FirstName.Trim();
                person.SecondName = string.IsNullOrWhiteSpace(person.SecondName) ? null : person.SecondName.Trim();
                person.ThirdName = string.IsNullOrWhiteSpace(person.ThirdName) ? null : person.ThirdName.Trim();
                person.LastName = string.IsNullOrWhiteSpace(person.LastName) ? existingPerson.LastName : person.LastName.Trim();
                person.Email = normalizedEmail;
                person.Phone = normalizedPhone;
                person.Address = string.IsNullOrWhiteSpace(person.Address) ? existingPerson.Address : person.Address.Trim();
                person.CreatedAt = existingPerson.CreatedAt;

                // تنظيف وتجهيز كيان User
                user.UserID = existingUser.UserID;
                user.PersonID = existingPerson.PersonID;
                user.Username = normalizedUsername;
                if (string.IsNullOrWhiteSpace(user.PasswordHash))
                {
                    user.PasswordHash = existingUser.PasswordHash;
                }

                // إرسال الكيانين إلى الريبو لتحديثهما داخل Transaction واحدة
                bool updated = await _repo.UpdateUser(user, person, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to update User/Person for UserID {user.UserID}"),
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
                _logger.LogToConsole(ex, $"Error in UserServices.UpdateUser (UserID = {user?.UserID})");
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