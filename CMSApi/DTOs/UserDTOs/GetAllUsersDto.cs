namespace CMSApi.DTOs.UserDTOs
{
    public class GetAllUsersDto
    {
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string Username { get; set; } = string.Empty;
        public int RoleID { get; set; }
        public string? RoleName { get; set; }
        public bool IsActive { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string? SecondName { get; set; }
        public string? ThirdName { get; set; }
        public string LastName { get; set; } = string.Empty;
    }
}
