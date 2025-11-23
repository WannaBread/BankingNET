using Lab5.Application.Contracts.Users;
using Spectre.Console;

namespace Lab5.Presentation.Scenarios.Login;

public class UserLoginScenario : IScenario
{
    private readonly IUserService _userService;

    public UserLoginScenario(IUserService userService)
    {
        _userService = userService;
    }

    public string Name => "User Login";

    public void Run()
    {
        string username = AnsiConsole.Ask<string>("Enter your username");

        FindUserResult result = _userService.FindUser(username);
        if (result is FindUserResult.Success)
        {
            string pin = AnsiConsole.Ask<string>("Enter your pin");

            UserLoginResult loginResult = _userService.Login(username, pin);

            string message = loginResult switch
            {
                UserLoginResult.Success => "Successful login",
                UserLoginResult.Failure => "Incorrect pin",
                _ => throw new ArgumentOutOfRangeException(nameof(loginResult)),
            };

            AnsiConsole.WriteLine(message);
        }
        else
        {
            AnsiConsole.WriteLine("User not found");
            AnsiConsole.WriteLine("Would you like to create an account?");
            string answer = AnsiConsole.Prompt(new TextPrompt<string>("Yes/No"));
            if (string.Equals(answer, "yes", StringComparison.OrdinalIgnoreCase))
            {
                string newPin = AnsiConsole.Ask<string>("Enter the pin");
                _userService.CreateAccount(username, newPin);
            }
        }

        AnsiConsole.Ask<string>("Ok");
    }
}