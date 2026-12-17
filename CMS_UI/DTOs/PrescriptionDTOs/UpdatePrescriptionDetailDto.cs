using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CMSApi.DTOs.PrescriptionDTOs
{
    public class UpdatePrescriptionDetailDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "PrescriptionDetailID must be greater than zero.")]
        public int PrescriptionDetailID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "PrescriptionID must be greater than zero.")]
        public int PrescriptionID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "MedicineID must be greater than zero.")]
        public int MedicineID { get; set; }

        [Required(ErrorMessage = "Dosage is required.")]
        [StringLength(100, ErrorMessage = "Dosage must be 100 characters or fewer.")]
        public string Dosage { get; set; } = string.Empty;

        [Required(ErrorMessage = "Duration is required.")]
        [StringLength(50, ErrorMessage = "Duration must be 50 characters or fewer.")]
        public string Duration { get; set; } = string.Empty;
    }
}
