using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using StudySpace.Interfaces;
using StudySpace.Models.ViewModels;

namespace StudySpace.ViewComponents;

/// <summary>The four summary cards at the top of the dashboard (reads cached statistics).</summary>
public class StatCardsViewComponent : ViewComponent
{
    private readonly IStatsService _stats;

    public StatCardsViewComponent(IStatsService stats) => _stats = stats;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        var model = new StatCardsViewModel
        {
            Tasks = await _stats.GetTaskStatsAsync(userId),
            Sessions = await _stats.GetSessionStatsAsync(userId)
        };
        return View(model);
    }
}
