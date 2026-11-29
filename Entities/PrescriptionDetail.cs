using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class PrescriptionDetail
    {
        public int PrescriptionDetailID { get; set; }
        public int PrescriptionID { get; set; }
        public Prescription? Prescription { get; set; }

        public int MedicineID { get; set; }
        public Medicine? Medicine { get; set; }
        public string Dosage { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
    }
}
