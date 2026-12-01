using Microsoft.AspNetCore.Mvc;
using StudySpace.Interfaces;

namespace StudySpace.Controllers;

public class NotificationsController : BaseController
{
    private readonly INotificationService _notifications;

    public NotificationsController(INotificationService notifications) => _notifications = notifications;

    [HttpPost]
    public IActionResult Clear()
    {
        _notifications.Clear(HttpContext.Session);
        return Json(new { success = true });
    }
}
