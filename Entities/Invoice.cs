using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public int? VisitID { get; set; }
        public int? AppointmentID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal InsuranceCoveredAmount { get; set; }
        public decimal PatientShareAmount { get; set; }
        public string? PaymentStatus { get; set; }
        public Visit? Visit { set; get; }
        public Appointment? Appointment { set; get; }
        public ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();
    }
}
