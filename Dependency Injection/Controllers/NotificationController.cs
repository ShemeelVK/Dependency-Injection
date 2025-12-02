using Microsoft.AspNetCore.Mvc;
using Dependency_Injection.Models;
using Dependency_Injection.Services;

[ApiController]
[Route("api/[controller]")]

public class NotificationController : ControllerBase
{
    private readonly Notification _notification;

    public NotificationController(Notification notification)
    {
        _notification = notification;
    }

    [HttpGet("Send")]

    public IActionResult SendMessage()
    {
        _notification.Notify();
        return Ok("Message sent successfully");
    }
}