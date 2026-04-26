using System.Collections.ObjectModel;
using FinalAppV4.Models;

namespace FinalAppV4.ViewModels;


public class JournalViewModel : BaseViewModel
{
    private string _journalText = string.Empty;

    public string JournalText
    {
        get => _journalText;
        set
        {
            if (_journalText != value)
            {
                _journalText = value;
                OnPropertyChanged();
            }
        }
    }

    public ObservableCollection<JournalEntryDisplay> SavedEntries { get; }
        = new();

    public Command SaveJournalCommand { get; }

    public JournalViewModel()
    {
        SaveJournalCommand = new Command(async () => await SaveJournalAsync());
    }

    private async Task SaveJournalAsync()
    {
        if (string.IsNullOrWhiteSpace(JournalText))
        {
            await Shell.Current.DisplayAlert(
                "Nothing to Save",
                "Please write something before saving your journal entry.",
                "OK");
            return;
        }

        SavedEntries.Insert(0, new JournalEntryDisplay
        {
            Content = JournalText,
            CreatedAt = DateTime.Now
        });

        await Shell.Current.DisplayAlert(
            "Journal Saved",
            "Your journal entry has been recorded.",
            "OK");

        JournalText = string.Empty;
    }
}