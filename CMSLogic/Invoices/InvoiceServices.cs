using CMSData.Repos.Invoices;
using CMSData.Repos.InvoicesDetails;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.Invoices
{
    public class InvoiceServices
    {
        private readonly InvoiceRepo _repo;
        private readonly clsConsoleLogger _logger;

        public InvoiceServices(InvoiceRepo repo, InvoiceDetailsRepo invRepo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<int> AddNewInvoice(Invoice invoice, CancellationToken ct = default)
        {
            if (invoice == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(invoice)),
                    "Invoice object is null in InvoiceServices.AddNewInvoice");
                return -1;
            }

            if (!ValidateOptionalIds(invoice, "AddNewInvoice") || !ValidateFinancialAndStatus(invoice, "AddNewInvoice"))
            {
                return -1;
            }

            try
            {
                return await _repo.AddNewInvoice(invoice, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in InvoiceServices.AddNewInvoice");
                return -1;
            }
        }

        public async Task<bool> UpdateInvoice(Invoice invoice, CancellationToken ct = default)
        {
            if (invoice == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(invoice)),
                    "Invoice object is null in InvoiceServices.UpdateInvoice");
                return false;
            }

            if (invoice.InvoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoice.InvoiceID), invoice.InvoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoiceServices.UpdateInvoice (InvoiceID = {invoice.InvoiceID})");
                return false;
            }

            if (!ValidateFinancialAndStatus(invoice, "UpdateInvoice"))
            {
                return false;
            }

            try
            {
                return await _repo.UpdateInvoice(invoice, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceServices.UpdateInvoice (InvoiceID = {invoice.InvoiceID})");
                return false;
            }
        }

        public async Task<bool> DeleteInvoice(int invoiceID, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoiceServices.DeleteInvoice (InvoiceID = {invoiceID})");
                return false;
            }

            try
            {
                return await _repo.DeleteInvoice(invoiceID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceServices.DeleteInvoice (InvoiceID = {invoiceID})");
                return false;
            }
        }

        public async Task<Invoice?> GetInvoiceByID(int invoiceID, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoiceServices.GetInvoiceByID (InvoiceID = {invoiceID})");
                return null;
            }

            try
            {
                return await _repo.GetInvoiceByID(invoiceID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceServices.GetInvoiceByID (InvoiceID = {invoiceID})");
                return null;
            }
        }

        public async Task<Invoice?> GetInvoiceByAppointmentID(int appointmentID, CancellationToken ct = default)
        {
            if (appointmentID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(appointmentID), appointmentID, "AppointmentID must be greater than zero."),
                    $"Invalid AppointmentID in InvoiceServices.GetInvoiceByAppointmentID (AppointmentID = {appointmentID})");
                return null;
            }

            try
            {
                return await _repo.GetInvoiceByAppointmentID(appointmentID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceServices.GetInvoiceByAppointmentID (AppointmentID = {appointmentID})");
                return null;
            }
        }

        public async Task<List<Invoice>?> GetAllInvoices(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllInvoices(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in InvoiceServices.GetAllInvoices");
                return null;
            }
        }

        public async Task<bool> UpdatePaymentStatus(int invoiceID, string paymentStatus, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoiceServices.UpdatePaymentStatus (InvoiceID = {invoiceID})");
                return false;
            }

            if (string.IsNullOrWhiteSpace(paymentStatus) || paymentStatus.Length > 20)
            {
                _logger.LogToConsole(
                    new ArgumentException("PaymentStatus is required and must be 20 characters or fewer.", nameof(paymentStatus)),
                    $"Invalid PaymentStatus in InvoiceServices.UpdatePaymentStatus (InvoiceID = {invoiceID}, PaymentStatus = {paymentStatus})");
                return false;
            }

            try
            {
                return await _repo.UpdatePaymentStatus(invoiceID, paymentStatus, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceServices.UpdatePaymentStatus (InvoiceID = {invoiceID})");
                return false;
            }
        }

        private bool ValidateOptionalIds(Invoice invoice, string methodName)
        {
            if (invoice.VisitID.HasValue && invoice.VisitID.Value <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoice.VisitID), invoice.VisitID, "VisitID must be greater than zero when provided."),
                    $"Invalid VisitID in InvoiceServices.{methodName} (VisitID = {invoice.VisitID})");
                return false;
            }

            if (invoice.AppointmentID.HasValue && invoice.AppointmentID.Value <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoice.AppointmentID), invoice.AppointmentID, "AppointmentID must be greater than zero when provided."),
                    $"Invalid AppointmentID in InvoiceServices.{methodName} (AppointmentID = {invoice.AppointmentID})");
                return false;
            }

            return true;
        }

        private bool ValidateFinancialAndStatus(Invoice invoice, string methodName)
        {
            if (invoice.TotalAmount < 0 || invoice.InsuranceCoveredAmount < 0 || invoice.PatientShareAmount < 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoice), "Monetary amounts cannot be negative."),
                    $"Negative amount in InvoiceServices.{methodName} (Total = {invoice.TotalAmount}, Insurance = {invoice.InsuranceCoveredAmount}, Patient = {invoice.PatientShareAmount})");
                return false;
            }

            if (invoice.InsuranceCoveredAmount + invoice.PatientShareAmount != invoice.TotalAmount)
            {
                _logger.LogToConsole(
                    new ArgumentException($"InsuranceCoveredAmount ({invoice.InsuranceCoveredAmount}) + PatientShareAmount ({invoice.PatientShareAmount}) must equal TotalAmount ({invoice.TotalAmount})."),
                    $"Amount mismatch in InvoiceServices.{methodName} (InvoiceID = {invoice.InvoiceID})");
                return false;
            }

            if (!string.IsNullOrEmpty(invoice.PaymentStatus) && invoice.PaymentStatus.Length > 20)
            {
                _logger.LogToConsole(
                    new ArgumentException("PaymentStatus cannot exceed 20 characters.", nameof(invoice.PaymentStatus)),
                    $"PaymentStatus length exceeded in InvoiceServices.{methodName} (PaymentStatus = {invoice.PaymentStatus})");
                return false;
            }

            return true;
        }
    }
}