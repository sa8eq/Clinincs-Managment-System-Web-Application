using System;
using System.Collections.Generic;
using System.Text;

namespace CMSApi.DTOs.SpecialtyDTOs
{
    public class SpecialtyDto
    {
        public int SpecialtyID { get; set; }
        public string SpecialtyName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
