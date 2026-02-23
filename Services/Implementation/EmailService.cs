using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Services.Interface;

namespace Services.Implementation
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _Configuration;
        private readonly ILogger<EmailService> _logger;
        public EmailService(IConfiguration Configuration, ILogger<EmailService> logger)
        {
            _Configuration = Configuration;
            _logger = logger;
        }

        /// <summary>
        /// Send an email to the customer regarding flight details
        /// </summary>
        /// <param name="email"></param>
        /// <param name="subject"></param>
        /// <param name="htmlBody"></param>
        /// <returns></returns>
        public bool SendEmail(string email ,string subject, string htmlBody)
        {
            try
            {
                var emailSender = _Configuration["Email:From"];
                var smtpclients = _Configuration["Email:URL"];
                var port = _Configuration["Email:Port"];
                var userName = _Configuration["Email:UserName"];
                var userPass = _Configuration["Email:Password"];
                var ssl = _Configuration["Email:EnableSSL"];





                // Create a MailMessage object
                MailMessage message = new()
                {
                    From = new MailAddress(emailSender) // Replace with your email address
                };

                message.To.Add(new MailAddress(email));
                message.Subject = subject;
                message.Body = htmlBody;
                message.IsBodyHtml = true; // Set to true to indicate that the body is HTML-formatted

                // Create a SmtpClient object
                SmtpClient smtpClient = new(smtpclients)
                {
                    Port = Convert.ToInt32(port), // Specify the port
                    Credentials = new NetworkCredential(userName, userPass), // Replace with your credentials
                    EnableSsl = Convert.ToBoolean(ssl) // Enable SSL/TLS
                }; // Replace with your SMTP server address

                // Send the email
                smtpClient.Send(message);
                _logger.LogError("Email sent successfully");
                return true;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the EmailService while executing the FlightEmailConfirmation function");
                return false;
            }

        }

    }
}
