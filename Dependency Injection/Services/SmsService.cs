namespace Dependency_Injection.Services
{
    public class SmsService : IMessageServices
    {
        public void Send(string message)
        {
            Console.WriteLine($"SMS sent : {message}");
        }
    }
}