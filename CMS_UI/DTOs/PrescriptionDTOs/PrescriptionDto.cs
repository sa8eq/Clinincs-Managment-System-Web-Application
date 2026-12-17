using CMSApi.DTOs.PrescriptionDTOs;
using System;
using System.Collections.Generic;
using System.Text;


namespace CMSApi.DTOs.PrescriptionsDTOs
{
    public class PrescriptionDto
    {
        public int PrescriptionID { get; set; }
        public int VisitID { get; set; }
        public string? Notes { get; set; }
        public List<PrescriptionDetailDto> Details { get; set; } = new();
    }
}