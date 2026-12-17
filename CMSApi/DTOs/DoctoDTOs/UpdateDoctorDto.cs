using System;
using System.Collections.Generic;
using System.Text;

namespace CMSApi.DTOs.DoctoDTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;

    namespace CMSApi.DTOs.DoctorsDTOs
    {
        public class UpdateDoctorDto
        {
            // المعرّفات
            [Range(1, int.MaxValue, ErrorMessage = "DoctorID must be greater than zero.")]
            public int DoctorID { get; set; }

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

            // بيانات الطبيب
            [Range(1, int.MaxValue, ErrorMessage = "SpecialtyID must be greater than zero.")]
            public int SpecialtyID { get; set; }

            [Required(ErrorMessage = "License number is required.")]
            [StringLength(50, ErrorMessage = "License number must be 50 characters or fewer.")]
            public string LicenseNumber { get; set; } = string.Empty;

            [Required(ErrorMessage = "Hire date is required.")]
            public DateTime HireDate { get; set; }

            public bool IsActive { get; set; }
        }
    }
}
