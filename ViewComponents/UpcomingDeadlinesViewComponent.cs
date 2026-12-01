using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using StudySpace.Interfaces;

namespace StudySpace.ViewComponents;

/// <summary>The "Upcoming deadlines" card (next 5 pending tasks that have a due date).</summary>
public class UpcomingDeadlinesViewComponent : ViewComponent
{
    private readonly IStatsService _stats;

    public UpcomingDeadlinesViewComponent(IStatsService stats) => _stats = stats;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        return View(await _stats.GetUpcomingAsync(userId));
    }
}
