using StudySpace.Models;
using StudySpace.Models.ViewModels;

namespace StudySpace.Interfaces;

/// <summary>CRUD comes from IRepository&lt;StudyTask&gt;; the members below are task-specific queries.</summary>
public interface ITaskRepository : IRepository<StudyTask>
{
    Task<IEnumerable<StudyTask>> GetAllAsync(string userId, string search, string status, string priority, string subject, string sort);
    Task<bool> SetCompletedAsync(int id, string userId, bool completed);
    Task<TaskStats> GetStatsAsync(string userId);
    Task<IEnumerable<StudyTask>> GetUpcomingAsync(string userId, int count);
    Task<IEnumerable<StudyTask>> GetRecentAsync(string userId, int count);
    Task<IEnumerable<string>> GetSubjectsAsync(string userId);
    Task<List<DayValue>> GetCompletedPerDayAsync(string userId, int days);
}
