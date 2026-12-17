using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMSApi.DTOs.InvoicesDTOs
{
    public class UpdateInvoiceDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "InvoiceID must be greater than zero.")]
        public int InvoiceID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "VisitID must be greater than zero when provided.")]
        public int? VisitID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "AppointmentID must be greater than zero when provided.")]
        public int? AppointmentID { get; set; }

        [Required(ErrorMessage = "InvoiceDate is required.")]
        public DateTime InvoiceDate { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "TotalAmount cannot be negative.")]
        public decimal TotalAmount { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "InsuranceCoveredAmount cannot be negative.")]
        public decimal InsuranceCoveredAmount { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "PatientShareAmount cannot be negative.")]
        public decimal PatientShareAmount { get; set; }

        [StringLength(20, ErrorMessage = "PaymentStatus must be 20 characters or fewer.")]
        public string? PaymentStatus { get; set; }

        [Range(0, 100, ErrorMessage = "CoveragePercentage must be between 0 and 100.")]
        public decimal? CoveragePercentage { get; set; }

        public List<UpdateInvoiceDetailDto>? Details { get; set; }
    }
}