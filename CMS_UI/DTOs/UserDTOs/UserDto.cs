using System;
using System.Collections.Generic;
using System.Text;

namespace CMSApi.DTOs.UserDTOs
{
    public class UserDto
    {
        // بيانات المستخدم
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string Username { get; set; } = string.Empty;
        public int RoleID { get; set; }
        public string? RoleName { get; set; }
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
