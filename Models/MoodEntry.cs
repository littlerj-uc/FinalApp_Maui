namespace FinalAppV4.Models;

public class MoodEntry
{
    public DateTime Timestamp { get; set; }
    public int MoodValue { get; set; }
    public string Emoji { get; set; } = string.Empty;
    public string MoodDescription { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    // ✅ MAUI-safe display strings
    public string DisplayMood => $"{Emoji} {MoodDescription}";
    public string FormattedTimestamp =>
        Timestamp.ToString("MMMM d, yyyy · h:mm tt");
}