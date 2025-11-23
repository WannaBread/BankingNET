using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.Users;

namespace Lab5.Application.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IOperationRepository _operationRepository;
    private readonly CurrentUserService _currentUserService;

    public UserService(
        IUserRepository repository,
        IOperationRepository operationRepository,
        CurrentUserService currentUserService)
    {
        _repository = repository;
        _currentUserService = currentUserService;
        _operationRepository = operationRepository;
    }

    public UserLoginResult Login(string username, string pin)
    {
        User? user = _repository.FindUserByUsername(username);

        if (user is null)
        {
            return new UserLoginResult.Failure();
        }

        if (user.Pin != pin)
        {
            return new UserLoginResult.Failure();
        }

        _currentUserService.User = user;
        return new UserLoginResult.Success();
    }

    public FindUserResult FindUser(string username)
    {
        User? user = _repository.FindUserByUsername(username);

        if (user is null)
        {
            return new FindUserResult.NotFound();
        }

        return new FindUserResult.Success();
    }

    public void CreateAccount(string username, string pin)
    {
        _repository.CreateUser(username, pin);
    }

    public BalanceOperationResult UpdateBalance(long amount)
    {
        if (_currentUserService.User is null)
        {
            return new BalanceOperationResult.Failure();
        }

        if (_currentUserService.User.Balance + amount < 0)
        {
            return new BalanceOperationResult.Failure();
        }

        _repository.UpdateBalance(_currentUserService.User.Username, amount);
        _operationRepository.AddOperation(new Operation(
            0,
            _currentUserService.User.Id,
            amount > 0 ? OperationType.Deposit : OperationType.Withdraw,
            amount,
            DateTime.Now));
        _currentUserService.User = _currentUserService.User with { Balance = _currentUserService.User.Balance + amount };
        return new BalanceOperationResult.Success();
    }

    public ListHistoryResult ListHistory()
    {
        if (_currentUserService.User is null)
        {
            return new ListHistoryResult.Failure();
        }

        return new ListHistoryResult.Success(_operationRepository.ListByUserId(_currentUserService.User.Id));
    }
}