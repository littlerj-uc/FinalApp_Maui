using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using FinalAppV4.Models;
using FinalAppV4.Services;

namespace FinalAppV4.ViewModels;

public class HomeViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    // ================= Navigation =================

    public ICommand GoToMoodCommand { get; }
    public ICommand GoToJournalCommand { get; }

    // ================= Today’s Mood Snapshot =================

    public MoodEntry? TodaysMood =>
        MoodStore.Entries
            .Where(e => e.Timestamp.Date == DateTime.Today)
            .OrderByDescending(e => e.Timestamp)
            .FirstOrDefault();

    public bool HasTodaysMood => TodaysMood != null;

    // ✅ Empty string instead of dash when no mood
    public string TodaysMoodEmoji =>
        TodaysMood?.Emoji ?? string.Empty;

    public string TodaysMoodText =>
        TodaysMood?.MoodDescription ?? "You haven’t checked in yet today.";

    // ================= Week at a Glance =================

    public ObservableCollection<WeeklyMoodItem> WeeklyMoods { get; } =
        new ObservableCollection<WeeklyMoodItem>();

    // ================= Rotating Focus + Tip =================

    private readonly string[] FocusOptions =
    {
        "Focus on progress, not perfection.",
        "Do one thing at a time and do it well.",
        "Be kind to yourself today.",
        "Small steps still count.",
        "Focus on what you can control."
    };

    private readonly string[] CopingTips =
    {
        "Try box breathing: inhale 4, hold 4, exhale 4.",
        "Take a 5‑minute stretch break.",
        "Write down one thing you're grateful for.",
        "Step away from your screen briefly.",
        "Drink some water and reset."
    };

    public string TodaysFocus { get; private set; } = string.Empty;
    public string DailyCopingTip { get; private set; } = string.Empty;

    // ================= Constructor =================

    public HomeViewModel()
    {
        GoToMoodCommand = new Command(async () =>
        {
            await Shell.Current.GoToAsync("//Mood");
        });

        GoToJournalCommand = new Command(async () =>
        {
            await Shell.Current.GoToAsync("//Journal");
        });

        MoodStore.Entries.CollectionChanged += OnMoodEntriesChanged;

        PickRotatingContent();
        BuildWeeklyMoods();
    }

    // ================= Internal Logic =================

    private void OnMoodEntriesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(TodaysMood));
        OnPropertyChanged(nameof(TodaysMoodEmoji));
        OnPropertyChanged(nameof(TodaysMoodText));
        OnPropertyChanged(nameof(HasTodaysMood));

        BuildWeeklyMoods();
    }

    private void PickRotatingContent()
    {
        int seed = DateTime.Today.Day;

        TodaysFocus = FocusOptions[seed % FocusOptions.Length];
        DailyCopingTip = CopingTips[(seed + 1) % CopingTips.Length];

        OnPropertyChanged(nameof(TodaysFocus));
        OnPropertyChanged(nameof(DailyCopingTip));
    }

    private void BuildWeeklyMoods()
    {
        WeeklyMoods.Clear();

        for (int i = 6; i >= 0; i--)
        {
            var day = DateTime.Today.AddDays(-i);

            var mood = MoodStore.Entries
                .Where(e => e.Timestamp.Date == day.Date)
                .OrderByDescending(e => e.Timestamp)
                .FirstOrDefault();

            WeeklyMoods.Add(new WeeklyMoodItem
            {
                DayLabel = day.ToString("ddd"),
                Emoji = mood?.Emoji ?? "—"
            });
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}