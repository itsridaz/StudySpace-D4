using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudySpace.Interfaces;
using StudySpace.Models;
using StudySpace.Models.ViewModels;

namespace StudySpace.Controllers;

public class DashboardController : BaseController
{
    private readonly ITaskRepository _tasks;
    private readonly INoteRepository _notes;
    private readonly IStudySessionRepository _sessions;
    private readonly IStatsService _stats;
    private readonly INotificationService _notifications;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(ITaskRepository tasks, INoteRepository notes, IStudySessionRepository sessions,
        IStatsService stats, INotificationService notifications, UserManager<ApplicationUser> userManager)
    {
        _tasks = tasks;
        _notes = notes;
        _sessions = sessions;
        _stats = stats;
        _notifications = notifications;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        var hour = DateTime.Now.Hour;

        var vm = new DashboardViewModel
        {
            FullName = string.IsNullOrWhiteSpace(user?.FullName) ? "Student" : user.FullName,
            Greeting = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening",
            DailyGoalMinutes = user?.DailyGoalMinutes ?? 120,
            NoteCount = await _notes.CountAsync(UserId),
            Tasks = await _stats.GetTaskStatsAsync(UserId),            // cached
            Sessions = await _stats.GetSessionStatsAsync(UserId),      // cached
            WeeklyMinutes = await _stats.GetWeeklyMinutesAsync(UserId),// cached
            Recent = (await _tasks.GetRecentAsync(UserId, 5)).ToList(),
            TodaySessions = (await _sessions.GetTodayAsync(UserId)).ToList()
        };

        // Session state: remind about overdue tasks once per login session, not on every dashboard visit.
        if (HttpContext.Session.GetString("OverdueReminderShown") == null)
        {
            HttpContext.Session.SetString("OverdueReminderShown", "1");
            if (vm.Tasks.Overdue > 0)
            {
                await _notifications.SendAsync(UserId, "warning", "Overdue tasks",
                    $"You have {vm.Tasks.Overdue} overdue task(s). Check your planner.", HttpContext.Session);
            }
        }

        return View(vm);
    }
}
