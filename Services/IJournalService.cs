using JournalApp.Models;

namespace JournalApp.Services;

public interface IJournalService
{
    List<JournalEntry> GetAll();
    JournalEntry? GetById(int id);
    JournalEntry? GetByDate(DateTime date);
    void Add(JournalEntry entry);
    void Update(JournalEntry entry);
    void Delete(int id);
    int GetCurrentStreak();
    int GetLongestStreak();
    List<DateTime> GetMissedDays(DateTime startDate, DateTime endDate);
}