using IdentityMailProject.Entities;

namespace IdentityMailProject.Models
{
    public class ChartsAndRecentViewModel
    {
        public List<UserMessage> RecentMessages { get; set; }
        public List<int> SentCounts { get; set; }
        public List<string> DayLabels { get; set; }
    }
}
