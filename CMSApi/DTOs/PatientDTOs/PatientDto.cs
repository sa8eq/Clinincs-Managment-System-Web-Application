using System;
using System.Collections.Generic;
using System.Text;

namespace CMSApi.DTOs.PatientDTOs
{
    public class PatientDto
    {
        // بيانات المريض
        public int PatientID { get; set; }
        public int PersonID { get; set; }
        public string BloodType { get; set; } = string.Empty;
        public int? InsuranceCompanyID { get; set; }
        public string? InsuranceCompanyName { get; set; }
        public string? InsurancePolicyNumber { get; set; }
        public string EmergencyContactPhone { get; set; } = string.Empty;

        // بيانات الشخص المضمّنة
        public string FirstName { get; set; } = string.Empty;
        public string? SecondName { get; set; }
        public string? ThirdName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public byte Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
