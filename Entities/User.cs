using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class User
    {
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public int RoleID { get; set; }
        public bool IsActive { get; set; }
        public Person? Person { set; get; }
        public Role? Role { set; get; }
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
