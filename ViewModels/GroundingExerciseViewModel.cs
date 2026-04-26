using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace FinalAppV4.ViewModels
{
    public class GroundingExerciseViewModel : INotifyPropertyChanged
    {
        private int _stepIndex = 0;

        private readonly (string Icon, string Title, string Instruction)[] _steps =
        {
            ("👀", "5 things you can see", "Look around and notice five things you can see."),
            ("✋", "4 things you can feel", "Notice four physical sensations."),
            ("👂", "3 things you can hear", "Listen for three sounds."),
            ("👃", "2 things you can smell", "Notice two scents."),
            ("👅", "1 thing you can taste", "Focus on one taste or sensation.")
        };

        public string StepIcon => _steps[_stepIndex].Icon;
        public string StepTitle => _steps[_stepIndex].Title;
        public string StepInstruction => _steps[_stepIndex].Instruction;
        public string ProgressText => $"Step {_stepIndex + 1} of {_steps.Length}";
        public string ActionButtonText =>
            _stepIndex == _steps.Length - 1 ? "Finish" : "Continue";

        public bool IsFinished => _stepIndex == _steps.Length - 1;

        public ICommand NextStepCommand { get; }

        public event EventHandler? Finished;

        public GroundingExerciseViewModel()
        {
            NextStepCommand = new Command(OnNext);
        }

        private void OnNext()
        {
            if (_stepIndex < _steps.Length - 1)
            {
                _stepIndex++;
                NotifyAll();
            }
            else
            {
                Finished?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Reset()
        {
            _stepIndex = 0;
            NotifyAll();
        }

        private void NotifyAll()
        {
            OnPropertyChanged(nameof(StepIcon));
            OnPropertyChanged(nameof(StepTitle));
            OnPropertyChanged(nameof(StepInstruction));
            OnPropertyChanged(nameof(ProgressText));
            OnPropertyChanged(nameof(ActionButtonText));
            OnPropertyChanged(nameof(IsFinished));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}