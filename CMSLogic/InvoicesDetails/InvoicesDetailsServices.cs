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

        public async Task<int> AddNewInvoiceDetail(InvoiceDetail inD, CancellationToken ct = default)
        {
            if (inD == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(inD)),
                    "InvoiceDetail is null in InvoicesDetailsServices.AddNewInvoiceDetail");
                return -1;
            }

            if (inD.InvoiceID <= 0 || inD.ServiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(inD), "InvoiceID and ServiceID must be greater than zero."),
                    $"Invalid IDs in InvoicesDetailsServices.AddNewInvoiceDetail (InvoiceID = {inD.InvoiceID}, ServiceID = {inD.ServiceID})");
                return -1;
            }

            if (!ValidateFinancialValues(inD, "AddNewInvoiceDetail"))
            {
                return -1;
            }

            try
            {
                inD.Price = Math.Round(inD.Price, 2, MidpointRounding.AwayFromZero);
                inD.LineTotal = Math.Round(inD.LineTotal, 2, MidpointRounding.AwayFromZero);

                return await _repo.AddNewInvoiceDetail(inD, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in InvoicesDetailsServices.AddNewInvoiceDetail");
                return -1;
            }
        }

        public async Task<bool> UpdateInvoiceDetail(InvoiceDetail inD, CancellationToken ct = default)
        {
            if (inD == null)
            {
                _logger.LogToConsole(
                    new ArgumentNullException(nameof(inD)),
                    "InvoiceDetail is null in InvoicesDetailsServices.UpdateInvoiceDetail");
                return false;
            }

            if (inD.InvoiceDetailID <= 0 || inD.InvoiceID <= 0 || inD.ServiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(inD), "InvoiceDetailID, InvoiceID, and ServiceID must be greater than zero."),
                    $"Invalid IDs in InvoicesDetailsServices.UpdateInvoiceDetail (InvoiceDetailID = {inD.InvoiceDetailID})");
                return false;
            }

            if (!ValidateFinancialValues(inD, "UpdateInvoiceDetail"))
            {
                return false;
            }

            try
            {
                inD.Price = Math.Round(inD.Price, 2, MidpointRounding.AwayFromZero);
                inD.LineTotal = Math.Round(inD.LineTotal, 2, MidpointRounding.AwayFromZero);

                return await _repo.UpdateInvoiceDetail(inD, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoicesDetailsServices.UpdateInvoiceDetail (InvoiceDetailID = {inD.InvoiceDetailID})");
                return false;
            }
        }

        public async Task<bool> DeleteInvoiceDetail(int invoiceDetailID, CancellationToken ct = default)
        {
            if (invoiceDetailID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceDetailID), invoiceDetailID, "InvoiceDetailID must be greater than zero."),
                    $"Invalid InvoiceDetailID in InvoicesDetailsServices.DeleteInvoiceDetail (InvoiceDetailID = {invoiceDetailID})");
                return false;
            }

            try
            {
                return await _repo.DeleteInvoiceDetail(invoiceDetailID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoicesDetailsServices.DeleteInvoiceDetail (InvoiceDetailID = {invoiceDetailID})");
                return false;
            }
        }

        public async Task<bool> DeleteInvoiceDetailsByInvoiceID(int invoiceID, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoicesDetailsServices.DeleteInvoiceDetailsByInvoiceID (InvoiceID = {invoiceID})");
                return false;
            }

            try
            {
                return await _repo.DeleteInvoiceDetailsByInvoiceID(invoiceID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoicesDetailsServices.DeleteInvoiceDetailsByInvoiceID (InvoiceID = {invoiceID})");
                return false;
            }
        }

        public async Task<List<InvoiceDetail>?> GetInvoiceDetailsByInvoiceID(int invoiceID, CancellationToken ct = default)
        {
            if (invoiceID <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(invoiceID), invoiceID, "InvoiceID must be greater than zero."),
                    $"Invalid InvoiceID in InvoicesDetailsServices.GetInvoiceDetailsByInvoiceID (InvoiceID = {invoiceID})");
                return null;
            }

            try
            {
                return await _repo.GetInvoiceDetailsByInvoiceID(invoiceID, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, $"Error in InvoicesDetailsServices.GetInvoiceDetailsByInvoiceID (InvoiceID = {invoiceID})");
                return null;
            }
        }

        public async Task<List<InvoiceDetail>?> GetAllInvoiceDetails(CancellationToken ct = default)
        {
            try
            {
                return await _repo.GetAllInvoiceDetails(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogToConsole(ex, "Error in InvoicesDetailsServices.GetAllInvoiceDetails");
                return null;
            }
        }

        private bool ValidateFinancialValues(InvoiceDetail inD, string methodName)
        {
            if (inD.Quantity.HasValue && inD.Quantity.Value <= 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(inD.Quantity), inD.Quantity, "Quantity must be greater than zero when provided."),
                    $"Invalid Quantity in InvoicesDetailsServices.{methodName} (Quantity = {inD.Quantity})");
                return false;
            }

            if (inD.Price < 0)
            {
                _logger.LogToConsole(
                    new ArgumentOutOfRangeException(nameof(inD.Price), inD.Price, "Price cannot be negative."),
                    $"Invalid Price in InvoicesDetailsServices.{methodName} (Price = {inD.Price})");
                return false;
            }

            if (inD.LineTotal < 0)
            {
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
                    _logger.LogToConsole(
                        new ArgumentException($"LineTotal ({inD.LineTotal}) does not match Quantity * Price ({expectedTotal})."),
                        $"LineTotal mismatch in InvoicesDetailsServices.{methodName} (InvoiceDetailID = {inD.InvoiceDetailID})");
                    return false;
                }
            }
            else if (Math.Abs(inD.LineTotal - inD.Price) > 0.01m)
            {
                _logger.LogToConsole(
                    new ArgumentException($"LineTotal ({inD.LineTotal}) does not match Price ({inD.Price}) when Quantity is null."),
                    $"LineTotal mismatch in InvoicesDetailsServices.{methodName} (InvoiceDetailID = {inD.InvoiceDetailID})");
                return false;
            }

            return true;
        }
    }
}