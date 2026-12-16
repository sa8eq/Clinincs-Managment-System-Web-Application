using CMSData.Repos.InsuranceCompany;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.InsuranceCompany
{
    public class InsuranceCompanyServices
    {
        private const int MaxNameLength = 100;
        private const int MaxEmailLength = 50;
        private const int MaxPhoneLength = 20;

        private readonly InsuranceCompanyRepo _repo;
        private readonly clsConsoleLogger _logger;

        public InsuranceCompanyServices(InsuranceCompanyRepo repo, clsConsoleLogger logger)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<ServiceResult<CMSEntities.InsuranceCompany>> GetInsuranceCompanyByID(int insuranceCompanyID, CancellationToken ct = default)
        {
            if (insuranceCompanyID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid InsuranceCompanyID", nameof(insuranceCompanyID)),
                    $"InsuranceCompanyServices.GetInsuranceCompanyByID: Validation failed (InsuranceCompanyID = {insuranceCompanyID})");
                return ServiceResult<CMSEntities.InsuranceCompany>.Failure("Insurance company ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                CMSEntities.InsuranceCompany? company = await _repo.GetInsuranceCompanyByID(insuranceCompanyID, ct);
                if (company == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"InsuranceCompany with ID {insuranceCompanyID} was not found"),
                        $"InsuranceCompanyServices.GetInsuranceCompanyByID: InsuranceCompanyID = {insuranceCompanyID} not found");
                    return ServiceResult<CMSEntities.InsuranceCompany>.Failure($"Insurance company with ID {insuranceCompanyID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<CMSEntities.InsuranceCompany>.Success(company);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.GetInsuranceCompanyByID(InsuranceCompanyID = {insuranceCompanyID}) Failed");
                return ServiceResult<CMSEntities.InsuranceCompany>.Failure("An unexpected error occurred while retrieving the insurance company.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<int>> AddNewInsuranceCompany(CMSEntities.InsuranceCompany company, CancellationToken ct = default)
        {
            if (company == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(company), "InsuranceCompany object is null"),
                    "InsuranceCompanyServices.AddNewInsuranceCompany: Validation failed (company is null)");
                return ServiceResult<int>.Failure("Insurance company data is required.", enServiceErrorType.Validation);
            }

            if (!TryValidateAndNormalizeCompanyFields(company, nameof(AddNewInsuranceCompany), out string validationMessage))
            {
                return ServiceResult<int>.Failure(validationMessage, enServiceErrorType.Validation);
            }

            try
            {
                var emailCheck = await IsInsuranceCompanyExistsByEmail(company.ContactEmail, ct);
                if (!emailCheck.IsSuccess)
                    return ServiceResult<int>.Failure(emailCheck.ErrorMessage, emailCheck.ErrorType);
                if (emailCheck.Data)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Duplicate insurance company email"),
                        $"InsuranceCompanyServices.AddNewInsuranceCompany: Duplicate email (ContactEmail = '{company.ContactEmail}')");
                    return ServiceResult<int>.Failure($"An insurance company with email '{company.ContactEmail}' already exists.", enServiceErrorType.Conflict);
                }

                var phoneCheck = await IsInsuranceCompanyExistsByPhone(company.ContactPhone, ct);
                if (!phoneCheck.IsSuccess)
                    return ServiceResult<int>.Failure(phoneCheck.ErrorMessage, phoneCheck.ErrorType);
                if (phoneCheck.Data)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Duplicate insurance company phone"),
                        $"InsuranceCompanyServices.AddNewInsuranceCompany: Duplicate phone (ContactPhone = '{company.ContactPhone}')");
                    return ServiceResult<int>.Failure($"An insurance company with phone '{company.ContactPhone}' already exists.", enServiceErrorType.Conflict);
                }

                var nameCheck = await IsInsuranceCompanyExistsByName(company.CompanyName, ct);
                if (!nameCheck.IsSuccess)
                    return ServiceResult<int>.Failure(nameCheck.ErrorMessage, nameCheck.ErrorType);
                if (nameCheck.Data)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Duplicate insurance company name"),
                        $"InsuranceCompanyServices.AddNewInsuranceCompany: Duplicate name (CompanyName = '{company.CompanyName}')");
                    return ServiceResult<int>.Failure($"An insurance company with name '{company.CompanyName}' already exists.", enServiceErrorType.Conflict);
                }

                int newId = await _repo.AddNewInsuranceCompany(company, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewInsuranceCompany"),
                        $"InsuranceCompanyServices.AddNewInsuranceCompany: Failed to insert (CompanyName = '{company.CompanyName}')");
                    return ServiceResult<int>.Failure("Failed to add the insurance company.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<int>.Success(newId);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.AddNewInsuranceCompany Failed (CompanyName = '{company.CompanyName}')");
                return ServiceResult<int>.Failure("An unexpected error occurred while adding the insurance company.", enServiceErrorType.Unexpected);
            }
        }

        private bool TryValidateAndNormalizeCompanyFields(CMSEntities.InsuranceCompany company, string operationName, out string errorMessage)
        {
            errorMessage = string.Empty;

            string normalizedName = company.CompanyName?.Trim() ?? string.Empty;
            string normalizedEmail = company.ContactEmail?.Trim() ?? string.Empty;
            string normalizedPhone = company.ContactPhone?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(normalizedName) ||
                string.IsNullOrWhiteSpace(normalizedEmail) ||
                string.IsNullOrWhiteSpace(normalizedPhone))
            {
                errorMessage = "Company name, contact email, and contact phone are required.";
                _logger.LogToConsole(
                    new ArgumentException("Required insurance company fields are missing"),
                    $"InsuranceCompanyServices.{operationName}: Validation failed (CompanyName = '{normalizedName}', ContactEmail = '{normalizedEmail}', ContactPhone = '{normalizedPhone}')");
                return false;
            }

            if (normalizedName.Length > MaxNameLength || normalizedPhone.Length > MaxPhoneLength || normalizedEmail.Length > MaxEmailLength)
            {
                errorMessage = "One or more insurance company fields exceed maximum allowed length.";
                _logger.LogToConsole(
                    new ArgumentException("One or more insurance company fields exceed maximum allowed length."),
                    $"InsuranceCompanyServices.{operationName}: Length validation failed (NameLen = {normalizedName.Length}, PhoneLen = {normalizedPhone.Length}, EmailLen = {normalizedEmail.Length})");
                return false;
            }

            decimal roundedCoverage = Math.Round(company.CoveragePercentage, 2, MidpointRounding.AwayFromZero);
            if (roundedCoverage < 0m || roundedCoverage > 100m)
            {
                errorMessage = "Coverage percentage must be between 0 and 100.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(company.CoveragePercentage), company.CoveragePercentage, "CoveragePercentage must be between 0 and 100."),
                    $"InsuranceCompanyServices.{operationName}: Invalid CoveragePercentage = {company.CoveragePercentage}");
                return false;
            }

            company.CompanyName = normalizedName;
            company.ContactEmail = normalizedEmail;
            company.ContactPhone = normalizedPhone;
            company.CoveragePercentage = roundedCoverage;
            return true;
        }

        public async Task<ServiceResult> UpdateInsuranceCompany(CMSEntities.InsuranceCompany company, CancellationToken ct = default)
        {
            if (company == null || company.InsuranceCompanyID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid company or InsuranceCompanyID", nameof(company)),
                    $"InsuranceCompanyServices.UpdateInsuranceCompany: Validation failed (InsuranceCompanyID = {company?.InsuranceCompanyID})");
                return ServiceResult.Failure("Valid insurance company ID is required for update.", enServiceErrorType.Validation);
            }

            if (!TryValidateAndNormalizeCompanyFields(company, nameof(UpdateInsuranceCompany), out string validationMessage))
            {
                return ServiceResult.Failure(validationMessage, enServiceErrorType.Validation);
            }

            try
            {
                var existingResult = await GetInsuranceCompanyByID(company.InsuranceCompanyID, ct);
                if (!existingResult.IsSuccess || existingResult.Data == null)
                {
                    return ServiceResult.Failure(
                        existingResult.ErrorMessage ?? $"Insurance company with ID {company.InsuranceCompanyID} was not found.",
                        existingResult.ErrorType);
                }

                var existingCompany = existingResult.Data;

                if (!string.Equals(existingCompany.CompanyName, company.CompanyName, StringComparison.OrdinalIgnoreCase))
                {
                    var nameCheck = await IsInsuranceCompanyExistsByName(company.CompanyName, ct);
                    if (!nameCheck.IsSuccess)
                        return ServiceResult.Failure(nameCheck.ErrorMessage, nameCheck.ErrorType);
                    if (nameCheck.Data)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"Company name '{company.CompanyName}' already exists"),
                            $"InsuranceCompanyServices.UpdateInsuranceCompany: Duplicate CompanyName = '{company.CompanyName}' for InsuranceCompanyID = {company.InsuranceCompanyID}");
                        return ServiceResult.Failure($"An insurance company with name '{company.CompanyName}' already exists.", enServiceErrorType.Conflict);
                    }
                }

                if (!string.Equals(existingCompany.ContactEmail, company.ContactEmail, StringComparison.OrdinalIgnoreCase))
                {
                    var emailCheck = await IsInsuranceCompanyExistsByEmail(company.ContactEmail, ct);
                    if (!emailCheck.IsSuccess)
                        return ServiceResult.Failure(emailCheck.ErrorMessage, emailCheck.ErrorType);
                    if (emailCheck.Data)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"Email '{company.ContactEmail}' already exists"),
                            $"InsuranceCompanyServices.UpdateInsuranceCompany: Duplicate ContactEmail = '{company.ContactEmail}' for InsuranceCompanyID = {company.InsuranceCompanyID}");
                        return ServiceResult.Failure($"An insurance company with email '{company.ContactEmail}' already exists.", enServiceErrorType.Conflict);
                    }
                }

                if (!string.Equals(existingCompany.ContactPhone, company.ContactPhone, StringComparison.OrdinalIgnoreCase))
                {
                    var phoneCheck = await IsInsuranceCompanyExistsByPhone(company.ContactPhone, ct);
                    if (!phoneCheck.IsSuccess)
                        return ServiceResult.Failure(phoneCheck.ErrorMessage, phoneCheck.ErrorType);
                    if (phoneCheck.Data)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"Phone '{company.ContactPhone}' already exists"),
                            $"InsuranceCompanyServices.UpdateInsuranceCompany: Duplicate ContactPhone = '{company.ContactPhone}' for InsuranceCompanyID = {company.InsuranceCompanyID}");
                        return ServiceResult.Failure($"An insurance company with phone '{company.ContactPhone}' already exists.", enServiceErrorType.Conflict);
                    }
                }

                bool updated = await _repo.UpdateInsuranceCompany(company, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to update InsuranceCompany with ID {company.InsuranceCompanyID}"),
                        $"InsuranceCompanyServices.UpdateInsuranceCompany: Repository returned false for InsuranceCompanyID = {company.InsuranceCompanyID}");
                    return ServiceResult.Failure($"Failed to update insurance company with ID {company.InsuranceCompanyID}.", enServiceErrorType.Unexpected);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"InsuranceCompanyServices.UpdateInsuranceCompany(InsuranceCompanyID = {company.InsuranceCompanyID}) Failed");
                return ServiceResult.Failure("An unexpected error occurred while updating the insurance company.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeleteInsuranceCompany(int companyID, CancellationToken ct = default)
        {
            if (companyID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid companyID", nameof(companyID)),
                    $"InsuranceCompanyServices.DeleteInsuranceCompany: Validation failed (companyID = {companyID})");
                return ServiceResult.Failure("Insurance company ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                var existingResult = await GetInsuranceCompanyByID(companyID, ct);
                if (!existingResult.IsSuccess || existingResult.Data == null)
                {
                    return ServiceResult.Failure(
                        existingResult.ErrorMessage ?? $"Insurance company with ID {companyID} was not found.",
                        existingResult.ErrorType);
                }

                // TODO: Check relations (e.g., patients/claims linked to this company) if handled in service before DB FK constraint
                bool deleted = await _repo.DeleteInsuranceCompany(companyID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to delete InsuranceCompany with ID {companyID}"),
                        $"InsuranceCompanyServices.DeleteInsuranceCompany: Repository returned false for companyID = {companyID}");
                    return ServiceResult.Failure($"Failed to delete insurance company with ID {companyID}.", enServiceErrorType.Unexpected);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.DeleteInsuranceCompany(companyID = {companyID}) Failed");
                return ServiceResult.Failure("An unexpected error occurred while deleting the insurance company.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<CMSEntities.InsuranceCompany>>> GetAllInsuranceCompanies(CancellationToken ct = default)
        {
            try
            {
                List<CMSEntities.InsuranceCompany> companies = await _repo.GetAllInsuranceCompanies(ct);
                return ServiceResult<List<CMSEntities.InsuranceCompany>>.Success(companies);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "[UnexpectedError] InsuranceCompanyServices.GetAllInsuranceCompanies Failed");
                return ServiceResult<List<CMSEntities.InsuranceCompany>>.Failure("An unexpected error occurred while retrieving insurance companies.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<CMSEntities.InsuranceCompany>> GetInsuranceCompanyByName(string companyName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(companyName))
            {
                _logger.LogToConsole(
                    new ArgumentException("CompanyName is null or whitespace", nameof(companyName)),
                    $"InsuranceCompanyServices.GetInsuranceCompanyByName: Validation failed (companyName = '{companyName}')");
                return ServiceResult<CMSEntities.InsuranceCompany>.Failure("Company name is required.", enServiceErrorType.Validation);
            }

            try
            {
                string normalizedName = companyName.Trim();
                CMSEntities.InsuranceCompany? company = await _repo.GetInsuranceCompanyByName(normalizedName, ct);
                if (company == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"InsuranceCompany with name '{normalizedName}' was not found"),
                        $"InsuranceCompanyServices.GetInsuranceCompanyByName: CompanyName = '{normalizedName}' not found");
                    return ServiceResult<CMSEntities.InsuranceCompany>.Failure($"Insurance company with name '{normalizedName}' was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<CMSEntities.InsuranceCompany>.Success(company);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.GetInsuranceCompanyByName(companyName = '{companyName}') Failed");
                return ServiceResult<CMSEntities.InsuranceCompany>.Failure("An unexpected error occurred while retrieving the insurance company.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<bool>> IsInsuranceCompanyExistsByName(string companyName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(companyName))
            {
                _logger.LogToConsole(
                    new ArgumentException("CompanyName is null or whitespace", nameof(companyName)),
                    $"InsuranceCompanyServices.IsInsuranceCompanyExistsByName: Validation failed (companyName = '{companyName}')");
                return ServiceResult<bool>.Failure("Company name is required.", enServiceErrorType.Validation);
            }

            try
            {
                string normalizedName = companyName.Trim();
                bool exists = await _repo.IsInsuranceCompanyExistsByName(normalizedName, ct);
                return ServiceResult<bool>.Success(exists);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.IsInsuranceCompanyExistsByName(companyName = '{companyName}') Failed");
                return ServiceResult<bool>.Failure("An unexpected error occurred while checking company name existence.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<bool>> IsInsuranceCompanyExistsByEmail(string email, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                _logger.LogToConsole(
                    new ArgumentException("Email is null or whitespace", nameof(email)),
                    $"InsuranceCompanyServices.IsInsuranceCompanyExistsByEmail: Validation failed (email = '{email}')");
                return ServiceResult<bool>.Failure("Email is required.", enServiceErrorType.Validation);
            }

            try
            {
                string normalizedEmail = email.Trim();
                bool exists = await _repo.IsInsuranceCompanyExistsByEmail(normalizedEmail, ct);
                return ServiceResult<bool>.Success(exists);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.IsInsuranceCompanyExistsByEmail(email = '{email}') Failed");
                return ServiceResult<bool>.Failure("An unexpected error occurred while checking email existence.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<bool>> IsInsuranceCompanyExistsByPhone(string phone, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                _logger.LogToConsole(
                    new ArgumentException("Phone is null or whitespace", nameof(phone)),
                    $"InsuranceCompanyServices.IsInsuranceCompanyExistsByPhone: Validation failed (phone = '{phone}')");
                return ServiceResult<bool>.Failure("Phone number is required.", enServiceErrorType.Validation);
            }

            try
            {
                string normalizedPhone = phone.Trim();
                bool exists = await _repo.IsInsuranceCompanyExistsByPhone(normalizedPhone, ct);
                return ServiceResult<bool>.Success(exists);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.IsInsuranceCompanyExistsByPhone(phone = '{phone}') Failed");
                return ServiceResult<bool>.Failure("An unexpected error occurred while checking phone existence.", enServiceErrorType.Unexpected);
            }
        }
    }
}