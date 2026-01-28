using SQLite;
using JournalApp.Models;

namespace JournalApp.Data;

public class JournalDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public JournalDatabase(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<JournalEntry>().Wait();
        _database.CreateTableAsync<AppSettings>().Wait();
    }

    public Task<List<JournalEntry>> GetAllEntriesAsync()
        => _database.Table<JournalEntry>().OrderByDescending(e => e.Date).ToListAsync();

    public Task<JournalEntry?> GetEntryAsync(int id)
        => _database.Table<JournalEntry>().Where(e => e.Id == id).FirstOrDefaultAsync()!;

    public Task<int> SaveEntryAsync(JournalEntry entry)
    {
        if (entry.Id != 0)
            return _database.UpdateAsync(entry);
        else
            return _database.InsertAsync(entry);
    }

    public Task<int> DeleteEntryAsync(JournalEntry entry)
        => _database.DeleteAsync(entry);

    public Task<AppSettings?> GetSettingsAsync()
        => _database.Table<AppSettings>().FirstOrDefaultAsync()!;

    public Task<int> SaveSettingsAsync(AppSettings settings)
    {
        if (settings.Id != 0)
            return _database.UpdateAsync(settings);
        else
            return _database.InsertAsync(settings);
    }
}