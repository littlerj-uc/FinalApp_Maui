using System.Collections.ObjectModel;
using FinalAppV4.Models;

namespace FinalAppV4.Services;

public static class MoodStore
{
    public static ObservableCollection<MoodEntry> Entries { get; }
        = new ObservableCollection<MoodEntry>();
}
