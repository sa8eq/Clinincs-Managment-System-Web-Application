using System;
using System.ComponentModel.DataAnnotations;

namespace CMSApi.DTOs.VisitsDTOs
{
    public class CreateVisitDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "AppointmentID must be greater than zero.")]
        public int AppointmentID { get; set; }

        [Required(ErrorMessage = "Visit date is required.")]
        public DateTime VisitDate { get; set; }

        public string? Symptoms { get; set; }

        public string? Diagnosis { get; set; }

        [StringLength(20, ErrorMessage = "Blood pressure must be 20 characters or fewer.")]
        public string? VitalSigns_BP { get; set; }

        [Range(1, 300, ErrorMessage = "Pulse must be between 1 and 300.")]
        public int? VitalSigns_Pulse { get; set; }

        [Range(25.0, 45.0, ErrorMessage = "Temperature must be between 25.0 and 45.0.")]
        public decimal? VitalSigns_Temp { get; set; }
    }
}
