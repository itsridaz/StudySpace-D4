using Dapper;
using StudySpace.Data;
using StudySpace.Interfaces;
using StudySpace.Models;
using StudySpace.Models.ViewModels;

namespace StudySpace.Repositories;

/// <summary>Session-specific queries. Add/GetById/Delete are inherited from Repository&lt;StudySession&gt;.</summary>
public class StudySessionRepository : Repository<StudySession>, IStudySessionRepository
{
    public StudySessionRepository(DbConnectionFactory factory) : base(factory)
    {
    }

    public async Task<SessionStats> GetStatsAsync(string userId)
    {
        const string sql = @"
            SELECT COUNT(*) AS TotalSessions,
                   ISNULL(SUM(DurationMinutes), 0) AS TotalMinutes,
                   ISNULL(SUM(CASE WHEN CAST(CompletedAt AS date) = CAST(SYSDATETIME() AS date) THEN 1 ELSE 0 END), 0) AS TodaySessions,
                   ISNULL(SUM(CASE WHEN CAST(CompletedAt AS date) = CAST(SYSDATETIME() AS date) THEN DurationMinutes ELSE 0 END), 0) AS TodayMinutes,
                   ISNULL(SUM(CASE WHEN CompletedAt >= DATEADD(day, -6, CAST(SYSDATETIME() AS date)) THEN DurationMinutes ELSE 0 END), 0) AS WeekMinutes
            FROM StudySessions WHERE UserId = @UserId";
        using var conn = Factory.CreateConnection();
        return await conn.QuerySingleAsync<SessionStats>(sql, new { UserId = userId });
    }

    public async Task<IEnumerable<StudySession>> GetTodayAsync(string userId)
    {
        const string sql = @"
            SELECT s.Id, s.UserId, s.TaskId, s.DurationMinutes, s.CompletedAt, t.Title AS TaskTitle
            FROM StudySessions s
            LEFT JOIN StudyTasks t ON t.Id = s.TaskId
            WHERE s.UserId = @UserId AND CAST(s.CompletedAt AS date) = CAST(SYSDATETIME() AS date)
            ORDER BY s.CompletedAt DESC";
        using var conn = Factory.CreateConnection();
        return await conn.QueryAsync<StudySession>(sql, new { UserId = userId });
    }

    public async Task<IEnumerable<StudySession>> GetRecentAsync(string userId, int count)
    {
        const string sql = @"
            SELECT TOP (@Count) s.Id, s.UserId, s.TaskId, s.DurationMinutes, s.CompletedAt, t.Title AS TaskTitle
            FROM StudySessions s
            LEFT JOIN StudyTasks t ON t.Id = s.TaskId
            WHERE s.UserId = @UserId
            ORDER BY s.CompletedAt DESC";
        using var conn = Factory.CreateConnection();
        return await conn.QueryAsync<StudySession>(sql, new { UserId = userId, Count = count });
    }

    public async Task<List<DayValue>> GetMinutesPerDayAsync(string userId, int days)
    {
        const string sql = @"
            SELECT CAST(CompletedAt AS date) AS [Date], SUM(DurationMinutes) AS [Value]
            FROM StudySessions
            WHERE UserId = @UserId
              AND CompletedAt >= DATEADD(day, -(@Days - 1), CAST(SYSDATETIME() AS date))
            GROUP BY CAST(CompletedAt AS date)";
        using var conn = Factory.CreateConnection();
        var rows = await conn.QueryAsync<DayValue>(sql, new { UserId = userId, Days = days });
        return DayValue.FillDays(rows, days);
    }
}
