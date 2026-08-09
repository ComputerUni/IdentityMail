namespace IdentityMailProject.DTOs.AdminDtos
{
    public class TopSenderDto
    {
        public string Name { get; set; }
        public string UserName { get; set; }
        public string? ProfileImageUrl { get; set; }
        public int MessageCount { get; set; }
    }
}
