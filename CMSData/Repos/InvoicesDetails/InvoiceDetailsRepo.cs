using CMSEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.InvoicesDetails
{
    public class InvoiceDetailsRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public InvoiceDetailsRepo(CMSDbContext dbcontext, clsConsoleLogger logger)
        {
            _dbcontext = dbcontext;
            _logger = logger;
        }

        public async Task<int> AddNewInvoiceDetail(InvoiceDetail inD, CancellationToken ct = default)
        {
            if (inD == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(inD)),
                    "InvoiceDetail object is null in InvoiceDetailsRepo.AddNewInvoiceDetail");
                return -1;
            }

            if (inD.InvoiceID <= 0 || inD.ServiceID <= 0 || inD.Price < 0 || inD.LineTotal < 0 || inD.Quantity < 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(inD), "InvoiceID and ServiceID must be greater than zero, and Quantity, Price, and LineTotal cannot be negative."),
                    $"Invalid values in InvoiceDetailsRepo.AddNewInvoiceDetail (InvoiceID = {inD.InvoiceID}, ServiceID = {inD.ServiceID}, Quantity = {inD.Quantity}, Price = {inD.Price}, LineTotal = {inD.LineTotal})");
                return -1;
            }

            try
            {
                await _dbcontext.InvoiceDetails.AddAsync(inD, ct);
                await _dbcontext.SaveChangesAsync(ct);

                return inD.InvoiceDetailID > 0 ? inD.InvoiceDetailID : -1;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in InvoiceDetailsRepo.AddNewInvoiceDetail");
                return -1;
            }
        }

        public async Task<bool> UpdateInvoiceDetail(InvoiceDetail inD, CancellationToken ct = default)
        {
            if (inD == null || inD.InvoiceDetailID <= 0 || inD.InvoiceID <= 0 || inD.ServiceID <= 0)
            {
                _logger.LogToConsole(
                    inD == null
                        ? new ArgumentNullException(nameof(inD))
                        : new ArgumentOutOfRangeException(nameof(inD), "InvoiceDetailID, InvoiceID, and ServiceID must be greater than zero."),
                    $"Invalid InvoiceDetail data in InvoiceDetailsRepo.UpdateInvoiceDetail (InvoiceDetailID = {inD?.InvoiceDetailID})");
                return false;
            }

            if (inD.Price < 0 || inD.LineTotal < 0 || inD.Quantity < 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(inD), "Quantity, Price, and LineTotal cannot be negative."),
                    $"Invalid amounts in InvoiceDetailsRepo.UpdateInvoiceDetail (InvoiceDetailID = {inD.InvoiceDetailID})");
                return false;
            }

            try
            {
                InvoiceDetail? existing = await _dbcontext.InvoiceDetails
                    .FirstOrDefaultAsync(i => i.InvoiceDetailID == inD.InvoiceDetailID, ct);

                if (existing == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"InvoiceDetail with ID {inD.InvoiceDetailID} was not found."),
                        $"InvoiceDetail not found in InvoiceDetailsRepo.UpdateInvoiceDetail (InvoiceDetailID = {inD.InvoiceDetailID})");
                    return false;
                }

                existing.ServiceID = inD.ServiceID;
                existing.Quantity = inD.Quantity;
                existing.Price = inD.Price;
                existing.LineTotal = inD.LineTotal;

                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceDetailsRepo.UpdateInvoiceDetail (InvoiceDetailID = {inD.InvoiceDetailID})");
                return false;
            }
        }

        public async Task<bool> DeleteInvoiceDetail(int invoicedetailID, CancellationToken ct = default)
        {
            if (invoicedetailID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoicedetailID), invoicedetailID, "InvoiceDetailID must be greater than zero."),
                    $"Invalid InvoiceDetailID in InvoiceDetailsRepo.DeleteInvoiceDetail (InvoiceDetailID = {invoicedetailID})");
                return false;
            }

            try
            {
                return await _dbcontext.InvoiceDetails
                    .Where(i => i.InvoiceDetailID == invoicedetailID)
                    .ExecuteDeleteAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceDetailsRepo.DeleteInvoiceDetail (InvoiceDetailID = {invoicedetailID})");
                return false;
            }
        }

        public async Task<bool> DeleteInvoiceDetailsByInvoiceID(int invoiceID, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoiceDetailsRepo.DeleteInvoiceDetailsByInvoiceID (InvoiceID = {invoiceID})");
                return false;
            }

            try
            {
                return await _dbcontext.InvoiceDetails
                    .Where(i => i.InvoiceID == invoiceID)
                    .ExecuteDeleteAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceDetailsRepo.DeleteInvoiceDetailsByInvoiceID (InvoiceID = {invoiceID})");
                return false;
            }
        }

        public async Task<List<InvoiceDetail>?> GetInvoiceDetailsByInvoiceID(int invoiceID, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoiceDetailsRepo.GetInvoiceDetailsByInvoiceID (InvoiceID = {invoiceID})");
                return null;
            }

            try
            {
                return await _dbcontext.InvoiceDetails
                    .Where(i => i.InvoiceID == invoiceID)
                    .AsNoTracking()
                    .Include(i => i.Service)
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceDetailsRepo.GetInvoiceDetailsByInvoiceID (InvoiceID = {invoiceID})");
                return null;
            }
        }

        public async Task<List<InvoiceDetail>?> GetAllInvoiceDetails(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.InvoiceDetails
                    .AsNoTracking()
                    .Include(i => i.Service)
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in InvoiceDetailsRepo.GetAllInvoiceDetails");
                return null;
            }
        }
    }
}