using System.Data;
using Microsoft.Data.SqlClient;

namespace StudySpace.Data;

/// <summary>
/// Creates a new SQL Server connection for Dapper. Repositories ask this class for a
/// connection instead of knowing the connection string themselves.
/// </summary>
public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");
    }

    public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
}
