namespace JournalApp.Models;

public static class MoodHelper
{
    public static readonly Dictionary<string, List<string>> MoodsByCategory = new()
    {
        ["Positive"] = new List<string> { "Happy", "Excited", "Relaxed", "Grateful", "Confident" },
        ["Neutral"] = new List<string> { "Calm", "Thoughtful", "Curious", "Nostalgic", "Bored" },
        ["Negative"] = new List<string> { "Sad", "Angry", "Stressed", "Lonely", "Anxious" }
    };

    public static string GetCategory(string mood)
    {
        foreach (var category in MoodsByCategory)
        {
            if (category.Value.Contains(mood))
                return category.Key;
        }
        return "Neutral";
    }

    public static List<string> GetAllMoods()
    {
        return MoodsByCategory.Values.SelectMany(x => x).ToList();
    }
}

public static class TagHelper
{
    public static readonly List<string> PreBuiltTags = new()
    {
        "Work", "Career", "Studies", "Family", "Friends", "Relationships",
        "Health", "Fitness", "Personal Growth", "Self-care", "Hobbies",
        "Travel", "Nature", "Finance", "Spirituality", "Birthday", "Holiday",
        "Vacation", "Celebration", "Exercise", "Reading", "Writing", "Cooking",
        "Meditation", "Yoga", "Music", "Shopping", "Parenting", "Projects",
        "Planning", "Reflection"
    };
}