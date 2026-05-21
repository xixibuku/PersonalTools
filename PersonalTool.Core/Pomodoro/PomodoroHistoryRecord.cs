namespace PersonalTool.Core.Pomodoro;

/// <summary>
/// Stores a completed Pomodoro phase in the local database.
/// </summary>
public sealed record PomodoroHistoryRecord(
    PomodoroPhase Phase,
    int RoundNumber,
    TimeSpan Duration,
    DateTimeOffset CompletedAt);

