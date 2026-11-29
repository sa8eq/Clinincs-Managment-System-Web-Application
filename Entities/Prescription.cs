using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class Prescription
    {
        public int PrescriptionID { get; set; }
        public int VisitID { get; set; }
        public string? Notes { get; set; }
        public Visit? Visit { set; get; }
        public ICollection<PrescriptionDetail> PrescriptionDetails { get; set; } = new List<PrescriptionDetail>();
    }
}
