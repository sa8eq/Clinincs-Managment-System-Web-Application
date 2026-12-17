using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CMSApi.DTOs.SpecialtyDTOs
{
    public class UpdateSpecialtyDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "SpecialtyID must be greater than zero.")]
        public int SpecialtyID { get; set; }

        [Required(ErrorMessage = "SpecialtyName is required.")]
        [StringLength(100, ErrorMessage = "SpecialtyName must be 100 characters or fewer.")]
        public string SpecialtyName { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
