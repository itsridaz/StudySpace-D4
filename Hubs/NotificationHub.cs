using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace StudySpace.Hubs;

/// <summary>
/// The browser connects to this hub (/hubs/notifications). The server pushes messages to it
/// through IHubContext, so the hub itself needs no methods. Only logged-in students may connect.
/// </summary>
[Authorize]
public class NotificationHub : Hub
{
}
