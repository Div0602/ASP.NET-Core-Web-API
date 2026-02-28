using CityInfo.API.Interfaces;

namespace CityInfo.API.Services
{
    public class LocalMailService : IMailService
    {
        private string _mailTo = "admin@localhost.com";
        private string _mailFrom = "noreply@localhost.com";

        public void Send(string subject, string message)
        {
            // Logic to send email
            Console.WriteLine($"Mail from {_mailFrom} to {_mailTo}, with LocalMailService.");
            Console.WriteLine($"Subject: {subject}");
            Console.WriteLine($"Message: {message}");
        }
    }
}
