using Lab5.Presentation.Scenarios.Login;
using Lab5.Presentation.Scenarios.OperationHistory;
using Lab5.Presentation.Scenarios.Operations;
using Microsoft.Extensions.DependencyInjection;

namespace Lab5.Presentation.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPresentationConsole(this IServiceCollection collection)
    {
        collection.AddScoped<ScenarioRunner>();

        collection.AddScoped<IScenarioProvider, UserLoginScenarioProvider>();
        collection.AddScoped<IScenarioProvider, AdminLoginScenarioProvider>();
        collection.AddScoped<IScenarioProvider, ViewOperationHistoryScenarioProvider>();
        collection.AddScoped<IScenarioProvider, WithdrawScenarioProvider>();
        collection.AddScoped<IScenarioProvider, DepositScenarioProvider>();

        return collection;
    }
}