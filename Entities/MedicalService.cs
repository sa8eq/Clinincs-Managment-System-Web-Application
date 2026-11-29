using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class MedicalService
    {
        public int ServiceID { set; get; }
        public string ServiceName { set; get; } = string.Empty;
        public decimal Price { set; get; }
        public int? SpecialtyID {set;get; }
        public Specialty? Specialty { set; get; }
        public ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
