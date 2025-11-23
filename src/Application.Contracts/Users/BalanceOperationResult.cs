namespace Lab5.Application.Contracts.Users;

public record BalanceOperationResult
{
    private BalanceOperationResult() { }

    public sealed record Success : BalanceOperationResult;

    public sealed record Failure : BalanceOperationResult;
}