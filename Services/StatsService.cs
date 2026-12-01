using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;
using StudySpace.Interfaces;
using StudySpace.Models;
using StudySpace.Models.ViewModels;

namespace StudySpace.Services;

/// <summary>
/// In-memory cache (IMemoryCache) in front of the aggregate queries used by the dashboard.
/// Each student has one cancellation token; cancelling it (Invalidate) removes all of that student's cached entries at once.
/// Entries also expire by themselves after 5 minutes.
/// </summary>
public class StatsService : IStatsService
{
    private static readonly ConcurrentDictionary<string, CancellationTokenSource> Sources = new();
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);

    private readonly IMemoryCache _cache;
    private readonly ITaskRepository _tasks;
    private readonly IStudySessionRepository _sessions;

    public StatsService(IMemoryCache cache, ITaskRepository tasks, IStudySessionRepository sessions)
    {
        _cache = cache;
        _tasks = tasks;
        _sessions = sessions;
    }

    public Task<TaskStats> GetTaskStatsAsync(string userId) =>
        GetOrLoad(userId, "task-stats", () => _tasks.GetStatsAsync(userId));

    public Task<SessionStats> GetSessionStatsAsync(string userId) =>
        GetOrLoad(userId, "session-stats", () => _sessions.GetStatsAsync(userId));

    public Task<List<StudyTask>> GetUpcomingAsync(string userId) =>
        GetOrLoad(userId, "upcoming", async () => (await _tasks.GetUpcomingAsync(userId, 5)).ToList());

    public Task<List<DayValue>> GetWeeklyMinutesAsync(string userId) =>
        GetOrLoad(userId, "weekly-minutes", () => _sessions.GetMinutesPerDayAsync(userId, 7));

    public void Invalidate(string userId)
    {
        if (Sources.TryRemove(userId, out var source))
        {
            source.Cancel();
        }
    }

    private Task<T> GetOrLoad<T>(string userId, string key, Func<Task<T>> load) =>
        _cache.GetOrCreateAsync($"{userId}:{key}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = Lifetime;
            var source = Sources.GetOrAdd(userId, _ => new CancellationTokenSource());
            entry.AddExpirationToken(new CancellationChangeToken(source.Token));
            return await load();
        });
}
