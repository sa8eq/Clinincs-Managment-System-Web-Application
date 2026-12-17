using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CMSApi.DTOs.PrescriptionDTOs
{
    public class UpdatePrescriptionDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "PrescriptionID must be greater than zero.")]
        public int PrescriptionID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "VisitID must be greater than zero.")]
        public int VisitID { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }

        public List<UpdatePrescriptionDetailDto>? Details { get; set; }
    }
}
