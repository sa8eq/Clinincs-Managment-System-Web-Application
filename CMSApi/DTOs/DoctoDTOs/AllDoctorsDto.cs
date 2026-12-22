using System;

namespace CMSApi.DTOs.DoctoDTOs // يفضّل تصحيح اسم المجلد/الـ namespace لاحقاً إلى DoctorDTOs
{
    public class AllDoctorsDto
    {
        public int DoctorID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? SpecialtyName { get; set; }
        public string LicenseNumber { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}