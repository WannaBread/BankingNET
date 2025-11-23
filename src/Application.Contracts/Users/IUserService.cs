namespace Lab5.Application.Contracts.Users;

public interface IUserService
{
    public UserLoginResult Login(string username, string pin);

    public FindUserResult FindUser(string username);

    public void CreateAccount(string username, string pin);

    public ListHistoryResult ListHistory();

    public BalanceOperationResult UpdateBalance(long amount);
}