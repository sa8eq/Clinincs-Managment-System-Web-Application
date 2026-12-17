using CMSApi.DTOs.InvoicesDTOs;
using System;
using System.Collections.Generic;

namespace CMSApi.DTOs.InvoicesDTOs
{
    public class InvoiceDto
    {
        public int InvoiceID { get; set; }
        public int? VisitID { get; set; }
        public int? AppointmentID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal InsuranceCoveredAmount { get; set; }
        public decimal PatientShareAmount { get; set; }
        public string? PaymentStatus { get; set; }
        public List<InvoiceDetailDto> Details { get; set; } = new();

    }
}