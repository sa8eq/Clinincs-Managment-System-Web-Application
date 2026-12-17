using System;
using System.Collections.Generic;
using System.Text;

namespace CMSApi.DTOs.InsuranceCompanyDTOs
{
    public class InsuranceCompanyDto
    {
        public int InsuranceCompanyID { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public decimal CoveragePercentage { get; set; }
    }
}
