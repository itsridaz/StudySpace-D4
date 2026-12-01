using Microsoft.AspNetCore.SignalR;
using StudySpace.Hubs;
using StudySpace.Interfaces;
using StudySpace.Models;

namespace StudySpace.Services;

/// <summary>
/// Sends notifications in real time with SignalR and keeps the latest 10 in the user's ASP.NET session,
/// so the bell icon still shows them after the page is reloaded.
/// </summary>
public class NotificationService : INotificationService
{
    private const string SessionKey = "Notifications";
    private readonly IHubContext<NotificationHub> _hub;

    public NotificationService(IHubContext<NotificationHub> hub) => _hub = hub;

    public async Task SendAsync(string userId, string type, string title, string message, ISession session = null)
    {
        var notification = new NotificationMessage { Type = type, Title = title, Message = message };

        if (session != null)
        {
            var list = session.GetObject<List<NotificationMessage>>(SessionKey) ?? new List<NotificationMessage>();
            list.Insert(0, notification);
            if (list.Count > 10) list.RemoveRange(10, list.Count - 10);
            session.SetObject(SessionKey, list);
        }

        // Clients.User(...) targets every open tab/device of this logged-in student (matched by the NameIdentifier claim).
        await _hub.Clients.User(userId).SendAsync("ReceiveNotification", notification);
    }

    public List<NotificationMessage> GetAll(ISession session) =>
        session.GetObject<List<NotificationMessage>>(SessionKey) ?? new List<NotificationMessage>();

    public void Clear(ISession session) => session.Remove(SessionKey);
}
