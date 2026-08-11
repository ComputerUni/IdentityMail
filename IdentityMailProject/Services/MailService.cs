using IdentityMailProject.Settings;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;

namespace IdentityMailProject.Services
{
    public class MailService(IOptions<MailSettings> settings) : IMailService
    {

        private readonly MailSettings _settings = settings.Value;

        private async Task SendAsync(string toEmail, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Mail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = body };
            using var client = new SmtpClient();
            await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_settings.Mail, _settings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        public Task SendEmailConfirmationAsync(string toEmail, string link) =>
    SendAsync(toEmail, "E-posta Doğrulama", $@"
    <div style='font-family: Inter, sans-serif; max-width: 600px; margin: 0 auto; background: #101415; color: #e0e3e5; padding: 40px; border-radius: 12px;'>
        <div style='text-align: center; margin-bottom: 32px;'>
            <h1 style='color: #bec6e0; font-size: 28px; margin-bottom: 8px;'>Meridian</h1>
            <p style='color: #c6c6cd; font-size: 14px;'>Güvenli İletişim Platformu</p>
        </div>
        <div style='background: rgba(255,255,255,0.05); border: 1px solid rgba(255,255,255,0.1); border-radius: 12px; padding: 32px; text-align: center;'>
            <h2 style='color: #d2bbff; font-size: 22px; margin-bottom: 16px;'>E-posta Adresinizi Doğrulayın</h2>
            <p style='color: #c6c6cd; font-size: 15px; margin-bottom: 32px;'>Hesabınızı aktifleştirmek için aşağıdaki butona tıklayın.</p>
            <a href='{link}' style='background: linear-gradient(135deg, #6001d1, #d2bbff); color: #0b0f10; padding: 14px 32px; border-radius: 8px; text-decoration: none; font-weight: 600; font-size: 15px;'>
                Hesabımı Doğrula
            </a>
        </div>
        <p style='color: #909097; font-size: 12px; text-align: center; margin-top: 24px;'>Bu maili siz talep etmediyseniz dikkate almayın.</p>
    </div>");


        public Task SendPasswordResetAsync(string toEmail, string link) =>
     SendAsync(toEmail, "Şifre Sıfırlama", $@"
    <div style='font-family: Inter, sans-serif; max-width: 600px; margin: 0 auto; background: #101415; color: #e0e3e5; padding: 40px; border-radius: 12px;'>
        <div style='text-align: center; margin-bottom: 32px;'>
            <h1 style='color: #bec6e0; font-size: 28px; margin-bottom: 8px;'>Meridian</h1>
            <p style='color: #c6c6cd; font-size: 14px;'>Güvenli İletişim Platformu</p>
        </div>
        <div style='background: rgba(255,255,255,0.05); border: 1px solid rgba(255,255,255,0.1); border-radius: 12px; padding: 32px; text-align: center;'>
            <h2 style='color: #d2bbff; font-size: 22px; margin-bottom: 16px;'>Şifre Sıfırlama</h2>
            <p style='color: #c6c6cd; font-size: 15px; margin-bottom: 32px;'>Şifrenizi sıfırlamak için aşağıdaki butona tıklayın. Link 1 saat geçerlidir.</p>
            <a href='{link}' style='background: linear-gradient(135deg, #6001d1, #d2bbff); color: #0b0f10; padding: 14px 32px; border-radius: 8px; text-decoration: none; font-weight: 600; font-size: 15px;'>
                Şifremi Sıfırla
            </a>
        </div>
        <p style='color: #909097; font-size: 12px; text-align: center; margin-top: 24px;'>Bu maili siz talep etmediyseniz dikkate almayın.</p>
    </div>");
    }
}
