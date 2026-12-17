using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CMSApi.DTOs.MedicineDTOs
{
    public class UpdateMedicineDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "MedicineID must be greater than zero.")]
        public int MedicineID { get; set; }

        [Required(ErrorMessage = "Medicine name is required.")]
        [StringLength(100, ErrorMessage = "Medicine name must be 100 characters or fewer.")]
        public string MedicineName { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Active ingredient must be 100 characters or fewer.")]
        public string? ActiveIngredient { get; set; }

        [StringLength(50, ErrorMessage = "Form must be 50 characters or fewer.")]
        public string? Form { get; set; }
    }
}
