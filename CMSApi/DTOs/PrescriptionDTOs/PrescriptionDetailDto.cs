using System;
using System.Collections.Generic;
using System.Text;

namespace CMSApi.DTOs.PrescriptionDTOs
{
    public class PrescriptionDetailDto
    {
        public int PrescriptionDetailID { get; set; }
        public int PrescriptionID { get; set; }
        public int MedicineID { get; set; }
        public string? MedicineName { get; set; }
        public string Dosage { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
    }
}
