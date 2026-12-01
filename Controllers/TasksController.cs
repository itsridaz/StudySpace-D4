using Microsoft.AspNetCore.Mvc;
using StudySpace.Interfaces;
using StudySpace.Models;

namespace StudySpace.Controllers;

public class TasksController : BaseController
{
    private readonly ITaskRepository _tasks;
    private readonly IStatsService _stats;
    private readonly INotificationService _notifications;

    public TasksController(ITaskRepository tasks, IStatsService stats, INotificationService notifications)
    {
        _tasks = tasks;
        _stats = stats;
        _notifications = notifications;
    }

    // The page itself. Data is loaded afterwards with fetch() from List().
    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> List(string search, string status, string priority, string subject, string sort)
    {
        var tasks = await _tasks.GetAllAsync(UserId, search, status, priority, subject, sort);
        var stats = await _tasks.GetStatsAsync(UserId);
        var subjects = await _tasks.GetSubjectsAsync(UserId);
        return Json(new { tasks, stats, subjects });
    }

    [HttpPost]
    public async Task<IActionResult> Save([FromBody] StudyTask model)
    {
        if (model == null || !ModelState.IsValid)
            return BadRequest(new { errors = model == null ? new[] { "No data received." } : ModelErrors() });

        model.UserId = UserId; // never trust a user id sent by the browser
        model.Title = model.Title.Trim();
        model.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        model.Subject = string.IsNullOrWhiteSpace(model.Subject) ? null : model.Subject.Trim();

        if (model.Id == 0)
        {
            model.Id = await _tasks.AddAsync(model);
        }
        else if (!await _tasks.UpdateAsync(model))
        {
            return NotFound(new { errors = new[] { "Task not found." } });
        }

        _stats.Invalidate(UserId); // cached dashboard numbers are now out of date

        if (model.DueDate.HasValue)
        {
            var due = model.DueDate.Value.Date;
            if (due == DateTime.Today || due == DateTime.Today.AddDays(1))
            {
                await _notifications.SendAsync(UserId, "warning", "Deadline coming up",
                    $"“{model.Title}” is due {(due == DateTime.Today ? "today" : "tomorrow")}.", HttpContext.Session);
            }
        }

        return Json(new { success = true, id = model.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Toggle(int id, bool completed)
    {
        var task = await _tasks.GetByIdAsync(id, UserId);
        if (task == null)
            return NotFound(new { errors = new[] { "Task not found." } });

        await _tasks.SetCompletedAsync(id, UserId, completed);
        _stats.Invalidate(UserId);

        if (completed)
        {
            await _notifications.SendAsync(UserId, "success", "Task completed",
                $"Great job finishing “{task.Title}”.", HttpContext.Session);
        }

        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _tasks.DeleteAsync(id, UserId))
            return NotFound(new { errors = new[] { "Task not found." } });

        _stats.Invalidate(UserId);
        return Json(new { success = true });
    }
}
