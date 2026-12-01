using StudySpace.Models;
using StudySpace.Models.ViewModels;

namespace StudySpace.Interfaces;

public interface IStudySessionRepository : IRepository<StudySession>
{
    Task<SessionStats> GetStatsAsync(string userId);
    Task<IEnumerable<StudySession>> GetTodayAsync(string userId);
    Task<IEnumerable<StudySession>> GetRecentAsync(string userId, int count);
    Task<List<DayValue>> GetMinutesPerDayAsync(string userId, int days);
}
