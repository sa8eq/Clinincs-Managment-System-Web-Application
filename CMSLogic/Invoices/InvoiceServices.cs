using CMSData.Repos.Invoices;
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

        public InvoiceServices(InvoiceRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public void CalculateInvoiceAmounts(
            Invoice invoice,
            IEnumerable<InvoiceDetail>? details,
            decimal coveragePercentage = 0m)
        {
            if (invoice == null)
                throw new ArgumentNullException(nameof(invoice));

            if (coveragePercentage < 0m || coveragePercentage > 100m)
                throw new ArgumentOutOfRangeException(nameof(coveragePercentage), coveragePercentage, "Coverage percentage must be between 0 and 100.");

            decimal totalAmount = 0m;
            if (details != null)
            {
                foreach (var item in details)
                {
                    decimal price = Math.Round(item.Price, 2, MidpointRounding.AwayFromZero);
                    decimal lineTotal = item.Quantity.HasValue
                        ? Math.Round(item.Quantity.Value * price, 2, MidpointRounding.AwayFromZero)
                        : Math.Round(price, 2, MidpointRounding.AwayFromZero);

                    item.Price = price;
                    item.LineTotal = lineTotal;
                    totalAmount += lineTotal;
                }
            }

            invoice.TotalAmount = Math.Round(totalAmount, 2, MidpointRounding.AwayFromZero);
            invoice.InsuranceCoveredAmount = Math.Round(
                invoice.TotalAmount * (coveragePercentage / 100m),
                2,
                MidpointRounding.AwayFromZero);
            invoice.PatientShareAmount = Math.Round(
                invoice.TotalAmount - invoice.InsuranceCoveredAmount,
                2,
                MidpointRounding.AwayFromZero);
        }

        public async Task<ServiceResult<int>> AddNewInvoice(
            Invoice invoice,
            CancellationToken ct = default,
            IEnumerable<InvoiceDetail>? details = null,
            decimal? coveragePercentage = null)
        {
            if (invoice == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(invoice)),
                    "Invoice object is null in InvoiceServices.AddNewInvoice");
                return ServiceResult<int>.Failure("Invoice data is required.", enServiceErrorType.Validation);
            }

            try
            {
                if (coveragePercentage.HasValue || details != null)
                {
                    CalculateInvoiceAmounts(invoice, details, coveragePercentage ?? 0m);
                }

                if (invoice.InvoiceDate == default)
                {
                    _logger.LogToConsole(
                        new ArgumentException("InvoiceDate is required.", nameof(invoice.InvoiceDate)),
                        "Invalid InvoiceDate in InvoiceServices.AddNewInvoice");
                    return ServiceResult<int>.Failure("Invoice date is required.", enServiceErrorType.Validation);
                }

                if (!ValidateOptionalIds(invoice, "AddNewInvoice", out string validationError) ||
                    !ValidateFinancialAndStatus(invoice, "AddNewInvoice", out validationError))
                {
                    return ServiceResult<int>.Failure(validationError, enServiceErrorType.Validation);
                }

                if (!string.IsNullOrEmpty(invoice.PaymentStatus))
                {
                    invoice.PaymentStatus = invoice.PaymentStatus.Trim();
                }

                int newId = await _repo.AddNewInvoice(invoice, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewInvoice"),
                        "Failed to insert invoice in InvoiceServices.AddNewInvoice");
                    return ServiceResult<int>.Failure("Failed to create the invoice.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<int>.Success(newId);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                _logger.LogToConsole(ex, "Invalid calculation argument in InvoiceServices.AddNewInvoice");
                return ServiceResult<int>.Failure(ex.Message, enServiceErrorType.Validation);
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in InvoiceServices.AddNewInvoice");
                return ServiceResult<int>.Failure("An unexpected error occurred while creating the invoice.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> UpdateInvoice(
            Invoice invoice,
            CancellationToken ct = default,
            IEnumerable<InvoiceDetail>? details = null,
            decimal? coveragePercentage = null)
        {
            if (invoice == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(invoice)),
                    "Invoice object is null in InvoiceServices.UpdateInvoice");
                return ServiceResult.Failure("Invoice data is required.", enServiceErrorType.Validation);
            }

            if (invoice.InvoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoice.InvoiceID), invoice.InvoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoiceServices.UpdateInvoice (InvoiceID = {invoice.InvoiceID})");
                return ServiceResult.Failure("Invoice ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                if (coveragePercentage.HasValue || details != null)
                {
                    CalculateInvoiceAmounts(invoice, details, coveragePercentage ?? 0m);
                }

                if (invoice.InvoiceDate == default)
                {
                    _logger.LogToConsole(
                        new ArgumentException("InvoiceDate is required.", nameof(invoice.InvoiceDate)),
                        $"Invalid InvoiceDate in InvoiceServices.UpdateInvoice (InvoiceID = {invoice.InvoiceID})");
                    return ServiceResult.Failure("Invoice date is required.", enServiceErrorType.Validation);
                }

                if (!ValidateOptionalIds(invoice, "UpdateInvoice", out string validationError) ||
                    !ValidateFinancialAndStatus(invoice, "UpdateInvoice", out validationError))
                {
                    return ServiceResult.Failure(validationError, enServiceErrorType.Validation);
                }

                if (!string.IsNullOrEmpty(invoice.PaymentStatus))
                {
                    invoice.PaymentStatus = invoice.PaymentStatus.Trim();
                }

                bool updated = await _repo.UpdateInvoice(invoice, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException($"Failed to update Invoice with ID {invoice.InvoiceID}"),
                        $"InvoiceServices.UpdateInvoice: Repository returned false for InvoiceID = {invoice.InvoiceID}");
                    return ServiceResult.Failure($"Invoice with ID {invoice.InvoiceID} was not found or could not be updated.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                _logger.LogToConsole(ex, $"Invalid calculation argument in InvoiceServices.UpdateInvoice (InvoiceID = {invoice.InvoiceID})");
                return ServiceResult.Failure(ex.Message, enServiceErrorType.Validation);
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceServices.UpdateInvoice (InvoiceID = {invoice.InvoiceID})");
                return ServiceResult.Failure("An unexpected error occurred while updating the invoice.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeleteInvoice(int invoiceID, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoiceServices.DeleteInvoice (InvoiceID = {invoiceID})");
                return ServiceResult.Failure("Invoice ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                bool deleted = await _repo.DeleteInvoice(invoiceID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Invoice with ID {invoiceID} was not found or could not be deleted"),
                        $"InvoiceServices.DeleteInvoice: Repository returned false for InvoiceID = {invoiceID}");
                    return ServiceResult.Failure($"Invoice with ID {invoiceID} was not found or could not be deleted.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceServices.DeleteInvoice (InvoiceID = {invoiceID})");
                return ServiceResult.Failure("An unexpected error occurred while deleting the invoice.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<Invoice>> GetInvoiceByID(int invoiceID, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoiceServices.GetInvoiceByID (InvoiceID = {invoiceID})");
                return ServiceResult<Invoice>.Failure("Invoice ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                Invoice? invoice = await _repo.GetInvoiceByID(invoiceID, ct);
                if (invoice == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Invoice with ID {invoiceID} was not found"),
                        $"InvoiceServices.GetInvoiceByID: InvoiceID = {invoiceID} not found");
                    return ServiceResult<Invoice>.Failure($"Invoice with ID {invoiceID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Invoice>.Success(invoice);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceServices.GetInvoiceByID (InvoiceID = {invoiceID})");
                return ServiceResult<Invoice>.Failure("An unexpected error occurred while retrieving the invoice.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<Invoice>> GetInvoiceByAppointmentID(int appointmentID, CancellationToken ct = default)
        {
            if (appointmentID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(appointmentID), appointmentID, "AppointmentID must be greater than zero."),
                    $"Invalid AppointmentID in InvoiceServices.GetInvoiceByAppointmentID (AppointmentID = {appointmentID})");
                return ServiceResult<Invoice>.Failure("Appointment ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                Invoice? invoice = await _repo.GetInvoiceByAppointmentID(appointmentID, ct);
                if (invoice == null)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Invoice for AppointmentID {appointmentID} was not found"),
                        $"InvoiceServices.GetInvoiceByAppointmentID: AppointmentID = {appointmentID} not found");
                    return ServiceResult<Invoice>.Failure($"Invoice for appointment ID {appointmentID} was not found.", enServiceErrorType.NotFound);
                }

                return ServiceResult<Invoice>.Success(invoice);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceServices.GetInvoiceByAppointmentID (AppointmentID = {appointmentID})");
                return ServiceResult<Invoice>.Failure("An unexpected error occurred while retrieving the invoice.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<Invoice>>> GetAllInvoices(CancellationToken ct = default)
        {
            try
            {
                List<Invoice> invoices = await _repo.GetAllInvoices(ct);
                return ServiceResult<List<Invoice>>.Success(invoices);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in InvoiceServices.GetAllInvoices");
                return ServiceResult<List<Invoice>>.Failure("An unexpected error occurred while retrieving invoices.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> UpdatePaymentStatus(int invoiceID, string paymentStatus, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoiceServices.UpdatePaymentStatus (InvoiceID = {invoiceID})");
                return ServiceResult.Failure("Invoice ID must be greater than zero.", enServiceErrorType.Validation);
            }

            string cleanStatus = paymentStatus?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(cleanStatus) || cleanStatus.Length > 20)
            {
                _logger.LogToConsole(
                    new ArgumentException("PaymentStatus is required and must be 20 characters or fewer.", nameof(paymentStatus)),
                    $"Invalid PaymentStatus in InvoiceServices.UpdatePaymentStatus (InvoiceID = {invoiceID}, PaymentStatus = {paymentStatus})");
                return ServiceResult.Failure("Payment status is required and must be 20 characters or fewer.", enServiceErrorType.Validation);
            }

            try
            {
                bool updated = await _repo.UpdatePaymentStatus(invoiceID, cleanStatus, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"Invoice with ID {invoiceID} was not found or payment status could not be updated"),
                        $"InvoiceServices.UpdatePaymentStatus: Repository returned false for InvoiceID = {invoiceID}");
                    return ServiceResult.Failure($"Invoice with ID {invoiceID} was not found or could not be updated.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoiceServices.UpdatePaymentStatus (InvoiceID = {invoiceID})");
                return ServiceResult.Failure("An unexpected error occurred while updating the payment status.", enServiceErrorType.Unexpected);
            }
        }

        private bool ValidateOptionalIds(Invoice invoice, string methodName, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (invoice.VisitID.HasValue && invoice.VisitID.Value <= 0)
            {
                errorMessage = "Visit ID must be greater than zero when provided.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoice.VisitID), invoice.VisitID, "VisitID must be greater than zero when provided."),
                    $"Invalid VisitID in InvoiceServices.{methodName} (VisitID = {invoice.VisitID})");
                return false;
            }

            if (invoice.AppointmentID.HasValue && invoice.AppointmentID.Value <= 0)
            {
                errorMessage = "Appointment ID must be greater than zero when provided.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoice.AppointmentID), invoice.AppointmentID, "AppointmentID must be greater than zero when provided."),
                    $"Invalid AppointmentID in InvoiceServices.{methodName} (AppointmentID = {invoice.AppointmentID})");
                return false;
            }

            return true;
        }

        private bool ValidateFinancialAndStatus(Invoice invoice, string methodName, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (invoice.TotalAmount < 0 || invoice.InsuranceCoveredAmount < 0 || invoice.PatientShareAmount < 0)
            {
                errorMessage = "Monetary amounts cannot be negative.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoice), "Monetary amounts cannot be negative."),
                    $"Negative amount in InvoiceServices.{methodName} (Total = {invoice.TotalAmount}, Insurance = {invoice.InsuranceCoveredAmount}, Patient = {invoice.PatientShareAmount})");
                return false;
            }

            decimal sumOfShares = invoice.InsuranceCoveredAmount + invoice.PatientShareAmount;
            if (Math.Abs(sumOfShares - invoice.TotalAmount) > 0.01m)
            {
                errorMessage = "Insurance covered amount plus patient share amount must equal total amount.";
                _logger.LogToConsole(
                    new ArgumentException($"InsuranceCoveredAmount ({invoice.InsuranceCoveredAmount}) + PatientShareAmount ({invoice.PatientShareAmount}) must equal TotalAmount ({invoice.TotalAmount})."),
                    $"Amount mismatch in InvoiceServices.{methodName} (InvoiceID = {invoice.InvoiceID})");
                return false;
            }

            string cleanStatus = invoice.PaymentStatus?.Trim() ?? string.Empty;
            if (cleanStatus.Length > 20)
            {
                errorMessage = "Payment status cannot exceed 20 characters.";
                _logger.LogToConsole(
                    new ArgumentException("PaymentStatus cannot exceed 20 characters.", nameof(invoice.PaymentStatus)),
                    $"PaymentStatus length exceeded in InvoiceServices.{methodName} (PaymentStatus = {invoice.PaymentStatus})");
                return false;
            }

            return true;
        }
    }
}