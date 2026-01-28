using System.Security.Cryptography;
using System.Text;
using JournalApp.Data;
using JournalApp.Models;

namespace JournalApp.Services;

public interface ISecurityService
{
    bool HasPassword();
    bool VerifyPassword(string password);
    void SetPassword(string password);
    void RemovePassword();
    string GetTheme();
    void SetTheme(string theme);
}

public class SecurityService : ISecurityService
{
    private readonly JournalDatabase _database;

    public SecurityService(JournalDatabase database)
    {
        _database = database;
    }

    private AppSettings GetSettings()
    {
        var settings = _database.GetSettingsAsync().Result;
        if (settings == null)
        {
            settings = new AppSettings();
            _database.SaveSettingsAsync(settings).Wait();
        }
        return settings;
    }

    public bool HasPassword()
    {
        var settings = GetSettings();
        var hasIt = !string.IsNullOrEmpty(settings.PasswordHash);
        Console.WriteLine($"HasPassword check: {hasIt}, Hash: {settings.PasswordHash}");
        return hasIt;
    }

    public bool VerifyPassword(string password)
    {
        var settings = GetSettings();
        var hash = HashPassword(password);
        return settings.PasswordHash == hash;
    }

    public void SetPassword(string password)
    {
        var settings = GetSettings();
        settings.PasswordHash = HashPassword(password);
        settings.IsLocked = true;
        var result = _database.SaveSettingsAsync(settings).Result;
    
        Console.WriteLine($"Password set! Result: {result}, Hash: {settings.PasswordHash}");
    }

    public void RemovePassword()
    {
        var settings = GetSettings();
        settings.PasswordHash = string.Empty;
        settings.IsLocked = false;
        _database.SaveSettingsAsync(settings).Wait();
    }

    public string GetTheme()
    {
        var settings = GetSettings();
        return settings.Theme;
    }

    public void SetTheme(string theme)
    {
        var settings = GetSettings();
        settings.Theme = theme;
        _database.SaveSettingsAsync(settings).Wait();
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}