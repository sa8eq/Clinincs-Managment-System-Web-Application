using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class Person
    {
        public int PersonID { get; set; }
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
        public Doctor? Doctor { get; set; }
        public Patient? Patient { get; set; }
        public User? User { get; set; }
    }
}
