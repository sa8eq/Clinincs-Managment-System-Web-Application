using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CMSApi.DTOs.DoctorScheduleDTOs
{
    public class CreateDoctorScheduleDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "DoctorID must be greater than zero.")]
        public int DoctorID { get; set; }

        [Range(0, 6, ErrorMessage = "DayOfWeek must be between 0 and 6.")]
        public int DayOfWeek { get; set; }

        [Required(ErrorMessage = "StartTime is required.")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "EndTime is required.")]
        public TimeSpan EndTime { get; set; }
    }
}
