using FinalAppV4.ViewModels;

namespace FinalAppV4.Views;

public partial class BreathingExerciseView : ContentView
{
    private bool _isAnimating;

    public BreathingExerciseView()
    {
        InitializeComponent();
        BindingContext = new BreathingExerciseViewModel();

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    // ✅ MUST have 'void'
    private void OnLoaded(object? sender, EventArgs e)
    {
        if (_isAnimating)
            return;

        _isAnimating = true;
        _ = AnimateBreathing();
    }

    // ✅ MUST have 'void'
    private void OnUnloaded(object? sender, EventArgs e)
    {
        _isAnimating = false;
    }

    // ✅ MUST have 'async Task'
    private async Task AnimateBreathing()
    {
        while (_isAnimating)
        {
            if (BreathingCircle == null)
                return;

            await BreathingCircle.ScaleTo(1.3, 4000, Easing.CubicInOut);
            await BreathingCircle.ScaleTo(1.0, 4000, Easing.CubicInOut);
        }
    }
}