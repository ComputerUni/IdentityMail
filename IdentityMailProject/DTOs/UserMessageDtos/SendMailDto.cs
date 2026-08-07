namespace IdentityMailProject.DTOs.UserMessageDtos
{
    public class SendMailDto
    {
        public string ReceiverMail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public int? CategoryId { get; set; }
        public int? ParentMessageId { get; set; }
    }
}
