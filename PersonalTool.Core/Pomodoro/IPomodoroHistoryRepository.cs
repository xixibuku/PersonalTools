namespace PersonalTool.Core.Pomodoro;

/// <summary>
/// Persists completed Pomodoro phases.
/// </summary>
public interface IPomodoroHistoryRepository
{
    /// <summary>
    /// Adds a completed phase record to SQLite.
    /// </summary>
    Task AddAsync(PomodoroHistoryRecord record, CancellationToken cancellationToken);
}

