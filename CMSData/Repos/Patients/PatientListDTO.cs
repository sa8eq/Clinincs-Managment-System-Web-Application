using System;
using System.Collections.Generic;
using System.Text;

namespace CMSData.Repos.Patients
{
    public class PatientListDTO
    {
        public int PatientID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string BloodType { get; set; } = string.Empty;
        public string? InsuranceCompanyName { get; set; }
        public string? InsurancePolicyNumber { get; set; }
        public string EmergencyContactPhone { get; set; } = string.Empty;
    }
}
