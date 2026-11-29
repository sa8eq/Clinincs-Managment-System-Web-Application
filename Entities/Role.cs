using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class Role
    {
        public int RoleID { set; get; }
        public string RoleName { set; get; } = string.Empty;
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
