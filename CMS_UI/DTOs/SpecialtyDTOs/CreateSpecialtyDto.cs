using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CMSApi.DTOs.SpecialtyDTOs
{
    public class CreateSpecialtyDto
    {
        [Required(ErrorMessage = "SpecialtyName is required.")]
        [StringLength(100, ErrorMessage = "SpecialtyName must be 100 characters or fewer.")]
        public string SpecialtyName { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
