using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
namespace CMSEntities
{
    public enum enStatus
    {
        Pending = 0,
        Completed = 1,
        Cancelled = 2,
        NoShow = 3
    }


    public class Appointment
    {
        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public int UserID { get; set; }
        public int ServiceID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string? Status { get; set; }
        public string? Notes { get; set; }
        [NotMapped]
        public Specialty? Specilty { get; set; }
        public Patient? Patient { set; get; }
        public Doctor? Doctor { set; get; }
        public User? User { set; get; }
        public MedicalService? MedicalService { set; get; }

    }

}