namespace Lab5.Application.Models.Users;

public record Operation(long Id, long UserId, OperationType Type, long Amount, DateTime Timestamp)
{
    public string ConvertToString()
    {
        return $"Operation {Id} for user {UserId} of type {Type} with amount {Amount} at {Timestamp}";
    }
}
