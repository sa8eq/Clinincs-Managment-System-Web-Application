using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CMSApi.DTOs.MedicalServicesDTOs
{
    public class UpdateMedicalServiceDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "ServiceID must be greater than zero.")]
        public int ServiceID { get; set; }

        [Required(ErrorMessage = "ServiceName is required.")]
        [StringLength(100, ErrorMessage = "ServiceName must be 100 characters or fewer.")]
        public string ServiceName { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "SpecialtyID must be greater than zero when provided.")]
        public int? SpecialtyID { get; set; }
    }
}
