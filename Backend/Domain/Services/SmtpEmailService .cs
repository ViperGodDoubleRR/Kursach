using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

using Domain.Interface;
namespace Domain.Services
{

    public class SmtpEmailService : IEmailService
    {
        private readonly string _smtpServer = "smtp.gmail.com";
        private readonly int _smtpPort = 587;
        private readonly string _senderEmail = "arsenyraska@gmail.com";
        private readonly string _senderPassword = "mqfe zcrx irpu rzmw";
        private readonly string _senderName = "Pgaek Team";

        public async Task<bool> SendCodeAsync(string toEmail, string code)
        {
            try
            {
                using var smtpClient = new SmtpClient(_smtpServer)
                {
                    Port = _smtpPort,
                    Credentials = new NetworkCredential(_senderEmail, _senderPassword),
                    EnableSsl = true
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_senderEmail, _senderName),
                    Subject = "Код подтверждения",
                    Body = $"Ваш код подтверждения: {code}",
                    IsBodyHtml = false
                };
                mailMessage.To.Add(toEmail);

                await smtpClient.SendMailAsync(mailMessage);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}