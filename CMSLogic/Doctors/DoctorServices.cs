using CMSData.Repos.Doctors;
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
        private readonly clsConsoleLogger _logger;

        public DoctorServices(DoctorRepo repo, clsConsoleLogger logger)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<Doctor?> GetDoctorByID(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doctorID), "DoctorID must be greater than zero"),
                    $"DoctorService.GetDoctorByID: Invalid DoctorID = {doctorID}");
                return null;
            }

            try
            {
                Doctor? doctor = await _repo.GetDoctorByID(doctorID, ct);
                if (doctor == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Doctor with ID {doctorID} was not found"),
                        $"DoctorService.GetDoctorByID: DoctorID = {doctorID} not found");
                }
                return doctor;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorService.GetDoctorByID(DoctorID = {doctorID}) Failed");
                return null;
            }
        }

        public async Task<Doctor?> GetDoctorByLicenseNumber(string licenseNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(licenseNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("LicenseNumber cannot be null or whitespace", nameof(licenseNumber)),
                    "DoctorService.GetDoctorByLicenseNumber: Invalid LicenseNumber");
                return null;
            }

            string cleanLicense = licenseNumber.Trim();
            if (cleanLicense.Length > MaxLicenseNumberLength)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(licenseNumber), $"LicenseNumber cannot exceed {MaxLicenseNumberLength} characters"),
                    $"DoctorService.GetDoctorByLicenseNumber: License exceeds {MaxLicenseNumberLength} chars");
                return null;
            }

            try
            {
                Doctor? doctor = await _repo.GetDoctorByLicenseNumber(cleanLicense, ct);
                if (doctor == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Doctor with license '{cleanLicense}' was not found"),
                        $"DoctorService.GetDoctorByLicenseNumber: License = '{cleanLicense}' not found");
                }
                return doctor;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorService.GetDoctorByLicenseNumber(License = {cleanLicense}) Failed");
                return null;
            }
        }

        public async Task<List<DoctorsListDTO>?> GetAllDoctors(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllDoctors(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "DoctorService.GetAllDoctors Failed");
                return null;
            }
        }

        public async Task<bool> IsDoctorExistsByLicenseNumber(string licenseNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(licenseNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("LicenseNumber cannot be null or whitespace", nameof(licenseNumber)),
                    "DoctorService.IsDoctorExistsByLicenseNumber: Invalid LicenseNumber");
                return false;
            }

            string cleanLicense = licenseNumber.Trim();
            if (cleanLicense.Length > MaxLicenseNumberLength)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(licenseNumber), $"LicenseNumber cannot exceed {MaxLicenseNumberLength} characters"),
                    $"DoctorService.IsDoctorExistsByLicenseNumber: License exceeds {MaxLicenseNumberLength} chars");
                return false;
            }

            try
            {
                return await _repo.IsDoctorExistsByLicenseNumber(cleanLicense, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorService.IsDoctorExistsByLicenseNumber(License = {cleanLicense}) Failed");
                return false;
            }
        }

        public async Task<int> AddNewDoctor(Doctor doc, CancellationToken ct = default)
        {
            if (doc == null ||
                doc.PersonID <= 0 ||
                doc.SpecialtyID <= 0 ||
                string.IsNullOrWhiteSpace(doc.LicenseNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid Doctor data"),
                    $"DoctorService.AddNewDoctor: Validation failed (PersonID = {doc?.PersonID}, SpecialtyID = {doc?.SpecialtyID}, License = '{doc?.LicenseNumber}')");
                return -1;
            }

            string cleanLicense = doc.LicenseNumber.Trim();
            if (cleanLicense.Length > MaxLicenseNumberLength)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doc.LicenseNumber), $"LicenseNumber cannot exceed {MaxLicenseNumberLength} characters"),
                    $"DoctorService.AddNewDoctor: License exceeds {MaxLicenseNumberLength} chars (Length = {cleanLicense.Length})");
                return -1;
            }

            if (doc.HireDate == default)
            {
                doc.HireDate = DateTime.Today;
            }

            try
            {
                bool exists = await _repo.IsDoctorExistsByLicenseNumber(cleanLicense, ct);
                if (exists)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"License number '{cleanLicense}' already exists"),
                        $"DoctorService.AddNewDoctor: Duplicate License = '{cleanLicense}'");
                    return -2;
                }

                doc.LicenseNumber = cleanLicense;
                int newId = await _repo.AddNewDoctor(doc, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewDoctor"),
                        $"DoctorService.AddNewDoctor: Failed to insert (PersonID = {doc.PersonID}, License = '{cleanLicense}')");
                }
                return newId;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorService.AddNewDoctor(PersonID = {doc.PersonID}, License = {doc.LicenseNumber}) Failed");
                return -1;
            }
        }

        public async Task<bool> UpdateDoctor(Doctor doc, CancellationToken ct = default)
        {
            if (doc == null ||
                doc.DoctorID <= 0 ||
                doc.PersonID <= 0 ||
                doc.SpecialtyID <= 0 ||
                string.IsNullOrWhiteSpace(doc.LicenseNumber))
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid Doctor data for update"),
                    $"DoctorService.UpdateDoctor: Validation failed (DoctorID = {doc?.DoctorID}, PersonID = {doc?.PersonID}, SpecialtyID = {doc?.SpecialtyID}, License = '{doc?.LicenseNumber}')");
                return false;
            }

            string cleanLicense = doc.LicenseNumber.Trim();
            if (cleanLicense.Length > MaxLicenseNumberLength)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doc.LicenseNumber), $"LicenseNumber cannot exceed {MaxLicenseNumberLength} characters"),
                    $"DoctorService.UpdateDoctor: License exceeds {MaxLicenseNumberLength} chars (Length = {cleanLicense.Length})");
                return false;
            }

            if (doc.HireDate == default)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doc.HireDate), "HireDate cannot be default"),
                    $"DoctorService.UpdateDoctor: Invalid HireDate for DoctorID = {doc.DoctorID}");
                return false;
            }

            try
            {
                Doctor? existingDoctor = await _repo.GetDoctorByID(doc.DoctorID, ct);
                if (existingDoctor == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Doctor with ID {doc.DoctorID} was not found"),
                        $"DoctorService.UpdateDoctor: DoctorID = {doc.DoctorID} not found");
                    return false;
                }

                if (!string.Equals(existingDoctor.LicenseNumber, cleanLicense, StringComparison.OrdinalIgnoreCase))
                {
                    bool duplicateLicense = await _repo.IsDoctorExistsByLicenseNumber(cleanLicense, ct);
                    if (duplicateLicense)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"License number '{cleanLicense}' already exists"),
                            $"DoctorService.UpdateDoctor: Duplicate License = '{cleanLicense}' for DoctorID = {doc.DoctorID}");
                        return false;
                    }
                }

                doc.LicenseNumber = cleanLicense;
                bool updated = await _repo.UpdateDoctor(doc, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to update Doctor with ID {doc.DoctorID}"),
                        $"DoctorService.UpdateDoctor: Repository returned false for DoctorID = {doc.DoctorID}");
                }
                return updated;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorService.UpdateDoctor(DoctorID = {doc.DoctorID}) Failed");
                return false;
            }
        }

        public async Task<bool> DeleteDoctor(int doctorID, CancellationToken ct = default)
        {
            if (doctorID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(doctorID), "DoctorID must be greater than zero"),
                    $"DoctorService.DeleteDoctor: Invalid DoctorID = {doctorID}");
                return false;
            }

            try
            {
                Doctor? existingDoctor = await _repo.GetDoctorByID(doctorID, ct);
                if (existingDoctor == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Doctor with ID {doctorID} was not found"),
                        $"DoctorService.DeleteDoctor: DoctorID = {doctorID} not found");
                    return false;
                }

                bool deleted = await _repo.DeleteDoctor(doctorID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to delete Doctor with ID {doctorID}"),
                        $"DoctorService.DeleteDoctor: Repository returned false for DoctorID = {doctorID}");
                }
                return deleted;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"DoctorService.DeleteDoctor(DoctorID = {doctorID}) Failed");
                return false;
            }
        }
    }
}