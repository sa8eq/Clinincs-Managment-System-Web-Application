using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class DoctorSchedule
    {
        public int ScheduleID { get; set; }
        public int DoctorID { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public Doctor? Doctor { set; get; }
    }
}
