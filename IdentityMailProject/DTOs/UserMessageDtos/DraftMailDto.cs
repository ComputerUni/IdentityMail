namespace IdentityMailProject.DTOs.UserMessageDtos
{
    public class DraftMailDto
    {
        public int Id { get; set; }
        public string? ReceiverMail { get; set; }
        public string? Subject { get; set; }
        public string? Body { get; set; }
        public bool IsDraft { get; set; }
        public int? CategoryId { get; set; }
    }
}
