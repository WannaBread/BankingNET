using Lab5.Application.Contracts.Users;
using Spectre.Console;

namespace Lab5.Presentation.Scenarios.Operations;

public class WithdrawScenario : IScenario
{
    private readonly IUserService _userService;

    public WithdrawScenario(IUserService userService)
    {
        _userService = userService;
    }

    public string Name => "Withdraw";

    public void Run()
    {
        long amount = AnsiConsole.Ask<long>("Enter withdraw amount");

        if (amount < 0)
        {
            AnsiConsole.WriteLine("Invalid amount");
            AnsiConsole.Ask<string>("Ok");
            return;
        }

        BalanceOperationResult result = _userService.UpdateBalance(-amount);
        if (result is BalanceOperationResult.Success)
        {
            AnsiConsole.WriteLine("Withdraw successful");
        }
        else
        {
            AnsiConsole.WriteLine("Withdraw failed");
        }

        AnsiConsole.Ask<string>("Ok");
    }
}