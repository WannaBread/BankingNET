namespace Lab5.Application.Contracts.Users;

public record AccountCreationResult
{
    public sealed record Success : AccountCreationResult;

    public sealed record Failure : AccountCreationResult;
}