using IdentityMailProject.Entities;

namespace IdentityMailProject.Models
{
    public class UserDashboardMessagesViewModel
    {
        public List<UserMessage> ReceiveMessages { get; set; }
        public List<UserMessage> SentMessages { get; set; }
    }
}
