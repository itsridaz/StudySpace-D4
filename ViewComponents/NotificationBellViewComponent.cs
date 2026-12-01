using Microsoft.AspNetCore.Mvc;
using StudySpace.Interfaces;

namespace StudySpace.ViewComponents;

/// <summary>The bell icon in the top bar. Shows the notifications stored in this browser session.</summary>
public class NotificationBellViewComponent : ViewComponent
{
    private readonly INotificationService _notifications;

    public NotificationBellViewComponent(INotificationService notifications) => _notifications = notifications;

    public IViewComponentResult Invoke() => View(_notifications.GetAll(HttpContext.Session));
}
