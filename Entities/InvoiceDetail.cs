using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class InvoiceDetail
    {
        public int InvoiceDetailID { get; set; }
        public int InvoiceID { get; set; }
        public int ServiceID { get; set; }
        public int? Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal LineTotal { get; set; }

        public Invoice? Invoice { set; get; }
        public MedicalService? Service { set; get; }

    }
}
