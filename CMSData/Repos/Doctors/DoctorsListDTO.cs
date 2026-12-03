using System;
using System.Collections.Generic;
using System.Text;

namespace CMSData.Repos.Doctors
{
    public class DoctorsListDTO
    {
        public int DoctorID { get; set; }
        public int PersonID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int SpecialtyID { get; set; }
        public string SpecialtyName { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }
    }
}
