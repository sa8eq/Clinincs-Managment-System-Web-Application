using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CMSApi.DTOs.PrescriptionDTOs
{
    public class CreatePrescriptionDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "VisitID must be greater than zero.")]
        public int VisitID { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }

        public List<CreatePrescriptionDetailDto>? Details { get; set; }
    }
}
