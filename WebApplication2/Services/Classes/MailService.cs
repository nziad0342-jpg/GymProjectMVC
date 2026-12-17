using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net.Mail;
using WebApplication2.Mail_helper;
using WebApplication2.Services.Interfaces;    
using IMailService = WebApplication2.Services.Interfaces.IMailService;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace WebApplication2.Services.Classes
{
    public class MailService : IMailService
    {
        private readonly MailSettings _mailSettings;

        public MailService(IOptions<MailSettings> options)
        {
            _mailSettings = options.Value;
        }
        

        public  async Task SendMail(Email email)
        {
            var mail = new MimeMessage() { Subject = email.Subject };
            mail.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };

            var smtp = new SmtpClient();
           await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password);
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
            
            
        }
    }
}
