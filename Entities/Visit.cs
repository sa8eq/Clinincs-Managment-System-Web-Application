using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class Visit
    {
        public int VisitID { get; set; }
        
        public int AppointmentID { get; set; }
        public Appointment? Appointment { set; get; }
        public DateTime VisitDate { get; set; }
        public string? Symptoms { get; set; }
        public string? Diagnosis { get; set; }
        public string? VitalSigns_BP { get; set; }
        public int? VitalSigns_Pulse { get; set; }
        public decimal? VitalSigns_Temp { get; set; }
        public Prescription? Prescription { get; set; }
    }
}
