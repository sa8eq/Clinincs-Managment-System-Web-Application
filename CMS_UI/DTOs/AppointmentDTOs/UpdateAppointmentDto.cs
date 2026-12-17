using System;
using System.ComponentModel.DataAnnotations;

namespace CMSApi.DTOs.AppointmentsDTOs
{
    public class UpdateAppointmentDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "AppointmentID must be greater than zero.")]
        public int AppointmentID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "PatientID must be greater than zero.")]
        public int PatientID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "DoctorID must be greater than zero.")]
        public int DoctorID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "UserID must be greater than zero.")]
        public int UserID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ServiceID must be greater than zero.")]
        public int ServiceID { get; set; }

        [Required(ErrorMessage = "Appointment date is required.")]
        public DateTime AppointmentDate { get; set; }

        [StringLength(20, ErrorMessage = "Status must be 20 characters or fewer.")]
        public string? Status { get; set; }

        [StringLength(500, ErrorMessage = "Notes must be 500 characters or fewer.")]
        public string? Notes { get; set; }
    }
}