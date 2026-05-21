namespace PersonalTool.Core.Common;

/// <summary>
/// Represents a lightweight snapshot of the current application and process status.
/// </summary>
public sealed record SystemStatusSnapshot(
    DateTimeOffset CapturedAt,
    double CpuUsagePercent,
    long WorkingSetBytes,
    string Message);

