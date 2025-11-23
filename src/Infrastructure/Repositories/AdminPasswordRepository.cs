using Itmo.Dev.Platform.Postgres.Connection;
using Lab5.Application.Abstractions.Repositories;
using Npgsql;

namespace Lab5.Infrastructure.Repositories;

public class AdminPasswordRepository : IAdminPasswordRepository
{
    private readonly IPostgresConnectionProvider _connectionProvider;

    public AdminPasswordRepository(IPostgresConnectionProvider connectionProvider)
    {
        _connectionProvider = connectionProvider;
    }

    public string? GetAdminPassword()
    {
        const string sql = """
                           select * 
                           from admin_password
                           """;

        NpgsqlConnection connection = _connectionProvider.GetConnectionAsync(default).AsTask().GetAwaiter().GetResult();

        using var command = new NpgsqlCommand(sql, connection);

        using NpgsqlDataReader reader = command.ExecuteReader();

        if (reader.Read() is false)
            return null;

        return reader.GetString(0);
    }
}