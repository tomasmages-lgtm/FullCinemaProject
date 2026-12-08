using MailKit;
using MailKit.Security;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;
using MailKit.Net.Smtp;
using CinemaWebApplication.Settings;
using Microsoft.Extensions.Options;
//using System.Net.Mail;  -> For Smtp Client

namespace CinemaWebApplication.Services
{
    public class EmailService : IEmailSender
    {
        private readonly EmailSettings _EmailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _EmailSettings = emailSettings.Value;
        }

        // email -> (Reciever)
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {

            var Message = new MimeMessage();
            // we will create the message
            Message.From.Add(new MailboxAddress("CinemaWebApplication",_EmailSettings.Email));
            Message.To.Add(MailboxAddress.Parse(email));
            Message.Subject = subject;

            var BodyBuilder = new BodyBuilder()
            {
                HtmlBody = htmlMessage
            };

            Message.Body = BodyBuilder.ToMessageBody();

            using var Client = new SmtpClient();
            await Client.ConnectAsync(_EmailSettings.Host,_EmailSettings.Port, SecureSocketOptions.SslOnConnect);
            await Client.AuthenticateAsync(_EmailSettings.Email,_EmailSettings.AppPassword);

            await Client.SendAsync(Message);
            await Client.DisconnectAsync(true);
        }
    }
}
