namespace PersonalTool.Core.Notifications;

/// <summary>
/// Shows important user-facing alerts from application workflows.
/// </summary>
public interface IAlertService
{
    /// <summary>
    /// Displays an important message to the current user.
    /// </summary>
    Task ShowImportantAsync(string title, string message, CancellationToken cancellationToken);
}

