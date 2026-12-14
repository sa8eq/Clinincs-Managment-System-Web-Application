using CMSEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMSData.Repos.Invoices
{
    public class InvoiceRepo
    {
        private readonly CMSDbContext _dbcontext;
        private readonly clsConsoleLogger _logger;

        public InvoiceRepo(CMSDbContext dbcontext, clsConsoleLogger logger)
        {
            _dbcontext = dbcontext;
            _logger = logger;
        }

        public async Task<int> AddNewInvoice(Invoice invoice, CancellationToken ct = default)
        {
            if (invoice == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(invoice)),
                    "Invoice object is null in InvoiceRepo.AddNewInvoice");
                return -1;
            }

            if (invoice.TotalAmount < 0 || invoice.InsuranceCoveredAmount < 0 || invoice.PatientShareAmount < 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoice), "Invoice amounts cannot be negative."),
                    $"Invalid amounts in InvoiceRepo.AddNewInvoice (Total = {invoice.TotalAmount}, Insurance = {invoice.InsuranceCoveredAmount}, PatientShare = {invoice.PatientShareAmount})");
                return -1;
            }

            try
            {
                invoice.VisitID = invoice.VisitID.HasValue && invoice.VisitID.Value > 0 ? invoice.VisitID : null;
                invoice.AppointmentID = invoice.AppointmentID.HasValue && invoice.AppointmentID.Value > 0 ? invoice.AppointmentID : null;
                invoice.PaymentStatus = string.IsNullOrWhiteSpace(invoice.PaymentStatus) ? null : invoice.PaymentStatus.Trim();

                await _dbcontext.Invoices.AddAsync(invoice, ct);
                await _dbcontext.SaveChangesAsync(ct);

                return invoice.InvoiceID > 0 ? invoice.InvoiceID : -1;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in InvoiceRepo.AddNewInvoice");
                return -1;
            }
        }

        public async Task<bool> UpdateInvoice(Invoice invoice, CancellationToken ct = default)
        {
            if (invoice == null || invoice.InvoiceID <= 0)
            {
                _logger.LogToConsole(
                    invoice == null
                        ? new ArgumentNullException(nameof(invoice))
                        : new ArgumentOutOfRangeException(nameof(invoice.InvoiceID), invoice.InvoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid Invoice data in InvoiceRepo.UpdateInvoice (InvoiceID = {invoice?.InvoiceID})");
                return false;
            }

            if (invoice.TotalAmount < 0 || invoice.InsuranceCoveredAmount < 0 || invoice.PatientShareAmount < 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoice), "Invoice amounts cannot be negative."),
                    $"Invalid amounts in InvoiceRepo.UpdateInvoice (InvoiceID = {invoice.InvoiceID})");
                return false;
            }

            try
            {
                Invoice? existing = await _dbcontext.Invoices
                    .FirstOrDefaultAsync(i => i.InvoiceID == invoice.InvoiceID, ct);

                if (existing == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Invoice with ID {invoice.InvoiceID} was not found."),
                        $"Invoice not found in InvoiceRepo.UpdateInvoice (InvoiceID = {invoice.InvoiceID})");
                    return false;
                }

                existing.VisitID = invoice.VisitID.HasValue && invoice.VisitID.Value > 0 ? invoice.VisitID : null;
                existing.AppointmentID = invoice.AppointmentID.HasValue && invoice.AppointmentID.Value > 0 ? invoice.AppointmentID : null;
                existing.TotalAmount = invoice.TotalAmount;
                existing.InsuranceCoveredAmount = invoice.InsuranceCoveredAmount;
                existing.PatientShareAmount = invoice.PatientShareAmount;
                existing.PaymentStatus = string.IsNullOrWhiteSpace(invoice.PaymentStatus) ? null : invoice.PaymentStatus.Trim();

                return await _dbcontext.SaveChangesAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceRepo.UpdateInvoice (InvoiceID = {invoice.InvoiceID})");
                return false;
            }
        }

        public async Task<bool> DeleteInvoice(int invoiceID, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoiceRepo.DeleteInvoice (InvoiceID = {invoiceID})");
                return false;
            }

            await using var transaction = await _dbcontext.Database.BeginTransactionAsync(ct);

            try
            {
                await _dbcontext.InvoiceDetails
                    .Where(d => d.InvoiceID == invoiceID)
                    .ExecuteDeleteAsync(ct);

                int deletedInvoices = await _dbcontext.Invoices
                    .Where(i => i.InvoiceID == invoiceID)
                    .ExecuteDeleteAsync(ct);

                if (deletedInvoices == 0)
                {
                    await transaction.RollbackAsync(ct);
                    return false;
                }

                await transaction.CommitAsync(ct);
                return true;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                try
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                }
                catch
                {
                    // Ignore rollback failure and log original exception
                }

                _logger.LogToConsole(ex, $"Error in InvoiceRepo.DeleteInvoice (InvoiceID = {invoiceID})");
                return false;
            }
        }

        public async Task<Invoice?> GetInvoiceByID(int invoiceID, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoiceRepo.GetInvoiceByID (InvoiceID = {invoiceID})");
                return null;
            }

            try
            {
                return await _dbcontext.Invoices
                    .Include(i => i.Appointment)
                        .ThenInclude(a => a!.Patient)
                        .ThenInclude(a => a.Person)
                    .Include(i => i.Visit)
                    .Include(i => i.InvoiceDetails)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(i => i.InvoiceID == invoiceID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceRepo.GetInvoiceByID (InvoiceID = {invoiceID})");
                return null;
            }
        }

        public async Task<Invoice?> GetInvoiceByAppointmentID(int appointmentID, CancellationToken ct = default)
        {
            if (appointmentID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(appointmentID), appointmentID, "AppointmentID must be greater than zero."),
                    $"Invalid AppointmentID in InvoiceRepo.GetInvoiceByAppointmentID (AppointmentID = {appointmentID})");
                return null;
            }

            try
            {
                return await _dbcontext.Invoices
                    .Include(i => i.Appointment)
                        .ThenInclude(a => a!.Patient)
                        .ThenInclude(a => a.Person)
                    .Include(i => i.Visit)
                    .Include(i => i.InvoiceDetails)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(i => i.AppointmentID == appointmentID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceRepo.GetInvoiceByAppointmentID (AppointmentID = {appointmentID})");
                return null;
            }
        }

        public async Task<List<Invoice>?> GetAllInvoices(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.Invoices
                    .Include(i => i.Appointment)
                        .ThenInclude(a => a!.Patient)
                        .ThenInclude(a => a.Person)
                    .Include(i => i.Visit)
                    .Include(i => i.InvoiceDetails)
                    .AsNoTracking()
                    .ToListAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in InvoiceRepo.GetAllInvoices");
                return null;
            }
        }

        public async Task<bool> UpdatePaymentStatus(int invoiceID, string paymentStatus, CancellationToken ct = default)
        {
            if (invoiceID <= 0 || string.IsNullOrWhiteSpace(paymentStatus))
            {
                _logger.LogToConsole(
                    invoiceID <= 0
                        ? new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero.")
                        : new ArgumentException("PaymentStatus cannot be null or empty.", nameof(paymentStatus)),
                    $"Invalid parameters in InvoiceRepo.UpdatePaymentStatus (InvoiceID = {invoiceID})");
                return false;
            }

            try
            {
                string cleanStatus = paymentStatus.Trim();
                int rowsAffected = await _dbcontext.Invoices
                    .Where(i => i.InvoiceID == invoiceID)
                    .ExecuteUpdateAsync(s => s.SetProperty(i => i.PaymentStatus, cleanStatus), ct);

                return rowsAffected > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceRepo.UpdatePaymentStatus (InvoiceID = {invoiceID})");
                return false;
            }
        }
    }
}