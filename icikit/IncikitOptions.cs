using Microsoft.Extensions.Logging;

namespace incikit;

public class IncikitOptions
{
    /// <summary>
    /// If true, accounts will be locked after failed login attempts.
    /// </summary>
    public bool EnableAccountLocking { get; set; } = true;

    /// <summary>
    /// If true, suspicious files will be quarantined.
    /// </summary>
    public bool EnableFileQuarantine { get; set; } = true;

    /// <summary>
    /// Email address of the administrator to notify.
    /// </summary>
    public string? NotifyAdminEmail { get; set; }

    /// <summary>
    /// If true, all incidents will be logged.
    /// </summary>
    public bool LogAllIncidents { get; set; } = true;
}