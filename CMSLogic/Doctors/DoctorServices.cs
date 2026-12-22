using CMSData.Repos.Doctors;
using CMSData.Repos.Persons;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.Doctors
{
    public class DoctorServices
    {
        private const int MaxLicenseNumberLength = 50;

        private readonly DoctorRepo _repo;
        private readonly PersonRepo _personRepo;
        private readonly clsConsoleLogger _logger;

        public DoctorServices(DoctorRepo repo, PersonRepo personRepo, clsConsoleLogger logger)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _personRepo = personRepo ?? throw new ArgumentNullException(nameof(personRepo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<ServiceResult<Doctor>> GetDoctorByID(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doctorID), "DoctorID must be greater than zero"),
                    $"DoctorService.GetDoctorByID: Invalid DoctorID = {doctorID}");
                return ServiceResult<Doctor>.Failure("Doctor ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                Doctor? doctor = await _repo.GetDoctorByID(doctorID, ct);
                if (doctor == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Doctor with ID {doctorID} was not found"),
                        $"DoctorService.GetDoctorByID: DoctorID = {doctorID} not found");
                    return ServiceResult<Doctor>.Failure($"Doctor with ID {doctorID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Doctor>.Success(doctor);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorService.GetDoctorByID(DoctorID = {doctorID}) Failed");
                return ServiceResult<Doctor>.Failure("An unexpected error occurred while retrieving the doctor.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<Doctor>> GetDoctorByLicenseNumber(string licenseNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(licenseNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("LicenseNumber cannot be null or whitespace", nameof(licenseNumber)),
                    "DoctorService.GetDoctorByLicenseNumber: Invalid LicenseNumber");
                return ServiceResult<Doctor>.Failure("License number is required.", enServiceErrorType.Validation);
            }

            string cleanLicense = licenseNumber.Trim();
            if (cleanLicense.Length > MaxLicenseNumberLength)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(licenseNumber), $"LicenseNumber cannot exceed {MaxLicenseNumberLength} characters"),
                    $"DoctorService.GetDoctorByLicenseNumber: License exceeds {MaxLicenseNumberLength} chars");
                return ServiceResult<Doctor>.Failure($"License number cannot exceed {MaxLicenseNumberLength} characters.", enServiceErrorType.Validation);
            }

            try
            {
                Doctor? doctor = await _repo.GetDoctorByLicenseNumber(cleanLicense, ct);
                if (doctor == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Doctor with license '{cleanLicense}' was not found"),
                        $"DoctorService.GetDoctorByLicenseNumber: License = '{cleanLicense}' not found");
                    return ServiceResult<Doctor>.Failure($"Doctor with license '{cleanLicense}' was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Doctor>.Success(doctor);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorService.GetDoctorByLicenseNumber(License = {cleanLicense}) Failed");
                return ServiceResult<Doctor>.Failure("An unexpected error occurred while retrieving the doctor.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<DoctorsListDTO>>> GetAllDoctors(int pageNumber = 1, int pageSize = 10, CancellationToken ct = default)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(
                        pageNumber < 1 ? nameof(pageNumber) : nameof(pageSize),
                        $"Invalid pagination parameters: pageNumber = {pageNumber}, pageSize = {pageSize}"),
                    "DoctorService.GetAllDoctors: Validation failed");

                return ServiceResult<List<DoctorsListDTO>>.Failure(
                    "Invalid pagination parameters. pageNumber must be >= 1 and pageSize must be between 1 and 100.",
                    enServiceErrorType.Validation);
            }

            try
            {
                List<DoctorsListDTO> doctors = await _repo.GetAllDoctors(pageNumber, pageSize, ct);
                return ServiceResult<List<DoctorsListDTO>>.Success(doctors);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "DoctorService.GetAllDoctors Failed");
                return ServiceResult<List<DoctorsListDTO>>.Failure(
                    "An unexpected error occurred while retrieving doctors.",
                    enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<bool>> IsDoctorExistsByLicenseNumber(string licenseNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(licenseNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("LicenseNumber cannot be null or whitespace", nameof(licenseNumber)),
                    "DoctorService.IsDoctorExistsByLicenseNumber: Invalid LicenseNumber");
                return ServiceResult<bool>.Failure("License number is required.", enServiceErrorType.Validation);
            }

            string cleanLicense = licenseNumber.Trim();
            if (cleanLicense.Length > MaxLicenseNumberLength)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(licenseNumber), $"LicenseNumber cannot exceed {MaxLicenseNumberLength} characters"),
                    $"DoctorService.IsDoctorExistsByLicenseNumber: License exceeds {MaxLicenseNumberLength} chars");
                return ServiceResult<bool>.Failure($"License number cannot exceed {MaxLicenseNumberLength} characters.", enServiceErrorType.Validation);
            }

            try
            {
                bool exists = await _repo.IsDoctorExistsByLicenseNumber(cleanLicense, ct);
                return ServiceResult<bool>.Success(exists);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorService.IsDoctorExistsByLicenseNumber(License = {cleanLicense}) Failed");
                return ServiceResult<bool>.Failure("An unexpected error occurred while checking license number existence.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<int>> AddNewDoctor(Doctor doc, Person per, CancellationToken ct = default)
        {
            if (doc == null || per == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(doc == null ? nameof(doc) : nameof(per)),
                    "DoctorService.AddNewDoctor: Doctor or Person is null");
                return ServiceResult<int>.Failure("Doctor and person data are required.", enServiceErrorType.Validation);
            }

            if (doc.SpecialtyID <= 0 || string.IsNullOrWhiteSpace(doc.LicenseNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid Doctor data"),
                    $"DoctorService.AddNewDoctor: Validation failed (SpecialtyID = {doc.SpecialtyID}, License = '{doc.LicenseNumber}')");
                return ServiceResult<int>.Failure("Invalid doctor data provided.", enServiceErrorType.Validation);
            }

            if (string.IsNullOrWhiteSpace(per.FirstName) ||
                string.IsNullOrWhiteSpace(per.LastName) ||
                string.IsNullOrWhiteSpace(per.Phone) ||
                string.IsNullOrWhiteSpace(per.Email) ||
                string.IsNullOrWhiteSpace(per.Address))
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid Person data"),
                    "DoctorService.AddNewDoctor: Missing required person fields");
                return ServiceResult<int>.Failure("Required person fields are missing.", enServiceErrorType.Validation);
            }

            string cleanLicense = doc.LicenseNumber.Trim();
            if (cleanLicense.Length > MaxLicenseNumberLength)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doc.LicenseNumber), $"LicenseNumber cannot exceed {MaxLicenseNumberLength} characters"),
                    $"DoctorService.AddNewDoctor: License exceeds {MaxLicenseNumberLength} chars (Length = {cleanLicense.Length})");
                return ServiceResult<int>.Failure($"License number cannot exceed {MaxLicenseNumberLength} characters.", enServiceErrorType.Validation);
            }

            string cleanEmail = per.Email.Trim();
            string cleanPhone = per.Phone.Trim();

            if (await _repo.IsDoctorExistsByLicenseNumber(cleanLicense, ct))
            {
                _logger.LogToConsole(
                    new InvalidOperationException($"License number '{cleanLicense}' already exists"),
                    $"DoctorService.AddNewDoctor: Duplicate License = '{cleanLicense}'");
                return ServiceResult<int>.Failure($"A doctor with license number '{cleanLicense}' already exists.", enServiceErrorType.Conflict);
            }

            if (await _personRepo.IsPersonExistsByEmail(cleanEmail, ct))
            {
                _logger.LogToConsole(
                    new InvalidOperationException($"Email '{cleanEmail}' already exists"),
                    $"DoctorService.AddNewDoctor: Duplicate Email = '{cleanEmail}'");
                return ServiceResult<int>.Failure($"Email '{cleanEmail}' is already in use.", enServiceErrorType.Conflict);
            }

            if (await _personRepo.IsPersonExistsByPhone(cleanPhone, ct))
            {
                _logger.LogToConsole(
                    new InvalidOperationException($"Phone '{cleanPhone}' already exists"),
                    $"DoctorService.AddNewDoctor: Duplicate Phone = '{cleanPhone}'");
                return ServiceResult<int>.Failure($"Phone '{cleanPhone}' is already in use.", enServiceErrorType.Conflict);
            }

            per.PersonID = 0;
            per.FirstName = per.FirstName.Trim();
            per.SecondName = string.IsNullOrWhiteSpace(per.SecondName) ? null : per.SecondName.Trim();
            per.ThirdName = string.IsNullOrWhiteSpace(per.ThirdName) ? null : per.ThirdName.Trim();
            per.LastName = per.LastName.Trim();
            per.Phone = cleanPhone;
            per.Email = cleanEmail;
            per.Address = per.Address.Trim();
            per.CreatedAt = per.CreatedAt == default ? DateTime.UtcNow : per.CreatedAt;

            doc.DoctorID = 0;
            doc.PersonID = 0;
            doc.LicenseNumber = cleanLicense;
            doc.HireDate = doc.HireDate == default ? DateTime.Today : doc.HireDate;

            int newId = await _repo.AddNewDoctor(doc, per, ct);
            if (newId <= 0)
            {
                _logger.LogToConsole(
                    new InvalidOperationException("Repository returned non-positive ID on AddNewDoctor"),
                    $"DoctorService.AddNewDoctor: Failed to insert (License = '{cleanLicense}')");
                return ServiceResult<int>.Failure("Failed to add the doctor.", enServiceErrorType.Unexpected);
            }

            return ServiceResult<int>.Success(newId);
        }

        public async Task<ServiceResult> UpdateDoctor(Doctor doc, Person person, CancellationToken ct = default)
        {
            if (doc == null || person == null || doc.DoctorID <= 0 || person.PersonID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid Doctor or Person data for update."),
                    $"DoctorService.UpdateDoctor: Invalid IDs (DoctorID = {doc?.DoctorID}, PersonID = {person?.PersonID})");
                return ServiceResult.Failure("Valid doctor and person IDs are required for update.", enServiceErrorType.Validation);
            }

            if (doc.PersonID != person.PersonID)
            {
                _logger.LogToConsole(
                    new ArgumentException("Doctor PersonID does not match Person ID."),
                    $"DoctorService.UpdateDoctor: PersonID mismatch (Doctor.PersonID = {doc.PersonID}, Person.PersonID = {person.PersonID})");
                return ServiceResult.Failure("Doctor PersonID does not match Person ID.", enServiceErrorType.Validation);
            }

            if (doc.SpecialtyID <= 0 || string.IsNullOrWhiteSpace(doc.LicenseNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid Doctor data for update."),
                    $"DoctorService.UpdateDoctor: Validation failed (SpecialtyID = {doc.SpecialtyID}, License = '{doc.LicenseNumber}')");
                return ServiceResult.Failure("Invalid doctor data provided for update.", enServiceErrorType.Validation);
            }

            if (string.IsNullOrWhiteSpace(person.FirstName) ||
                string.IsNullOrWhiteSpace(person.LastName) ||
                string.IsNullOrWhiteSpace(person.Phone) ||
                string.IsNullOrWhiteSpace(person.Email) ||
                string.IsNullOrWhiteSpace(person.Address))
            {
                _logger.LogToConsole(
                    new ArgumentException("Missing required person fields."),
                    $"DoctorService.UpdateDoctor: Missing required person fields (PersonID = {person.PersonID})");
                return ServiceResult.Failure("Required person fields are missing.", enServiceErrorType.Validation);
            }

            string cleanLicense = doc.LicenseNumber.Trim();
            if (cleanLicense.Length > MaxLicenseNumberLength)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doc.LicenseNumber), $"LicenseNumber cannot exceed {MaxLicenseNumberLength} characters"),
                    $"DoctorService.UpdateDoctor: License exceeds {MaxLicenseNumberLength} chars (Length = {cleanLicense.Length})");
                return ServiceResult.Failure($"License number cannot exceed {MaxLicenseNumberLength} characters.", enServiceErrorType.Validation);
            }

            if (doc.HireDate == default)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doc.HireDate), "HireDate cannot be default"),
                    $"DoctorService.UpdateDoctor: Invalid HireDate for DoctorID = {doc.DoctorID}");
                return ServiceResult.Failure("Hire date is required.", enServiceErrorType.Validation);
            }

            try
            {
                Doctor? existingDoctor = await _repo.GetDoctorByID(doc.DoctorID, ct);
                if (existingDoctor == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Doctor with ID {doc.DoctorID} was not found"),
                        $"DoctorService.UpdateDoctor: DoctorID = {doc.DoctorID} not found");
                    return ServiceResult.Failure($"Doctor with ID {doc.DoctorID} was not found.", enServiceErrorType.NotFound);
                }

                // 1. فحص رخصة الطب مع تجاهل الطبيب نفسه
                if (!string.Equals(existingDoctor.LicenseNumber, cleanLicense, StringComparison.OrdinalIgnoreCase))
                {
                    bool duplicateLicense = await _repo.IsDoctorExistsByLicenseNumber(cleanLicense, ct);
                    if (duplicateLicense)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"License number '{cleanLicense}' already exists"),
                            $"DoctorService.UpdateDoctor: Duplicate License = '{cleanLicense}' for DoctorID = {doc.DoctorID}");
                        return ServiceResult.Failure($"A doctor with license number '{cleanLicense}' already exists.", enServiceErrorType.Conflict);
                    }
                }

                // تنظيف بيانات الشخص قبل فحص الإيميل والهاتف
                person.FirstName = person.FirstName.Trim();
                person.SecondName = string.IsNullOrWhiteSpace(person.SecondName) ? null : person.SecondName.Trim();
                person.ThirdName = string.IsNullOrWhiteSpace(person.ThirdName) ? null : person.ThirdName.Trim();
                person.LastName = person.LastName.Trim();
                person.Phone = person.Phone.Trim();
                person.Email = person.Email.Trim();
                person.Address = person.Address.Trim();

                // 2. فحص الإيميل مع تجاهل الشخص نفسه
                var personByEmail = await _personRepo.GetPersonByEmail(person.Email, ct);
                if (personByEmail != null && personByEmail.PersonID != person.PersonID)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Email '{person.Email}' belongs to another person."),
                        $"DoctorService.UpdateDoctor: Duplicate Email = '{person.Email}' (DoctorID = {doc.DoctorID}, PersonID = {person.PersonID})");
                    return ServiceResult.Failure($"Email '{person.Email}' belongs to another person.", enServiceErrorType.Conflict);
                }

                // 3. فحص الهاتف مع تجاهل الشخص نفسه
                var personByPhone = await _personRepo.GetPersonByPhone(person.Phone, ct);
                if (personByPhone != null && personByPhone.PersonID != person.PersonID)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Phone '{person.Phone}' belongs to another person."),
                        $"DoctorService.UpdateDoctor: Duplicate Phone = '{person.Phone}' (DoctorID = {doc.DoctorID}, PersonID = {person.PersonID})");
                    return ServiceResult.Failure($"Phone '{person.Phone}' belongs to another person.", enServiceErrorType.Conflict);
                }

                doc.PersonID = person.PersonID;
                doc.LicenseNumber = cleanLicense;

                bool updated = await _repo.UpdateDoctor(doc, person, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Doctor with ID {doc.DoctorID} was not found or could not be updated"),
                        $"DoctorService.UpdateDoctor: Repository returned false for DoctorID = {doc.DoctorID}");
                    return ServiceResult.Failure($"Doctor with ID {doc.DoctorID} was not found or could not be updated.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorService.UpdateDoctor(DoctorID = {doc.DoctorID}) Failed");
                return ServiceResult.Failure("An unexpected error occurred while updating the doctor.", enServiceErrorType.Unexpected);
            }
        }
        public async Task<ServiceResult> DeleteDoctor(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doctorID), "DoctorID must be greater than zero"),
                    $"DoctorService.DeleteDoctor: Invalid DoctorID = {doctorID}");
                return ServiceResult.Failure("Doctor ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                Doctor? existingDoctor = await _repo.GetDoctorByID(doctorID, ct);
                if (existingDoctor == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Doctor with ID {doctorID} was not found"),
                        $"DoctorService.DeleteDoctor: DoctorID = {doctorID} not found");
                    return ServiceResult.Failure($"Doctor with ID {doctorID} was not found.", enServiceErrorType.NotFound);
                }

                bool deleted = await _repo.DeleteDoctor(doctorID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to delete Doctor with ID {doctorID}"),
                        $"DoctorService.DeleteDoctor: Repository returned false for DoctorID = {doctorID}");
                    return ServiceResult.Failure($"Failed to delete doctor with ID {doctorID}.", enServiceErrorType.Unexpected);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorService.DeleteDoctor(DoctorID = {doctorID}) Failed");
                return ServiceResult.Failure("An unexpected error occurred while deleting the doctor.", enServiceErrorType.Unexpected);
            }
        }
    }
}