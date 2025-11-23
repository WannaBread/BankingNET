using Lab5.Application.Contracts.Users;
using Spectre.Console;

namespace Lab5.Presentation.Scenarios.Login;

public class AdminLoginScenario : IScenario
{
    private readonly IAdminService _adminService;

    public AdminLoginScenario(IAdminService adminService)
    {
        _adminService = adminService;
    }

    public string Name => "Admin Login";

    public void Run()
    {
        string password = AnsiConsole.Ask<string>("Enter system password");

        AdminLoginResult result = _adminService.Login(password);

        string message = result switch
        {
            AdminLoginResult.Success => "Successful login",
            AdminLoginResult.Failure => "The password is incorrect",
            _ => throw new ArgumentOutOfRangeException(nameof(result)),
        };

        AnsiConsole.WriteLine(message);
        AnsiConsole.Ask<string>("Ok");
    }
}