namespace IdentityMailProject.Services
{
    public interface IMailService
    {
        Task SendEmailConfirmationAsync(string toEmail, string link);
        Task SendPasswordResetAsync(string toEmail, string link);
    }
}
