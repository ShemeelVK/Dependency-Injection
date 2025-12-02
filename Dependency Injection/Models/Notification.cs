using Dependency_Injection.Services;

namespace Dependency_Injection.Models
{
    public class Notification
    {
        private readonly IEnumerable<IMessageServices> _messageservice;
        public Notification(IEnumerable<IMessageServices> messageservice)
        {
            _messageservice = messageservice;
        }
        public void Notify()
        {
            foreach(var s in _messageservice)
            {
                s.Send("Hello from notification");
            }
        }
    }
}
