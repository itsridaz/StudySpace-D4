using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudySpace.Interfaces;
using StudySpace.Models;
using StudySpace.Models.ViewModels;

namespace StudySpace.Controllers;

public class FocusController : BaseController
{
    private const string LastTaskKey = "Focus.LastTaskId";

    private readonly ITaskRepository _tasks;
    private readonly IStudySessionRepository _sessions;
    private readonly IStatsService _stats;
    private readonly INotificationService _notifications;
    private readonly UserManager<ApplicationUser> _userManager;

    public FocusController(ITaskRepository tasks, IStudySessionRepository sessions, IStatsService stats,
        INotificationService notifications, UserManager<ApplicationUser> userManager)
    {
        _tasks = tasks;
        _sessions = sessions;
        _stats = stats;
        _notifications = notifications;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        var vm = new FocusViewModel
        {
            PendingTasks = (await _tasks.GetAllAsync(UserId, null, "pending", null, null, "due")).ToList(),
            Stats = await _stats.GetSessionStatsAsync(UserId),
            Recent = (await _sessions.GetRecentAsync(UserId, 6)).ToList(),
            DailyGoalMinutes = user?.DailyGoalMinutes ?? 120,
            SelectedTaskId = HttpContext.Session.GetInt32(LastTaskKey) // session: remember the last chosen task
        };
        return View(vm);
    }

    /// <summary>Called by the timer (fetch) when a focus session finishes.</summary>
    [HttpPost]
    public async Task<IActionResult> Complete([FromBody] StudySession model)
    {
        if (model == null || !ModelState.IsValid)
            return BadRequest(new { errors = model == null ? new[] { "No data received." } : ModelErrors() });

        // The chosen task must belong to this student, otherwise it is ignored.
        if (model.TaskId.HasValue && await _tasks.GetByIdAsync(model.TaskId.Value, UserId) == null)
            model.TaskId = null;

        model.UserId = UserId;
        await _sessions.AddAsync(model);

        if (model.TaskId.HasValue) HttpContext.Session.SetInt32(LastTaskKey, model.TaskId.Value);
        else HttpContext.Session.Remove(LastTaskKey);

        _stats.Invalidate(UserId);
        var stats = await _stats.GetSessionStatsAsync(UserId);
        var recent = await _sessions.GetRecentAsync(UserId, 6);

        await _notifications.SendAsync(UserId, "success", "Focus session saved",
            $"{model.DurationMinutes} minutes of focus recorded. Take a short break!", HttpContext.Session);

        return Json(new { success = true, stats, recent });
    }
}
