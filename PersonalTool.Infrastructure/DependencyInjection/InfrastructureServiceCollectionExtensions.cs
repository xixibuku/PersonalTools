using Microsoft.Extensions.DependencyInjection;
using PersonalTool.Core.Database;
using PersonalTool.Core.Pomodoro;
using PersonalTool.Infrastructure.Database;
using PersonalTool.Infrastructure.Pomodoro;

namespace PersonalTool.Infrastructure.DependencyInjection;

/// <summary>
/// Registers infrastructure services.
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// Adds SQLite-backed infrastructure implementations.
    /// </summary>
    public static IServiceCollection AddPersonalToolInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<SqliteConnectionFactory>();
        services.AddSingleton<IApplicationDatabase, ApplicationDatabase>();
        services.AddSingleton<IPomodoroHistoryRepository, SqlitePomodoroHistoryRepository>();
        return services;
    }
}

