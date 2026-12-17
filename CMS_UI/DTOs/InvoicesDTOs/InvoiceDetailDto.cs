using System;
using System.Collections.Generic;
using System.Text;

namespace CMSApi.DTOs.InvoicesDTOs
{
    public class InvoiceDetailDto
    {
        public int InvoiceDetailID { get; set; }
        public int InvoiceID { get; set; }
        public int ServiceID { get; set; }
        public string? ServiceName { get; set; }
        public int? Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal LineTotal { get; set; }
    }
}
