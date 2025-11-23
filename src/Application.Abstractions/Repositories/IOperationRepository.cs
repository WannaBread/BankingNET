using Lab5.Application.Models.Users;

namespace Lab5.Application.Abstractions.Repositories;

public interface IOperationRepository
{
    IEnumerable<Operation>? ListByUserId(long userId);

    void AddOperation(Operation operation);
}