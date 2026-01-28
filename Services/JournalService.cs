using JournalApp.Models;
using JournalApp.Data;

namespace JournalApp.Services;

public class JournalService : IJournalService
{
    private readonly JournalDatabase _database;

    public JournalService(JournalDatabase database)
    {
        _database = database;
    }

    public List<JournalEntry> GetAll() 
    {
        return _database.GetAllEntriesAsync().Result;
    }

    public JournalEntry? GetById(int id) 
    {
        try
        {
            var allEntries = GetAll();
            Console.WriteLine($"Total entries in database: {allEntries.Count}");
            foreach (var e in allEntries)
            {
                Console.WriteLine($"Entry ID: {e.Id}, Title: {e.Title}");
            }
        
            var entry = _database.GetEntryAsync(id).Result;
            Console.WriteLine($"GetById({id}): {(entry != null ? $"Found - {entry.Title}" : "Not found")}");
            return entry;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetById: {ex.Message}");
            return null;
        }
    }

    public JournalEntry? GetByDate(DateTime date)
    {
        var entries = GetAll();
        return entries.FirstOrDefault(e => e.Date.Date == date.Date);
    }

    public void Add(JournalEntry entry)
    {
        var existing = GetByDate(entry.Date);
        if (existing != null)
        {
            throw new InvalidOperationException("An entry for this date already exists.");
        }

        entry.CreatedAt = DateTime.Now;
        entry.UpdatedAt = DateTime.Now;
        entry.WordCount = CountWords(entry.Content);
        entry.MoodCategory = MoodHelper.GetCategory(entry.PrimaryMood);
        
        _database.SaveEntryAsync(entry).Wait();
    }

    public void Update(JournalEntry entry)
    {
        entry.UpdatedAt = DateTime.Now;
        entry.WordCount = CountWords(entry.Content);
        entry.MoodCategory = MoodHelper.GetCategory(entry.PrimaryMood);
        
        _database.SaveEntryAsync(entry).Wait();
    }

    public void Delete(int id)
    {
        var entry = GetById(id);
        if (entry != null)
            _database.DeleteEntryAsync(entry).Wait();
    }

    private int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return 0;
        return text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    
    public int GetCurrentStreak()
    {
        var entries = GetAll().OrderByDescending(e => e.Date).ToList();
        if (!entries.Any()) return 0;

        int streak = 0;
        var currentDate = DateTime.Today;

        foreach (var entry in entries)
        {
            if (entry.Date.Date == currentDate.Date)
            {
                streak++;
                currentDate = currentDate.AddDays(-1);
            }
            else if (entry.Date.Date < currentDate.Date)
            {
                break;
            }
        }

        return streak;
    }

    public int GetLongestStreak()
    {
        var entries = GetAll().OrderBy(e => e.Date).ToList();
        if (!entries.Any()) return 0;

        int longestStreak = 1;
        int currentStreak = 1;

        for (int i = 1; i < entries.Count; i++)
        {
            var daysDiff = (entries[i].Date.Date - entries[i - 1].Date.Date).Days;

            if (daysDiff == 1)
            {
                currentStreak++;
                longestStreak = Math.Max(longestStreak, currentStreak);
            }
            else
            {
                currentStreak = 1;
            }
        }

        return longestStreak;
    }

    public List<DateTime> GetMissedDays(DateTime startDate, DateTime endDate)
    {
        var entries = GetAll().Where(e => e.Date.Date >= startDate.Date && e.Date.Date <= endDate.Date).ToList();
        var entryDates = entries.Select(e => e.Date.Date).ToHashSet();
        var missedDays = new List<DateTime>();

        for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
        {
            if (!entryDates.Contains(date))
                missedDays.Add(date);
        }

        return missedDays;
    }
}