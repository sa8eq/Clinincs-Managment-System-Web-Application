using CMSEntities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.InsuranceCompany
{
    public class InsuranceCompanyRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public InsuranceCompanyRepo(CMSDbContext dbcontext, clsConsoleLogger logger)
        {
            _dbcontext = dbcontext;
            _logger = logger;
        }

        public async Task<CMSEntities.InsuranceCompany?> GetInsuranceCompanyByID(int insuranceCompanyID, CancellationToken ct = default)
        {
            if (insuranceCompanyID <= 0)
            {
                return null;
            }
            try
            {
                return await _dbcontext.InsuranceCompanies.AsNoTracking().FirstOrDefaultAsync(i => i.InsuranceCompanyID == insuranceCompanyID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyRepo.GetInsuranceCompanyByID(InsuranceCompanyID = {insuranceCompanyID}) Failed");
                return null;
            }
        }
        public async Task<int> AddNewInsuranceCompany(CMSEntities.InsuranceCompany company, CancellationToken ct = default)
        {
            if (company == null)
            {
                return -1;
            }
            try
            {
                await _dbcontext.InsuranceCompanies.AddAsync(company, ct);
                await _dbcontext.SaveChangesAsync(ct);
                return company.InsuranceCompanyID > 0 ? company.InsuranceCompanyID : -1;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyRepo.AddNewInsuranceCompany(CompanyName = {company.CompanyName}) Failed");
                return -1;
            }
        }
        public async Task<bool> UpdateInsuranceCompany(CMSEntities.InsuranceCompany company, CancellationToken ct = default)
        {
            if (company == null || company.InsuranceCompanyID <= 0)
            {
                return false;
            }

            try
            {
                var existing = await _dbcontext.InsuranceCompanies
                    .FirstOrDefaultAsync(c => c.InsuranceCompanyID == company.InsuranceCompanyID, ct);

                if (existing == null)
                {
                    return false;
                }

                existing.ContactPhone = company.ContactPhone;
                existing.ContactEmail = company.ContactEmail;
                existing.CoveragePercentage = company.CoveragePercentage;

                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyRepo.UpdateInsuranceCompany(InsuranceCompanyID = {company.InsuranceCompanyID}) Failed");
                return false;
            }
        }
        public async Task<bool> DeleteInsuranceCompany(int insuranceCompanyID, CancellationToken ct = default)
        {
            if (insuranceCompanyID <= 0)
            {
                return false;
            }
            try
            {
                int rowsEffected = await _dbcontext.InsuranceCompanies.Where(i => i.InsuranceCompanyID == insuranceCompanyID).ExecuteDeleteAsync(ct);
                return rowsEffected > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyRepo.DeleteInsuranceCompany(InsuranceCompanyID = {insuranceCompanyID}) Failed");
                return false;
            }
        }
        public async Task<List<CMSEntities.InsuranceCompany>?> GetAllInsuranceCompanies(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.InsuranceCompanies.AsNoTracking().ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "[UnexpectedError] InsuranceCompanyRepo.GetAllInsuranceCompanies Failed");
                return null;
            }
        }
        public async Task<CMSEntities.InsuranceCompany?> GetInsuranceCompanyByName(string companyName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(companyName))
            {
                return null;
            }
            try
            {
                return await _dbcontext.InsuranceCompanies.AsNoTracking().FirstOrDefaultAsync(i => i.CompanyName == companyName, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyRepo.GetInsuranceCompanyByName(CompanyName = {companyName}) Failed");
                return null;
            }
        }
        public async Task<bool> IsInsuranceCompanyExistsByName(string companyName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(companyName))
            {
                return false;
            }
            try
            {
                return await _dbcontext.InsuranceCompanies.AsNoTracking().AnyAsync(i => i.CompanyName == companyName, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyRepo.IsInsuranceCompanyExistsByName(CompanyName = {companyName}) Failed");
                return false;
            }
        }
        public async Task<bool> IsInsuranceCompanyExistsByEmail(string email, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }
            try
            {
                return await _dbcontext.InsuranceCompanies.AsNoTracking().AnyAsync(i => i.ContactEmail == email, ct);

            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyRepo.IsInsuranceCompanyExistsByEmail(Email = {email}) Failed");
                return false;
            }
        }
        public async Task<bool> IsInsuranceCompanyExistsByPhone(string phone, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return false;
            }
            try
            {
                return await _dbcontext.InsuranceCompanies.AsNoTracking().AnyAsync(i => i.ContactPhone == phone, ct);

            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"[UnexpectedError] InsuranceCompanyRepo.IsInsuranceCompanyExistsByPhone(Phone = {phone}) Failed");
                return false;
            }
        }
    }
}