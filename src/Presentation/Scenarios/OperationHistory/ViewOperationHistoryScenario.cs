using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.Users;
using Spectre.Console;

namespace Lab5.Presentation.Scenarios.OperationHistory;

public class ViewOperationHistoryScenario : IScenario
{
    private readonly IUserService _userService;

    public ViewOperationHistoryScenario(IUserService userService)
    {
        _userService = userService;
    }

    public string Name => "Show History";

    public void Run()
    {
        ListHistoryResult result = _userService.ListHistory();
        if (result is ListHistoryResult.Success success)
        {
            if (success.History is null || !success.History.Any())
            {
                AnsiConsole.WriteLine("No operations found");
                return;
            }

            foreach (Operation operation in success.History)
            {
                AnsiConsole.WriteLine(operation.ConvertToString());
            }
        }
        else
        {
            AnsiConsole.WriteLine("No user logged in");
        }

        AnsiConsole.Ask<string>("Ok");
    }
}