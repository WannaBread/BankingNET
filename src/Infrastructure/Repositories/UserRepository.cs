using Itmo.Dev.Platform.Postgres.Connection;
using Itmo.Dev.Platform.Postgres.Extensions;
using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Models.Users;
using Npgsql;

namespace Lab5.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IPostgresConnectionProvider _connectionProvider;

    public UserRepository(IPostgresConnectionProvider connectionProvider)
    {
        _connectionProvider = connectionProvider;
    }

    public User? FindUserByUsername(string username)
    {
        const string sql = """
                           select user_id, user_name, user_role, user_pin, user_balance 
                           from users
                           where user_name = :username;
                           """;

        NpgsqlConnection? connection = _connectionProvider.GetConnectionAsync(default).AsTask().GetAwaiter().GetResult();

        using NpgsqlCommand command = new NpgsqlCommand(sql, connection)
            .AddParameter("username", username);

        using NpgsqlDataReader reader = command.ExecuteReader();

        if (reader.Read() is false)
            return null;

        return new User(
            Id: reader.GetInt64(0),
            Username: reader.GetString(1),
            Role: reader.GetFieldValue<UserRole>(2),
            Pin: reader.GetString(3),
            Balance: reader.GetInt64(4));
    }

    public void CreateUser(string username, string pin)
    {
        const string sql = """
                           insert into users (user_name, user_role, user_pin, user_balance)
                           values (:username, :role, :pincode, :balance);
                           """;

        NpgsqlConnection connection = _connectionProvider.GetConnectionAsync(default).AsTask().GetAwaiter().GetResult();

        using NpgsqlCommand command = new NpgsqlCommand(sql, connection)
            .AddParameter("username", username)
            .AddParameter("role", UserRole.Customer)
            .AddParameter("pincode", pin)
            .AddParameter("balance", 0);
        command.ExecuteNonQuery();
    }

    public void UpdateBalance(string username, long amount)
    {
        const string sql = """
                           update users
                           set user_balance = user_balance + :amount
                           where user_name = :username;
                           """;

        ValueTask<NpgsqlConnection> connectionTask = _connectionProvider.GetConnectionAsync(default);

        NpgsqlConnection connection;
        if (connectionTask.IsCompleted)
        {
            connection = connectionTask.Result;
        }
        else
        {
            connection = connectionTask.AsTask().GetAwaiter().GetResult();
        }

        using NpgsqlCommand command = new NpgsqlCommand(sql, connection)
            .AddParameter("amount", amount)
            .AddParameter("username", username);
        command.ExecuteNonQuery();
    }
}