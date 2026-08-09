namespace IdentityMailProject.DTOs.AdminDtos
{
    public class AdminUserListDto
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string UserName { get; set; }
        public bool IsLocked { get; set; }
        public List<string> Role { get; set; }
    }
}
