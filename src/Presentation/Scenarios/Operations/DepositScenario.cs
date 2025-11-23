using Lab5.Application.Contracts.Users;
using Spectre.Console;

namespace Lab5.Presentation.Scenarios.Operations;

public class DepositScenario : IScenario
{
    private readonly IUserService _userService;

    public DepositScenario(IUserService userService)
    {
        _userService = userService;
    }

    public string Name => "Deposit";

    public void Run()
    {
        long amount = AnsiConsole.Ask<long>("Enter deposit amount");

        if (amount < 0)
        {
            AnsiConsole.WriteLine("Invalid amount");
            AnsiConsole.Ask<string>("Ok");
            return;
        }

        BalanceOperationResult result = _userService.UpdateBalance(amount);
        if (result is BalanceOperationResult.Success)
        {
            AnsiConsole.WriteLine("Deposit successful");
        }
        else
        {
            AnsiConsole.WriteLine("Deposit failed");
        }

        AnsiConsole.Ask<string>("Ok");
    }
}