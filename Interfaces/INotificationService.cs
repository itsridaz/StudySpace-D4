using StudySpace.Models;

namespace StudySpace.Interfaces;

public interface INotificationService
{
    /// <summary>Pushes a notification to all of the user's open browser tabs (SignalR) and, if a session is given, remembers it there.</summary>
    Task SendAsync(string userId, string type, string title, string message, ISession session = null);
    List<NotificationMessage> GetAll(ISession session);
    void Clear(ISession session);
}
