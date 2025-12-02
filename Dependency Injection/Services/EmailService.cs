namespace Dependency_Injection.Services
{
    public class EmailService : IMessageServices
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email sent : {message}");
        }
    }
}