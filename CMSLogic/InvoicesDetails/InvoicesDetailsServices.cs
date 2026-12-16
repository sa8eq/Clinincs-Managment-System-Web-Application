using CMSData.Repos.InvoicesDetails;
using CMSEntities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSLogic.InvoicesDetails
{
    public class InvoicesDetailsServices
    {
        private readonly InvoiceDetailsRepo _repo;
        private readonly clsConsoleLogger _logger;

        public InvoicesDetailsServices(InvoiceDetailsRepo repo, clsConsoleLogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<ServiceResult<int>> AddNewInvoiceDetail(InvoiceDetail inD, CancellationToken ct = default)
        {
            if (inD == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(inD)),
                    "InvoiceDetail is null in InvoicesDetailsServices.AddNewInvoiceDetail");
                return ServiceResult<int>.Failure("Invoice detail data is required.", enServiceErrorType.Validation);
            }

            if (inD.InvoiceID <= 0 || inD.ServiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(inD), "InvoiceID and ServiceID must be greater than zero."),
                    $"Invalid IDs in InvoicesDetailsServices.AddNewInvoiceDetail (InvoiceID = {inD.InvoiceID}, ServiceID = {inD.ServiceID})");
                return ServiceResult<int>.Failure("Invoice ID and service ID must be greater than zero.", enServiceErrorType.Validation);
            }

            if (!ValidateFinancialValues(inD, "AddNewInvoiceDetail", out string validationError))
            {
                return ServiceResult<int>.Failure(validationError, enServiceErrorType.Validation);
            }

            try
            {
                inD.Price = Math.Round(inD.Price, 2, MidpointRounding.AwayFromZero);
                inD.LineTotal = Math.Round(inD.LineTotal, 2, MidpointRounding.AwayFromZero);

                int newId = await _repo.AddNewInvoiceDetail(inD, ct);
                if (newId <= 0)
                {
                    _logger.LogToConsole(
                        new InvalidOperationException("Repository returned non-positive ID on AddNewInvoiceDetail"),
                        "Failed to insert invoice detail in InvoicesDetailsServices.AddNewInvoiceDetail");
                    return ServiceResult<int>.Failure("Failed to add the invoice detail.", enServiceErrorType.Unexpected);
                }

                return ServiceResult<int>.Success(newId);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in InvoicesDetailsServices.AddNewInvoiceDetail");
                return ServiceResult<int>.Failure("An unexpected error occurred while adding the invoice detail.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> UpdateInvoiceDetail(InvoiceDetail inD, CancellationToken ct = default)
        {
            if (inD == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(inD)),
                    "InvoiceDetail is null in InvoicesDetailsServices.UpdateInvoiceDetail");
                return ServiceResult.Failure("Invoice detail data is required.", enServiceErrorType.Validation);
            }

            if (inD.InvoiceDetailID <= 0 || inD.InvoiceID <= 0 || inD.ServiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(inD), "InvoiceDetailID, InvoiceID, and ServiceID must be greater than zero."),
                    $"Invalid IDs in InvoicesDetailsServices.UpdateInvoiceDetail (InvoiceDetailID = {inD.InvoiceDetailID})");
                return ServiceResult.Failure("Invoice detail ID, invoice ID, and service ID must be greater than zero.", enServiceErrorType.Validation);
            }

            if (!ValidateFinancialValues(inD, "UpdateInvoiceDetail", out string validationError))
            {
                return ServiceResult.Failure(validationError, enServiceErrorType.Validation);
            }

            try
            {
                inD.Price = Math.Round(inD.Price, 2, MidpointRounding.AwayFromZero);
                inD.LineTotal = Math.Round(inD.LineTotal, 2, MidpointRounding.AwayFromZero);

                bool updated = await _repo.UpdateInvoiceDetail(inD, ct);
                if (!updated)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"InvoiceDetail with ID {inD.InvoiceDetailID} was not found or could not be updated"),
                        $"InvoicesDetailsServices.UpdateInvoiceDetail: Repository returned false for InvoiceDetailID = {inD.InvoiceDetailID}");
                    return ServiceResult.Failure($"Invoice detail with ID {inD.InvoiceDetailID} was not found or could not be updated.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoicesDetailsServices.UpdateInvoiceDetail (InvoiceDetailID = {inD.InvoiceDetailID})");
                return ServiceResult.Failure("An unexpected error occurred while updating the invoice detail.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeleteInvoiceDetail(int invoiceDetailID, CancellationToken ct = default)
        {
            if (invoiceDetailID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceDetailID), invoiceDetailID, "InvoiceDetailID must be greater than zero."),
                    $"Invalid InvoiceDetailID in InvoicesDetailsServices.DeleteInvoiceDetail (InvoiceDetailID = {invoiceDetailID})");
                return ServiceResult.Failure("Invoice detail ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                bool deleted = await _repo.DeleteInvoiceDetail(invoiceDetailID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"InvoiceDetail with ID {invoiceDetailID} was not found or could not be deleted"),
                        $"InvoicesDetailsServices.DeleteInvoiceDetail: Repository returned false for InvoiceDetailID = {invoiceDetailID}");
                    return ServiceResult.Failure($"Invoice detail with ID {invoiceDetailID} was not found or could not be deleted.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoicesDetailsServices.DeleteInvoiceDetail (InvoiceDetailID = {invoiceDetailID})");
                return ServiceResult.Failure("An unexpected error occurred while deleting the invoice detail.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult> DeleteInvoiceDetailsByInvoiceID(int invoiceID, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoicesDetailsServices.DeleteInvoiceDetailsByInvoiceID (InvoiceID = {invoiceID})");
                return ServiceResult.Failure("Invoice ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                bool deleted = await _repo.DeleteInvoiceDetailsByInvoiceID(invoiceID, ct);
                if (!deleted)
                {
                    _logger.LogToConsole(
                        new KeyNotFoundException($"No invoice details found for InvoiceID {invoiceID} or could not be deleted"),
                        $"InvoicesDetailsServices.DeleteInvoiceDetailsByInvoiceID: Repository returned false for InvoiceID = {invoiceID}");
                    return ServiceResult.Failure($"No invoice details found for invoice ID {invoiceID} or could not be deleted.", enServiceErrorType.NotFound);
                }

                return ServiceResult.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoicesDetailsServices.DeleteInvoiceDetailsByInvoiceID (InvoiceID = {invoiceID})");
                return ServiceResult.Failure("An unexpected error occurred while deleting invoice details.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<InvoiceDetail>>> GetInvoiceDetailsByInvoiceID(int invoiceID, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoicesDetailsServices.GetInvoiceDetailsByInvoiceID (InvoiceID = {invoiceID})");
                return ServiceResult<List<InvoiceDetail>>.Failure("Invoice ID must be greater than zero.", enServiceErrorType.Validation);
            }

            try
            {
                List<InvoiceDetail> details = await _repo.GetInvoiceDetailsByInvoiceID(invoiceID, ct);
                return ServiceResult<List<InvoiceDetail>>.Success(details);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoicesDetailsServices.GetInvoiceDetailsByInvoiceID (InvoiceID = {invoiceID})");
                return ServiceResult<List<InvoiceDetail>>.Failure("An unexpected error occurred while retrieving invoice details.", enServiceErrorType.Unexpected);
            }
        }

        public async Task<ServiceResult<List<InvoiceDetail>>> GetAllInvoiceDetails(CancellationToken ct = default)
        {
            try
            {
                List<InvoiceDetail> details = await _repo.GetAllInvoiceDetails(ct);
                return ServiceResult<List<InvoiceDetail>>.Success(details);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in InvoicesDetailsServices.GetAllInvoiceDetails");
                return ServiceResult<List<InvoiceDetail>>.Failure("An unexpected error occurred while retrieving invoice details.", enServiceErrorType.Unexpected);
            }
        }

        private bool ValidateFinancialValues(InvoiceDetail inD, string methodName, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (inD.Quantity.HasValue && inD.Quantity.Value <= 0)
            {
                errorMessage = "Quantity must be greater than zero when provided.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(inD.Quantity), inD.Quantity, "Quantity must be greater than zero when provided."),
                    $"Invalid Quantity in InvoicesDetailsServices.{methodName} (Quantity = {inD.Quantity})");
                return false;
            }

            if (inD.Price < 0)
            {
                errorMessage = "Price cannot be negative.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(inD.Price), inD.Price, "Price cannot be negative."),
                    $"Invalid Price in InvoicesDetailsServices.{methodName} (Price = {inD.Price})");
                return false;
            }

            if (inD.LineTotal < 0)
            {
                errorMessage = "LineTotal cannot be negative.";
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(inD.LineTotal), inD.LineTotal, "LineTotal cannot be negative."),
                    $"Invalid LineTotal in InvoicesDetailsServices.{methodName} (LineTotal = {inD.LineTotal})");
                return false;
            }

            if (inD.Quantity.HasValue)
            {
                decimal expectedTotal = inD.Quantity.Value * inD.Price;
                if (Math.Abs(inD.LineTotal - expectedTotal) > 0.01m)
                {
                    errorMessage = "Line total does not match quantity multiplied by price.";
                    _logger.LogToConsole(
                        new ArgumentException($"LineTotal ({inD.LineTotal}) does not match Quantity * Price ({expectedTotal})."),
                        $"LineTotal mismatch in InvoicesDetailsServices.{methodName} (InvoiceDetailID = {inD.InvoiceDetailID})");
                    return false;
                }
            }
            else if (Math.Abs(inD.LineTotal - inD.Price) > 0.01m)
            {
                errorMessage = "Line total does not match price when quantity is not specified.";
                _logger.LogToConsole(
                    new ArgumentException($"LineTotal ({inD.LineTotal}) does not match Price ({inD.Price}) when Quantity is null."),
                    $"LineTotal mismatch in InvoicesDetailsServices.{methodName} (InvoiceDetailID = {inD.InvoiceDetailID})");
                return false;
            }

            return true;
        }
    }
}