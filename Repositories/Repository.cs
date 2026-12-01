using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using Dapper;
using StudySpace.Data;
using StudySpace.Interfaces;
using StudySpace.Models;

namespace StudySpace.Repositories;

/// <summary>
/// Generic Dapper repository. It builds the CRUD SQL once per entity type from the class itself:
/// table = class name + "s" (StudyTask -> StudyTasks), columns = public properties.
/// Specific repositories inherit from it and add their own queries.
/// </summary>
public class Repository<T> : IRepository<T> where T : class, IEntity
{
    protected readonly DbConnectionFactory Factory;

    // Built from our own class names/properties (code), never from user input, so it is safe to put in SQL text.
    protected static readonly string TableName = typeof(T).Name + "s";

    private static readonly PropertyInfo[] MappedProperties = typeof(T).GetProperties()
        .Where(p => p.CanRead && p.CanWrite && p.GetCustomAttribute<NotMappedAttribute>() == null)
        .ToArray();

    // Columns we write ourselves: not Id, not columns the database fills in.
    private static readonly string[] WriteColumns = MappedProperties
        .Where(p => p.Name != "Id" && p.GetCustomAttribute<DbManagedAttribute>() == null)
        .Select(p => p.Name)
        .ToArray();

    private static readonly string SelectColumns = string.Join(", ", MappedProperties.Select(p => p.Name));

    private static readonly string InsertSql =
        $"INSERT INTO {TableName} ({string.Join(", ", WriteColumns)}) OUTPUT INSERTED.Id " +
        $"VALUES ({string.Join(", ", WriteColumns.Select(c => "@" + c))})";

    // UserId is never changed by an update; it is only used to make sure the row belongs to the caller.
    private static readonly string UpdateSql =
        $"UPDATE {TableName} SET {string.Join(", ", WriteColumns.Where(c => c != "UserId").Select(c => c + " = @" + c))} " +
        "WHERE Id = @Id AND UserId = @UserId";

    public Repository(DbConnectionFactory factory) => Factory = factory;

    public virtual async Task<T> GetByIdAsync(int id, string userId)
    {
        using var conn = Factory.CreateConnection();
        return await conn.QuerySingleOrDefaultAsync<T>(
            $"SELECT {SelectColumns} FROM {TableName} WHERE Id = @Id AND UserId = @UserId",
            new { Id = id, UserId = userId });
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(string userId)
    {
        using var conn = Factory.CreateConnection();
        return await conn.QueryAsync<T>(
            $"SELECT {SelectColumns} FROM {TableName} WHERE UserId = @UserId ORDER BY Id DESC",
            new { UserId = userId });
    }

    public virtual async Task<int> AddAsync(T entity)
    {
        using var conn = Factory.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(InsertSql, entity);
    }

    public virtual async Task<bool> UpdateAsync(T entity)
    {
        using var conn = Factory.CreateConnection();
        return await conn.ExecuteAsync(UpdateSql, entity) > 0;
    }

    public virtual async Task<bool> DeleteAsync(int id, string userId)
    {
        using var conn = Factory.CreateConnection();
        return await conn.ExecuteAsync(
            $"DELETE FROM {TableName} WHERE Id = @Id AND UserId = @UserId",
            new { Id = id, UserId = userId }) > 0;
    }
}
