using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace IdentityMailProject.Settings
{
    public class MailSettings
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string Mail { get; set; }
        public string Password { get; set; }
        public string DisplayName { get; set; }
    }
}
