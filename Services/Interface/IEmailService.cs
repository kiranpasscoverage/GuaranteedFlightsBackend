namespace Services.Interface
{
    public interface IEmailService
    {
        /// <summary>
        /// Send an email to the customer regarding flight details
        /// </summary>
        /// <param name="email"></param>
        /// <param name="subject"></param>
        /// <param name="htmlBody"></param>
        /// <returns></returns>
        bool SendEmail(string email, string subject, string htmlBody);
    }
}
