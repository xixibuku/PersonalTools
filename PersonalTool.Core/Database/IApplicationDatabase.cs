namespace PersonalTool.Core.Database;

/// <summary>
/// Initializes and prepares the local application database.
/// </summary>
public interface IApplicationDatabase
{
    /// <summary>
    /// Ensures required SQLite tables exist before the UI starts using repositories.
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken);
}

