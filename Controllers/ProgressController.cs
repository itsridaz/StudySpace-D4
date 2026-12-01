using Microsoft.AspNetCore.Mvc;
using StudySpace.Interfaces;
using StudySpace.Models.ViewModels;

namespace StudySpace.Controllers;

public class ProgressController : BaseController
{
    private readonly ITaskRepository _tasks;
    private readonly IStudySessionRepository _sessions;
    private readonly IStatsService _stats;

    public ProgressController(ITaskRepository tasks, IStudySessionRepository sessions, IStatsService stats)
    {
        _tasks = tasks;
        _sessions = sessions;
        _stats = stats;
    }

    public async Task<IActionResult> Index()
    {
        const int days = 14;
        var vm = new ProgressViewModel
        {
            Tasks = await _stats.GetTaskStatsAsync(UserId),        // cached
            Sessions = await _stats.GetSessionStatsAsync(UserId),  // cached
            FocusPerDay = await _sessions.GetMinutesPerDayAsync(UserId, days),
            TasksCompletedPerDay = await _tasks.GetCompletedPerDayAsync(UserId, days),
            RecentSessions = (await _sessions.GetRecentAsync(UserId, 10)).ToList()
        };
        return View(vm);
    }
}
