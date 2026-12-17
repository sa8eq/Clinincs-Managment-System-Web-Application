using System;
using System.Collections.Generic;
using System.Text;

namespace CMSApi.DTOs.DoctoDTOs
{
    public class DoctorDto
    {
        // بيانات الطبيب
        public int DoctorID { get; set; }
        public int PersonID { get; set; }
        public int SpecialtyID { get; set; }
        public string? SpecialtyName { get; set; }
        public string LicenseNumber { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }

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
