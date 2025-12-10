using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using TalentoPlus.Api.Services.Interfaces;

namespace TalentoPlus.Api.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string employeeName)
        {
            var subject = "¡Bienvenido a TalentoPlus!";
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h2>¡Hola {employeeName}!</h2>
                    <p>Tu registro en <strong>TalentoPlus</strong> ha sido completado exitosamente.</p>
                    <p>Ya puedes autenticarte en la plataforma utilizando tus credenciales.</p>
                    <br/>
                    <p>Saludos,<br/>Equipo de TalentoPlus</p>
                </body>
                </html>
            ";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var smtpHost = _configuration["Smtp:Host"];
                var smtpPort = int.Parse(_configuration["Smtp:Port"] ?? "587");
                var smtpUsername = _configuration["Smtp:Username"];
                var smtpPassword = _configuration["Smtp:Password"];
                var fromEmail = _configuration["Smtp:FromEmail"] ?? smtpUsername;
                var fromName = _configuration["Smtp:FromName"] ?? "TalentoPlus";

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(fromName, fromEmail));
                message.To.Add(new MailboxAddress("", toEmail));
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = body
                };
                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(smtpUsername, smtpPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // Log the error (in production, use proper logging)
                Console.WriteLine($"Error sending email: {ex.Message}");
                throw new Exception($"No se pudo enviar el correo: {ex.Message}");
            }
        }
    }
}
