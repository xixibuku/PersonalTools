using Microsoft.Extensions.Logging;
using PersonalTool.Core.Database;

namespace PersonalTool.Infrastructure.Database;

/// <summary>
/// Creates application tables used by personal tools.
/// </summary>
public sealed class ApplicationDatabase(
    SqliteConnectionFactory connectionFactory,
    ILogger<ApplicationDatabase> logger) : IApplicationDatabase
{
    /// <inheritdoc />
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = await connectionFactory.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS PomodoroHistory (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Phase TEXT NOT NULL,
                    RoundNumber INTEGER NOT NULL,
                    DurationSeconds INTEGER NOT NULL,
                    CompletedAt TEXT NOT NULL
                );
                """;

            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            logger.LogInformation("SQLite database initialized.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to initialize SQLite database.");
            throw;
        }
    }
}

