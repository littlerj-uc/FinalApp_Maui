using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace FinalAppV4.ViewModels
{
    public class BreathingExerciseViewModel : INotifyPropertyChanged
    {
        private int _inhaleCount;
        private int _exhaleCount;
        private string _breathingPrompt;
        private string _sessionFeedback;

        public event PropertyChangedEventHandler? PropertyChanged;

        public BreathingExerciseViewModel()
        {
            _breathingPrompt = "Inhale slowly through your nose";
            _sessionFeedback = string.Empty;

            InhaleCommand = new Command(OnInhale);
            ExhaleCommand = new Command(OnExhale);
            FinishSessionCommand = new Command(OnFinishSession);
        }

        // ✅ Text shown to guide the user
        public string BreathingPrompt
        {
            get => _breathingPrompt;
            set => SetProperty(ref _breathingPrompt, value);
        }

        // ✅ Displayed breath count
        public string BreathCountText
        {
            get
            {
                int completedBreaths = Math.Min(_inhaleCount, _exhaleCount);
                return $"Breaths completed: {completedBreaths}";
            }
        }

        // ✅ Encouraging feedback
        public string SessionFeedback
        {
            get => _sessionFeedback;
            set => SetProperty(ref _sessionFeedback, value);
        }

        // ✅ Commands bound to buttons
        public ICommand InhaleCommand { get; }
        public ICommand ExhaleCommand { get; }
        public ICommand FinishSessionCommand { get; }

        private void OnInhale()
        {
            _inhaleCount++;
            BreathingPrompt = "Now exhale slowly through your mouth";
            SessionFeedback = "Good job. Stay focused on your breath.";

            OnPropertyChanged(nameof(BreathCountText));
        }

        private void OnExhale()
        {
            _exhaleCount++;
            BreathingPrompt = "Inhale slowly through your nose";
            SessionFeedback = "You're doing great. Keep going.";

            OnPropertyChanged(nameof(BreathCountText));
        }

        private void OnFinishSession()
        {
            int totalBreaths = Math.Min(_inhaleCount, _exhaleCount);

            SessionFeedback = totalBreaths > 0
                ? $"Session complete. You took {totalBreaths} calm breaths."
                : "Take a moment to breathe whenever you're ready.";

            BreathingPrompt = "Session finished";

            _inhaleCount = 0;
            _exhaleCount = 0;

            OnPropertyChanged(nameof(BreathCountText));
        }

        // ✅ Helper method for property change notification
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        protected bool SetProperty<T>(ref T backingStore, T value,
            [CallerMemberName] string? propertyName = null)
        {
            if (Equals(backingStore, value))
                return false;

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}