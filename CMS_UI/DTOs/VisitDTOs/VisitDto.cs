using System;

namespace CMSApi.DTOs.VisitsDTOs
{
    public class VisitDto
    {
        public int VisitID { get; set; }
        public int AppointmentID { get; set; }
        public DateTime VisitDate { get; set; }
        public string? Symptoms { get; set; }
        public string? Diagnosis { get; set; }
        public string? VitalSigns_BP { get; set; }
        public int? VitalSigns_Pulse { get; set; }
        public decimal? VitalSigns_Temp { get; set; }

        // حقول مساعدة من العلاقات المحمّلة في VisitRepo
        public int? PatientID { get; set; }
        public string? PatientName { get; set; }
        public int? DoctorID { get; set; }
        public string? DoctorName { get; set; }
    }
}