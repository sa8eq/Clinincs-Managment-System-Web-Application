using System;

namespace CMSApi.DTOs.AppointmentsDTOs
{
    public class AppointmentDto
    {
        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public string? PatientName { get; set; }
        public int DoctorID { get; set; }
        public string? DoctorName { get; set; }
        public string? SpecialtyName { get; set; }
        public int UserID { get; set; }
        public int? ServiceID { get; set; }
        public string? ServiceName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string? Status { get; set; }
        public string? Notes { get; set; }
    }
}
