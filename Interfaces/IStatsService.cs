using StudySpace.Models;
using StudySpace.Models.ViewModels;

namespace StudySpace.Interfaces;

/// <summary>Cached (in-memory) read access to the dashboard numbers. Call Invalidate after any write.</summary>
public interface IStatsService
{
    Task<TaskStats> GetTaskStatsAsync(string userId);
    Task<SessionStats> GetSessionStatsAsync(string userId);
    Task<List<StudyTask>> GetUpcomingAsync(string userId);
    Task<List<DayValue>> GetWeeklyMinutesAsync(string userId);
    void Invalidate(string userId);
}
