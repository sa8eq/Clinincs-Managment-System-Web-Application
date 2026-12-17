using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CMSApi.DTOs.PatientDTOs
{
    public class UpdatePatientDto
    {
        // المعرّفات
        [Range(1, int.MaxValue, ErrorMessage = "PatientID must be greater than zero.")]
        public int PatientID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "PersonID must be greater than zero.")]
        public int PersonID { get; set; }

        // بيانات الشخص
        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, ErrorMessage = "First name must be 50 characters or fewer.")]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Second name must be 50 characters or fewer.")]
        public string? SecondName { get; set; }

        [StringLength(50, ErrorMessage = "Third name must be 50 characters or fewer.")]
        public string? ThirdName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, ErrorMessage = "Last name must be 50 characters or fewer.")]
        public string LastName { get; set; } = string.Empty;

        [Range(0, 1, ErrorMessage = "Gender must be 0 or 1.")]
        public byte Gender { get; set; }

        [Required(ErrorMessage = "Date of birth is required.")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(20, ErrorMessage = "Phone number must be 20 characters or fewer.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(100, ErrorMessage = "Email must be 100 characters or fewer.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(250, ErrorMessage = "Address must be 250 characters or fewer.")]
        public string Address { get; set; } = string.Empty;

        // بيانات المريض
        [Required(ErrorMessage = "Blood type is required.")]
        [StringLength(5, ErrorMessage = "Blood type must be 5 characters or fewer.")]
        public string BloodType { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "InsuranceCompanyID must be greater than zero when provided.")]
        public int? InsuranceCompanyID { get; set; }

        [StringLength(50, ErrorMessage = "Insurance policy number must be 50 characters or fewer.")]
        public string? InsurancePolicyNumber { get; set; }

        [Required(ErrorMessage = "Emergency contact phone is required.")]
        [StringLength(20, ErrorMessage = "Emergency contact phone must be 20 characters or fewer.")]
        public string EmergencyContactPhone { get; set; } = string.Empty;
    }
}
