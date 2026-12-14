using CMSData.Repos.InsuranceCompany;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.InsuranceCompany
{
    public class InsuranceCompanyServices
    {
        private readonly InsuranceCompanyRepo _repo;
        private readonly clsConsoleLogger _logger;

        public InsuranceCompanyServices(InsuranceCompanyRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<CMSEntities.InsuranceCompany?> GetInsuranceCompanyByID(int insuranceCompanyID, CancellationToken ct = default)
        {
            if (insuranceCompanyID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid InsuranceCompanyID", nameof(insuranceCompanyID)),
                    $"InsuranceCompanyServices.GetInsuranceCompanyByID: Validation failed (InsuranceCompanyID = {insuranceCompanyID})");
                return null;
            }

            try
            {
                return await _repo.GetInsuranceCompanyByID(insuranceCompanyID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.GetInsuranceCompanyByID(InsuranceCompanyID = {insuranceCompanyID}) Failed");
                return null;
            }
        }

        public async Task<int> AddNewInsuranceCompany(CMSEntities.InsuranceCompany company, CancellationToken ct = default)
        {
            if (company == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(company), "InsuranceCompany object is null"),
                    "InsuranceCompanyServices.AddNewInsuranceCompany: Validation failed (company is null)");
                return -1;
            }

            if (!TryValidateAndNormalizeCompanyFields(company, nameof(AddNewInsuranceCompany)))
            {
                return -1;
            }

            try
            {
                if (await IsInsuranceCompanyExistsByEmail(company.ContactEmail, ct))
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Duplicate insurance company email"),
                        $"InsuranceCompanyServices.AddNewInsuranceCompany: Duplicate email (ContactEmail = '{company.ContactEmail}')");
                    return -1;
                }

                if (await IsInsuranceCompanyExistsByPhone(company.ContactPhone, ct))
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Duplicate insurance company phone"),
                        $"InsuranceCompanyServices.AddNewInsuranceCompany: Duplicate phone (ContactPhone = '{company.ContactPhone}')");
                    return -1;
                }

                if (await IsInsuranceCompanyExistsByName(company.CompanyName, ct))
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Duplicate insurance company name"),
                        $"InsuranceCompanyServices.AddNewInsuranceCompany: Duplicate name (CompanyName = '{company.CompanyName}')");
                    return -1;
                }

                return await _repo.AddNewInsuranceCompany(company, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.AddNewInsuranceCompany Failed (CompanyName = '{company.CompanyName}')");
                return -1;
            }
        }

        private bool TryValidateAndNormalizeCompanyFields(CMSEntities.InsuranceCompany company, string operationName)
        {
            string normalizedName = company.CompanyName?.Trim() ?? string.Empty;
            string normalizedEmail = company.ContactEmail?.Trim() ?? string.Empty;
            string normalizedPhone = company.ContactPhone?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(normalizedName) ||
                string.IsNullOrWhiteSpace(normalizedEmail) ||
                string.IsNullOrWhiteSpace(normalizedPhone))
            {
                _logger.LogToConsole(
                    new ArgumentException("Required insurance company fields are missing"),
                    $"InsuranceCompanyServices.{operationName}: Validation failed (CompanyName = '{normalizedName}', ContactEmail = '{normalizedEmail}', ContactPhone = '{normalizedPhone}')");
                return false;
            }

            if (normalizedName.Length > 100 || normalizedPhone.Length > 20 || normalizedEmail.Length > 50)
            {
                _logger.LogToConsole(
                    new ArgumentException("One or more insurance company fields exceed maximum allowed length."),
                    $"InsuranceCompanyServices.{operationName}: Length validation failed (NameLen = {normalizedName.Length}, PhoneLen = {normalizedPhone.Length}, EmailLen = {normalizedEmail.Length})");
                return false;
            }

            decimal roundedCoverage = Math.Round(company.CoveragePercentage, 2, MidpointRounding.AwayFromZero);
            if (roundedCoverage < 0m || roundedCoverage > 100m)
            {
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

        public async Task<bool> UpdateInsuranceCompany(CMSEntities.InsuranceCompany company, CancellationToken ct = default)
        {
            if (company == null || company.InsuranceCompanyID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid company or InsuranceCompanyID", nameof(company)),
                    $"InsuranceCompanyServices.UpdateInsuranceCompany: Validation failed (InsuranceCompanyID = {company?.InsuranceCompanyID})");
                return false;
            }

            if (!TryValidateAndNormalizeCompanyFields(company, nameof(UpdateInsuranceCompany)))
            {
                return false;
            }

            try
            {
                CMSEntities.InsuranceCompany? existingCompany = await GetInsuranceCompanyByID(company.InsuranceCompanyID, ct);
                if (existingCompany == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"InsuranceCompany with ID {company.InsuranceCompanyID} was not found"),
                        $"InsuranceCompanyServices.UpdateInsuranceCompany: InsuranceCompanyID = {company.InsuranceCompanyID} not found");
                    return false;
                }

                if (!string.Equals(existingCompany.CompanyName, company.CompanyName, StringComparison.OrdinalIgnoreCase))
                {
                    bool duplicateName = await IsInsuranceCompanyExistsByName(company.CompanyName, ct);
                    if (duplicateName)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"Company name '{company.CompanyName}' already exists"),
                            $"InsuranceCompanyServices.UpdateInsuranceCompany: Duplicate CompanyName = '{company.CompanyName}' for InsuranceCompanyID = {company.InsuranceCompanyID}");
                        return false;
                    }
                }

                if (!string.Equals(existingCompany.ContactEmail, company.ContactEmail, StringComparison.OrdinalIgnoreCase))
                {
                    bool duplicateEmail = await IsInsuranceCompanyExistsByEmail(company.ContactEmail, ct);
                    if (duplicateEmail)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"Email '{company.ContactEmail}' already exists"),
                            $"InsuranceCompanyServices.UpdateInsuranceCompany: Duplicate ContactEmail = '{company.ContactEmail}' for InsuranceCompanyID = {company.InsuranceCompanyID}");
                        return false;
                    }
                }

                if (!string.Equals(existingCompany.ContactPhone, company.ContactPhone, StringComparison.OrdinalIgnoreCase))
                {
                    bool duplicatePhone = await IsInsuranceCompanyExistsByPhone(company.ContactPhone, ct);
                    if (duplicatePhone)
                    {
                        _logger.LogToConsole(
                            new InvalidOperationException($"Phone '{company.ContactPhone}' already exists"),
                            $"InsuranceCompanyServices.UpdateInsuranceCompany: Duplicate ContactPhone = '{company.ContactPhone}' for InsuranceCompanyID = {company.InsuranceCompanyID}");
                        return false;
                    }
                }

                bool updated = await _repo.UpdateInsuranceCompany(company, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to update InsuranceCompany with ID {company.InsuranceCompanyID}"),
                        $"InsuranceCompanyServices.UpdateInsuranceCompany: Repository returned false for InsuranceCompanyID = {company.InsuranceCompanyID}");
                }

                return updated;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"InsuranceCompanyServices.UpdateInsuranceCompany(InsuranceCompanyID = {company.InsuranceCompanyID}) Failed");
                return false;
            }
        }

        public async Task<bool> DeleteInsuranceCompany(int companyID, CancellationToken ct = default)
        {
            if (companyID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentException("Invalid companyID", nameof(companyID)),
                    $"InsuranceCompanyServices.DeleteInsuranceCompany: Validation failed (companyID = {companyID})");
                return false;
            }

            try
            {
                var existingCompany = await GetInsuranceCompanyByID(companyID, ct);
                if (existingCompany == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"InsuranceCompany with ID {companyID} was not found"),
                        $"InsuranceCompanyServices.DeleteInsuranceCompany: Company not found (companyID = {companyID})");
                    return false;
                }

                // TODO: Check relations (e.g., patients/claims linked to this company) if handled in service before DB FK constraint
                return await _repo.DeleteInsuranceCompany(companyID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.DeleteInsuranceCompany(companyID = {companyID}) Failed");
                return false;
            }
        }

        public async Task<List<CMSEntities.InsuranceCompany>?> GetAllInsuranceCompanies(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllInsuranceCompanies(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "[UnexpectedError] InsuranceCompanyServices.GetAllInsuranceCompanies Failed");
                return null;
            }
        }

        public async Task<CMSEntities.InsuranceCompany?> GetInsuranceCompanyByName(string companyName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(companyName))
            {
                _logger.LogToConsole(
                    new ArgumentException("CompanyName is null or whitespace", nameof(companyName)),
                    $"InsuranceCompanyServices.GetInsuranceCompanyByName: Validation failed (companyName = '{companyName}')");
                return null;
            }

            try
            {
                string normalizedName = companyName.Trim();
                return await _repo.GetInsuranceCompanyByName(normalizedName, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.GetInsuranceCompanyByName(companyName = '{companyName}') Failed");
                return null;
            }
        }

        public async Task<bool> IsInsuranceCompanyExistsByName(string companyName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(companyName))
            {
                _logger.LogToConsole(
                    new ArgumentException("CompanyName is null or whitespace", nameof(companyName)),
                    $"InsuranceCompanyServices.IsInsuranceCompanyExistsByName: Validation failed (companyName = '{companyName}')");
                return false;
            }

            try
            {
                string normalizedName = companyName.Trim();
                return await _repo.IsInsuranceCompanyExistsByName(normalizedName, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.IsInsuranceCompanyExistsByName(companyName = '{companyName}') Failed");
                return false;
            }
        }

        public async Task<bool> IsInsuranceCompanyExistsByEmail(string email, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                _logger.LogToConsole(
                    new ArgumentException("Email is null or whitespace", nameof(email)),
                    $"InsuranceCompanyServices.IsInsuranceCompanyExistsByEmail: Validation failed (email = '{email}')");
                return false;
            }

            try
            {
                string normalizedEmail = email.Trim();
                return await _repo.IsInsuranceCompanyExistsByEmail(normalizedEmail, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.IsInsuranceCompanyExistsByEmail(email = '{email}') Failed");
                return false;
            }
        }

        public async Task<bool> IsInsuranceCompanyExistsByPhone(string phone, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                _logger.LogToConsole(
                    new ArgumentException("Phone is null or whitespace", nameof(phone)),
                    $"InsuranceCompanyServices.IsInsuranceCompanyExistsByPhone: Validation failed (phone = '{phone}')");
                return false;
            }

            try
            {
                string normalizedPhone = phone.Trim();
                return await _repo.IsInsuranceCompanyExistsByPhone(normalizedPhone, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyServices.IsInsuranceCompanyExistsByPhone(phone = '{phone}') Failed");
                return false;
            }
        }
    }
}