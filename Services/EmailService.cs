using MailKit;
using MailKit.Security;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;
using MailKit.Net.Smtp;
//using System.Net.Mail;  -> For Smtp Client

namespace CinemaWebApplication.Services
{
    public class EmailService : IEmailSender
    {
        private readonly IConfiguration _Configuration;

        public EmailService(IConfiguration configuration) // AspNet Has Already Injected
        {
            _Configuration = configuration;
        }

        // email -> (Reciever)
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Get EmailSettings
            var Host = _Configuration["EmailSettings:Host"];
            var Port = int.Parse(_Configuration["EmailSettings:Port"]);
            var EmailSender = _Configuration["EmailSettings:Email"];
            var Password = _Configuration["EmailSettings:AppPassword"];

            var Message = new MimeMessage();
            // we will create the message
            Message.From.Add(new MailboxAddress("CinemaWebApplication",EmailSender));
            Message.To.Add(MailboxAddress.Parse(email));
            Message.Subject = subject;

            var BodyBuilder = new BodyBuilder()
            {
                HtmlBody = htmlMessage
            };

            Message.Body = BodyBuilder.ToMessageBody();

            using var Client = new SmtpClient();
            await Client.ConnectAsync(Host,Port, SecureSocketOptions.StartTls);
            await Client.AuthenticateAsync(EmailSender, Password);

            await Client.SendAsync(Message);
            await Client.DisconnectAsync(true);
        }
    }
}
