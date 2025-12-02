//using System;

//public interface IMessageService
//{
//    void Send(string message);
//}

//public class EmailService : IMessageService
//{
//    public void Send(string message)
//    {
//        Console.WriteLine($"Email: {message}");
//    }
//}
//public class SMSservice : IMessageService
//{
//    public void Send(string message)
//    {
//        Console.WriteLine($"SMS : {message}");
//    }
//}

//public class Notification
//{
//    private readonly IMessageService _messageService;
//    public Notification(IMessageService messageService)
//    {
//        _messageService = messageService;
//    }

//    public void Notify()
//    {
//        _messageService.Send("HEllo");
//    }
//}

//public class Program
//{
//    public static void Main()
//    {
//        var notification1 = new Notification(new EmailService());
//        notification1.Notify();

//        var notification2 = new Notification(new SMSservice());
//        notification2.Notify();
//    }
//}