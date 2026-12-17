using System;
using System.Collections.Generic;
using System.Text;

namespace CMSApi.DTOs.DoctorScheduleDTOs
{
    public class DoctorScheduleDto
    {
        public int ScheduleID { get; set; }
        public int DoctorID { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
