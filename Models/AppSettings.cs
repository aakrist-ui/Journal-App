using SQLite;

namespace JournalApp.Models;

public class AppSettings
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    public string PasswordHash { get; set; } = string.Empty;
    
    public bool IsLocked { get; set; } = false;
    
    public string Theme { get; set; } = "light";
}