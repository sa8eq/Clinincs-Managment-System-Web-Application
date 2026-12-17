using System.ComponentModel.DataAnnotations;

namespace CMSApi.DTOs.InvoicesDTOs
{
    public class UpdateInvoiceDetailDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "InvoiceDetailID must be greater than zero.")]
        public int InvoiceDetailID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "InvoiceID must be greater than zero.")]
        public int InvoiceID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ServiceID must be greater than zero.")]
        public int ServiceID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero when provided.")]
        public int? Quantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
        public decimal Price { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "LineTotal cannot be negative.")]
        public decimal LineTotal { get; set; }
    }
}