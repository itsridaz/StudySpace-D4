using System.Text;
using Dapper;
using StudySpace.Data;
using StudySpace.Interfaces;
using StudySpace.Models;

namespace StudySpace.Repositories;

/// <summary>Note-specific queries. Basic CRUD is inherited from Repository&lt;StudyNote&gt;.</summary>
public class NoteRepository : Repository<StudyNote>, INoteRepository
{
    private const string Columns = "Id, UserId, Title, Content, Category, CreatedAt, UpdatedAt";

    public NoteRepository(DbConnectionFactory factory) : base(factory)
    {
    }

    public async Task<IEnumerable<StudyNote>> GetAllAsync(string userId, string search, string category)
    {
        var sql = new StringBuilder($"SELECT {Columns} FROM StudyNotes WHERE UserId = @UserId");
        var p = new DynamicParameters();
        p.Add("UserId", userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql.Append(" AND (Title LIKE @Search OR Content LIKE @Search OR Category LIKE @Search)");
            p.Add("Search", "%" + search.Trim() + "%");
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            sql.Append(" AND Category = @Category");
            p.Add("Category", category);
        }

        sql.Append(" ORDER BY UpdatedAt DESC");

        using var conn = Factory.CreateConnection();
        return await conn.QueryAsync<StudyNote>(sql.ToString(), p);
    }

    // Overrides the generic update so that UpdatedAt is refreshed too.
    public override async Task<bool> UpdateAsync(StudyNote note)
    {
        const string sql = @"
            UPDATE StudyNotes
            SET Title = @Title, Content = @Content, Category = @Category, UpdatedAt = SYSDATETIME()
            WHERE Id = @Id AND UserId = @UserId";
        using var conn = Factory.CreateConnection();
        return await conn.ExecuteAsync(sql, note) > 0;
    }

    public async Task<IEnumerable<string>> GetCategoriesAsync(string userId)
    {
        const string sql = @"
            SELECT DISTINCT Category FROM StudyNotes
            WHERE UserId = @UserId AND Category IS NOT NULL AND Category <> ''
            ORDER BY Category";
        using var conn = Factory.CreateConnection();
        return await conn.QueryAsync<string>(sql, new { UserId = userId });
    }

    public async Task<int> CountAsync(string userId)
    {
        using var conn = Factory.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM StudyNotes WHERE UserId = @UserId", new { UserId = userId });
    }
}
