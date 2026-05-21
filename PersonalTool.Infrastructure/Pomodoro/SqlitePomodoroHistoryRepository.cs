using Microsoft.Extensions.Logging;
using PersonalTool.Core.Pomodoro;
using PersonalTool.Infrastructure.Database;

namespace PersonalTool.Infrastructure.Pomodoro;

/// <summary>
/// SQLite implementation for Pomodoro completion records.
/// </summary>
public sealed class SqlitePomodoroHistoryRepository(
    SqliteConnectionFactory connectionFactory,
    ILogger<SqlitePomodoroHistoryRepository> logger) : IPomodoroHistoryRepository
{
    /// <inheritdoc />
    public async Task AddAsync(PomodoroHistoryRecord record, CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = await connectionFactory.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO PomodoroHistory (Phase, RoundNumber, DurationSeconds, CompletedAt)
                VALUES ($phase, $roundNumber, $durationSeconds, $completedAt);
                """;
            command.Parameters.AddWithValue("$phase", record.Phase.ToString());
            command.Parameters.AddWithValue("$roundNumber", record.RoundNumber);
            command.Parameters.AddWithValue("$durationSeconds", (int)record.Duration.TotalSeconds);
            command.Parameters.AddWithValue("$completedAt", record.CompletedAt.ToString("O"));

            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            logger.LogInformation(
                "Pomodoro phase persisted. Phase={Phase}, Round={RoundNumber}, DurationSeconds={DurationSeconds}",
                record.Phase,
                record.RoundNumber,
                (int)record.Duration.TotalSeconds);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to persist Pomodoro phase. Phase={Phase}", record.Phase);
            throw;
        }
    }
}

