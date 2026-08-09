namespace IdentityMailProject.Entities
{
    public class UserMessage
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime SendDate { get; set; }
        public bool IsRead { get; set; }
        public bool IsImportant { get; set; }
        public bool IsDraft { get; set; }
        public bool SenderDeleted { get; set; }
        public bool ReceiverDeleted { get; set; }
        public AppUser Sender { get; set; }
        public int SenderId { get; set; }
        public AppUser Receiver { get; set; }
        public int ReceiverId { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }   
        public int? ParentMessageId { get; set; }
        public UserMessage? ParentMessage { get; set; }
        public bool IsHidden { get; set; }
    }
}
