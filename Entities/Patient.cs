using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class Patient
    {
        public int PatientID { get; set; }
        public int PersonID { get; set; }
        public string BloodType { get; set; } = string.Empty;
        public int? InsuranceCompanyID { get; set; }
        public string? InsurancePolicyNumber { get; set; }
        public string EmergencyContactPhone { get; set; } = string.Empty;
        public Person? Person { set; get; }
        public InsuranceCompany? InsuranceCompany { set; get; }
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
