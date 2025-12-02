//using System;
//public class EmailService
//{
//    public void Send(string message)
//    {
//        Console.WriteLine($"Email sent: {message}");
//    }
//}

//public class Notification
//{
//    private EmailService _emailservice;
//    public Notification(EmailService emailService)
//    {
//        _emailservice = emailService;
//    }
//    public void Notify()
//    {
//        _emailservice.Send("Hello");
//    }
//}

//public class NoDependency
//{
//    public static void Main()
//    {

//        var notification = new Notification(new EmailService());
//        notification.Notify();
//    }
//}
