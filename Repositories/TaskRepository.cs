using System.Text;
using Dapper;
using StudySpace.Data;
using StudySpace.Interfaces;
using StudySpace.Models;
using StudySpace.Models.ViewModels;

namespace StudySpace.Repositories;

/// <summary>Task-specific queries. Basic CRUD is inherited from Repository&lt;StudyTask&gt;.</summary>
public class TaskRepository : Repository<StudyTask>, ITaskRepository
{
    private const string Columns = "Id, UserId, Title, Description, Subject, Priority, DueDate, IsCompleted, CreatedAt, CompletedAt";

    public TaskRepository(DbConnectionFactory factory) : base(factory)
    {
    }

    public async Task<IEnumerable<StudyTask>> GetAllAsync(string userId, string search, string status, string priority, string subject, string sort)
    {
        var sql = new StringBuilder($"SELECT {Columns} FROM StudyTasks WHERE UserId = @UserId");
        var p = new DynamicParameters();
        p.Add("UserId", userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql.Append(" AND (Title LIKE @Search OR Description LIKE @Search OR Subject LIKE @Search)");
            p.Add("Search", "%" + search.Trim() + "%");
        }

        switch (status)
        {
            case "pending": sql.Append(" AND IsCompleted = 0"); break;
            case "completed": sql.Append(" AND IsCompleted = 1"); break;
            case "overdue": sql.Append(" AND IsCompleted = 0 AND DueDate < CAST(SYSDATETIME() AS date)"); break;
        }

        if (priority == "Low" || priority == "Medium" || priority == "High")
        {
            sql.Append(" AND Priority = @Priority");
            p.Add("Priority", priority);
        }

        if (!string.IsNullOrWhiteSpace(subject))
        {
            sql.Append(" AND Subject = @Subject");
            p.Add("Subject", subject);
        }

        // ORDER BY cannot be a parameter, so only these fixed, hard-coded fragments are ever used.
        var orderBy = sort switch
        {
            "due" => "CASE WHEN DueDate IS NULL THEN 1 ELSE 0 END, DueDate ASC",
            "priority" => "CASE Priority WHEN 'High' THEN 0 WHEN 'Medium' THEN 1 ELSE 2 END, CreatedAt DESC",
            "title" => "Title ASC",
            "oldest" => "CreatedAt ASC",
            _ => "CreatedAt DESC"
        };
        sql.Append(" ORDER BY ").Append(orderBy);

        using var conn = Factory.CreateConnection();
        return await conn.QueryAsync<StudyTask>(sql.ToString(), p);
    }

    // Overrides the generic delete: sessions keep their history but lose the link to the deleted task.
    public override async Task<bool> DeleteAsync(int id, string userId)
    {
        const string sql = @"
            UPDATE StudySessions SET TaskId = NULL WHERE TaskId = @Id AND UserId = @UserId;
            DELETE FROM StudyTasks WHERE Id = @Id AND UserId = @UserId;
            SELECT @@ROWCOUNT;";
        using var conn = Factory.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(sql, new { Id = id, UserId = userId }) > 0;
    }

    public async Task<bool> SetCompletedAsync(int id, string userId, bool completed)
    {
        const string sql = @"
            UPDATE StudyTasks
            SET IsCompleted = @Completed,
                CompletedAt = CASE WHEN @Completed = 1 THEN SYSDATETIME() ELSE NULL END
            WHERE Id = @Id AND UserId = @UserId";
        using var conn = Factory.CreateConnection();
        return await conn.ExecuteAsync(sql, new { Id = id, UserId = userId, Completed = completed }) > 0;
    }

    public async Task<TaskStats> GetStatsAsync(string userId)
    {
        const string sql = @"
            SELECT COUNT(*) AS Total,
                   ISNULL(SUM(CASE WHEN IsCompleted = 1 THEN 1 ELSE 0 END), 0) AS Completed,
                   ISNULL(SUM(CASE WHEN IsCompleted = 0 THEN 1 ELSE 0 END), 0) AS Pending,
                   ISNULL(SUM(CASE WHEN IsCompleted = 0 AND DueDate < CAST(SYSDATETIME() AS date) THEN 1 ELSE 0 END), 0) AS Overdue
            FROM StudyTasks WHERE UserId = @UserId";
        using var conn = Factory.CreateConnection();
        return await conn.QuerySingleAsync<TaskStats>(sql, new { UserId = userId });
    }

    public async Task<IEnumerable<StudyTask>> GetUpcomingAsync(string userId, int count)
    {
        var sql = $@"
            SELECT TOP (@Count) {Columns} FROM StudyTasks
            WHERE UserId = @UserId AND IsCompleted = 0 AND DueDate IS NOT NULL
            ORDER BY DueDate ASC";
        using var conn = Factory.CreateConnection();
        return await conn.QueryAsync<StudyTask>(sql, new { UserId = userId, Count = count });
    }

    public async Task<IEnumerable<StudyTask>> GetRecentAsync(string userId, int count)
    {
        var sql = $"SELECT TOP (@Count) {Columns} FROM StudyTasks WHERE UserId = @UserId ORDER BY CreatedAt DESC";
        using var conn = Factory.CreateConnection();
        return await conn.QueryAsync<StudyTask>(sql, new { UserId = userId, Count = count });
    }

    public async Task<IEnumerable<string>> GetSubjectsAsync(string userId)
    {
        const string sql = @"
            SELECT DISTINCT Subject FROM StudyTasks
            WHERE UserId = @UserId AND Subject IS NOT NULL AND Subject <> ''
            ORDER BY Subject";
        using var conn = Factory.CreateConnection();
        return await conn.QueryAsync<string>(sql, new { UserId = userId });
    }

    public async Task<List<DayValue>> GetCompletedPerDayAsync(string userId, int days)
    {
        const string sql = @"
            SELECT CAST(CompletedAt AS date) AS [Date], COUNT(*) AS [Value]
            FROM StudyTasks
            WHERE UserId = @UserId AND IsCompleted = 1 AND CompletedAt IS NOT NULL
              AND CompletedAt >= DATEADD(day, -(@Days - 1), CAST(SYSDATETIME() AS date))
            GROUP BY CAST(CompletedAt AS date)";
        using var conn = Factory.CreateConnection();
        var rows = await conn.QueryAsync<DayValue>(sql, new { UserId = userId, Days = days });
        return DayValue.FillDays(rows, days);
    }
}
