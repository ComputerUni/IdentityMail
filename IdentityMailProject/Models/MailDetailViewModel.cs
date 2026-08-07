using IdentityMailProject.Entities;

namespace IdentityMailProject.Models
{
    public class MailDetailViewModel
    {
        public UserMessage Message { get; set; }
        public List<UserMessage> Replies { get; set; }
    }
}
