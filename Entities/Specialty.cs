using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class Specialty
    {
        public int SpecialtyID { get; set; }
        public string SpecialtyName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ICollection<MedicalService> MedicalServices { get; set; } = new List<MedicalService>();
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
