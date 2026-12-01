namespace StudySpace.Models;

/// <summary>A notification pushed to the browser with SignalR and kept in the user's ASP.NET session.</summary>
public class NotificationMessage
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Type { get; set; } = "info";      // success | info | warning
    public string Title { get; set; }
    public string Message { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
