using SQLite;

namespace JournalApp.Models;

public class JournalEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public DateTime Date { get; set; }

    public DateTime CreatedAt { get; set; }
    
    public DateTime UpdatedAt { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    
    public string PrimaryMood { get; set; } = string.Empty;
    public string SecondaryMood1 { get; set; } = string.Empty;
    public string SecondaryMood2 { get; set; } = string.Empty;
    
    
    public string MoodCategory { get; set; } = string.Empty;

    
    public string Tags { get; set; } = string.Empty;
    
    public string Category { get; set; } = string.Empty;
    
    public int WordCount { get; set; }
}