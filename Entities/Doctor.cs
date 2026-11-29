using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class Doctor
    {
        public int DoctorID { set; get; }
        public int PersonID { set; get; }
        public int SpecialtyID { set; get; }
        public string LicenseNumber { set; get; } = string.Empty;
        public DateTime HireDate { set; get; }
        public bool IsActive { set; get; }

        public Person? Person { set; get; }
        public Specialty? Specialty { set; get; }

        public ICollection<DoctorSchedule> DoctorSchedules { get; set; } = new List<DoctorSchedule>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    }
}
