using System.Collections.ObjectModel;
using FinalAppV4.Models;
using FinalAppV4.Services;

namespace FinalAppV4.ViewModels;

public class MoodCheckInViewModel : BaseViewModel
{
    private int _moodValue = 3;
    private string _moodNote = string.Empty;

    public ObservableCollection<MoodEntry> MoodEntries => MoodStore.Entries;

    public int MoodValue
    {
        get => _moodValue;
        set
        {
            if (_moodValue != value)
            {
                _moodValue = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(MoodDescription));
                OnPropertyChanged(nameof(SelectedMood));
                OnPropertyChanged(nameof(SelectedEmoji));
            }
        }
    }

    public int SelectedMood => MoodValue;

    public string SelectedEmoji => MoodValue switch
    {
        1 => "😢",
        2 => "😟",
        3 => "😐",
        4 => "🙂",
        5 => "😄",
        _ => ""
    };

    public string MoodNote
    {
        get => _moodNote;
        set
        {
            _moodNote = value;
            OnPropertyChanged();
        }
    }

    public string MoodDescription => MoodValue switch
    {
        1 => "Feeling very low or overwhelmed",
        2 => "A bit down or stressed",
        3 => "Neutral or okay",
        4 => "Feeling positive",
        5 => "Feeling great or energized",
        _ => string.Empty
    };

    public Command<string> SelectMoodCommand { get; }
    public Command SaveMoodCommand { get; }

    public MoodCheckInViewModel()
    {
        SelectMoodCommand = new Command<string>(value =>
        {
            if (int.TryParse(value, out int mood))
                MoodValue = mood;
        });

        SaveMoodCommand = new Command(SaveMood);
    }

    private void SaveMood()
    {
        MoodStore.Entries.Insert(0, new MoodEntry
        {
            Timestamp = DateTime.Now,
            MoodValue = MoodValue,
            Emoji = SelectedEmoji,
            MoodDescription = MoodDescription,
            Notes = MoodNote
        });

        MoodNote = string.Empty;
    }
}