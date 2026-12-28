using System.IO;
using Microsoft.Extensions.Logging;

namespace incikit;

public class IncikitImplementation : IIncikit
{
    private readonly IncikitOptions _options;
    private readonly ILogger _logger;

    public IncikitImplementation(IncikitOptions options, ILogger<IncikitImplementation> logger)
    {
        _options = options;
        _logger = logger;
    }

    public void HandleFailedLoginAttempt(string username)
    {
        _logger?.LogWarning("Failed login attempt detected for user: {Username}", username);

        if (_options.EnableAccountLocking)
        {
            // Placeholder for actual account locking logic.
            // In a real application, this could call ASP.NET Identity or similar.
            LockAccount(username);
        }

        if (_options.LogAllIncidents)
        {
            _logger?.LogInformation("Incident logged: failed login attempt for {Username}", username);
        }

        if (!string.IsNullOrEmpty(_options.NotifyAdminEmail))
        {
            // Placeholder for sending email notification.
            _logger?.LogInformation("Would notify admin {Email} about failed login attempt for {Username}", _options.NotifyAdminEmail, username);
        }
    }

    public void QuarantineFile(FileStream file)
    {
        if (!(_options.EnableFileQuarantine))
        {
            _logger?.LogWarning("File quarantine is disabled.");
            return;
        }

        string quarantineFolder = Path.Combine(Directory.GetCurrentDirectory(), "Quarantine");
        Directory.CreateDirectory(quarantineFolder);

        string fileName = Path.GetFileName(file.Name);
        string destPath = Path.Combine(quarantineFolder, fileName);

        // Copy the file to the quarantine folder and then close the original stream.
        using (var fs = new FileStream(destPath, FileMode.Create, FileAccess.ReadWrite))
        {
            file.CopyTo(fs);
        }

        file.Close();

        _logger?.LogInformation("File quarantined: {FileName} moved to {DestPath}", fileName, destPath);

        if (!string.IsNullOrEmpty(_options.NotifyAdminEmail))
        {
            _logger?.LogInformation("Would notify admin {Email} that file {FileName} has been quarantined", _options.NotifyAdminEmail, fileName);
        }
    }

    private void LockAccount(string username)
    {
        // Placeholder: In a real app, this would interact with the membership system to lock the account.
        _logger?.LogInformation("Account locked: {Username}", username);
    }
}