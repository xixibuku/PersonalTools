using PersonalTool.Core.Common;

namespace PersonalTool.Core.Status;

/// <summary>
/// Publishes process health information for the application status bar.
/// </summary>
public interface IStatusMonitorService
{
    event EventHandler<SystemStatusSnapshot>? StatusChanged;

    /// <summary>
    /// Starts status sampling until the supplied token is cancelled.
    /// </summary>
    Task StartAsync(CancellationToken cancellationToken);
}

