using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CMSApi.DTOs.InsuranceCompanyDTOs
{
    public class UpdateInsuranceCompanyDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "InsuranceCompanyID must be greater than zero.")]
        public int InsuranceCompanyID { get; set; }

        [Required(ErrorMessage = "CompanyName is required.")]
        [StringLength(100, ErrorMessage = "CompanyName must be 100 characters or fewer.")]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "ContactPhone is required.")]
        [StringLength(20, ErrorMessage = "ContactPhone must be 20 characters or fewer.")]
        public string ContactPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "ContactEmail is required.")]
        [EmailAddress(ErrorMessage = "ContactEmail is not a valid email address.")]
        [StringLength(50, ErrorMessage = "ContactEmail must be 50 characters or fewer.")]
        public string ContactEmail { get; set; } = string.Empty;

        [Range(0, 100, ErrorMessage = "CoveragePercentage must be between 0 and 100.")]
        public decimal CoveragePercentage { get; set; }
    }
}
