using Gym_Project.Settings;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Gym_Project.Services.Classes
{
    public class MailService : Gym_Project.Services.Interfaces.IMailService
    {
        private readonly MailSettings _settings;
        private readonly ILogger<MailService> _logger;

        public MailService(IOptions<MailSettings> options, ILogger<MailService> logger)
        {
            _settings = options.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string htmlBody)
        {
            // Google shows the app password with spaces, so remove them
            var password = (_settings.Password ?? "").Replace(" ", "");

            if (string.IsNullOrEmpty(_settings.Host) || string.IsNullOrEmpty(_settings.Email))
                throw new InvalidOperationException("MailSettings is missing in appsettings.json.");
            if (password.Length != 16)
                throw new InvalidOperationException(
                    $"MailSettings:Password must be 16 letters, but it has {password.Length}.");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = htmlBody };

            using var smtp = new SmtpClient();
            smtp.CheckCertificateRevocation = false;
            _logger.LogInformation("MAIL 1: connecting to {Host}:{Port}", _settings.Host, _settings.Port);
            await smtp.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);

            _logger.LogInformation("MAIL 2: logging in");
            await smtp.AuthenticateAsync(_settings.Email, password);

            _logger.LogInformation("MAIL 3: sending");
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);

            _logger.LogInformation("MAIL 4: sent");
        }
    }
}