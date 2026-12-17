using System;
using System.Collections.Generic;
using System.Text;

namespace CMSApi.DTOs.MedicalServicesDTOs
{
    public class MedicalServiceDto
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int? SpecialtyID { get; set; }
        public string? SpecialtyName { get; set; }
    }
}
