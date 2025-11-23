using Itmo.Dev.Platform.Postgres.Connection;
using Itmo.Dev.Platform.Postgres.Extensions;
using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Models.Users;
using Npgsql;

namespace Lab5.Infrastructure.Repositories;

public class OperationRepository : IOperationRepository
{
    private readonly IPostgresConnectionProvider _connectionProvider;

    public OperationRepository(IPostgresConnectionProvider connectionProvider)
    {
        _connectionProvider = connectionProvider;
    }

    public void AddOperation(Operation operation)
    {
        const string sql = """
                           insert into operations_history (user_id, operation_type, amount, operation_date)
                           values (:userId, :operationType, :amount, :operationDate);
                           """;

        NpgsqlConnection connection = _connectionProvider.GetConnectionAsync(default).AsTask().GetAwaiter().GetResult();

        using NpgsqlCommand command = new NpgsqlCommand(sql, connection)
            .AddParameter("userId", operation.UserId)
            .AddParameter("operationType", operation.Type)
            .AddParameter("amount", operation.Amount)
            .AddParameter("operationDate", operation.Timestamp);

        command.ExecuteNonQuery();
    }

    public IEnumerable<Operation>? ListByUserId(long userId)
    {
        const string sql = """
                           select operation_id, user_id, operation_type, amount, operation_date
                           from operations_history
                           where user_id = :userId;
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

        using NpgsqlCommand command = new NpgsqlCommand(sql, connection).AddParameter("userId", userId);
        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            yield return new Operation(
                reader.GetInt64(0),
                reader.GetInt64(1),
                reader.GetFieldValue<OperationType>(2),
                reader.GetInt64(3),
                reader.GetDateTime(4));
        }
    }
}