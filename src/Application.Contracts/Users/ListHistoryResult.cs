using Lab5.Application.Models.Users;

namespace Lab5.Application.Contracts.Users;

public record ListHistoryResult(IEnumerable<Operation>? History)
{
    public sealed record Success(IEnumerable<Operation>? Hist) : ListHistoryResult(Hist);

    public sealed record Failure(IEnumerable<Operation>? Hist = null) : ListHistoryResult(Hist);
}