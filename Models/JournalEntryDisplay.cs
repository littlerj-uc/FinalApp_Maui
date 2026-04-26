
namespace FinalAppV4.Models;

public class JournalEntryDisplay
{
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public string DisplayDate =>
        CreatedAt.ToString("MMM d, yyyy · h:mm tt");
}