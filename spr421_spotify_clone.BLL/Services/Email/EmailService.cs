using System.Net;
using System.Net.Mail;

namespace spr421_spotify_clone.BLL.Services.Email
{
    public class EmailService : IEmailService
    {
        private readonly string _smtpHost = "smtp.gmail.com";
        private readonly int _smtpPort = 587;
        private readonly string _smtpUser = "dmytro.potapchuk22@gmail.com";
        private readonly string _smtpPass = "uwvi nvjz khtr wpgb";

        public Task SendEmailAsync(string to, string subject, string body)
        {
            using var client = new SmtpClient(_smtpHost, _smtpPort)
            {
                Credentials = new NetworkCredential(_smtpUser, _smtpPass),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_smtpUser, "Your App Name"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(to);

            return client.SendMailAsync(mailMessage);
        }
    }
}

