using System;
using System.Collections.Generic;
using System.Text;

namespace CMSApi.DTOs.MedicineDTOs
{
    public class MedicineDto
    {
        public int MedicineID { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public string? ActiveIngredient { get; set; }
        public string? Form { get; set; }
    }
}
