using FinalAppV4.ViewModels;

namespace FinalAppV4.Views
{
    public partial class GroundingExercisePage : ContentPage
    {
        private readonly GroundingExerciseViewModel _viewModel;

        public GroundingExercisePage()
        {
            InitializeComponent();

            _viewModel = new GroundingExerciseViewModel();
            _viewModel.Finished += HandleFinished;

            BindingContext = _viewModel;
        }

        private async void HandleFinished(object? sender, EventArgs e)
        {
            string choice = await DisplayActionSheet(
                "You completed the grounding exercise.\nWhat would you like to do next?",
                "Stay here",
                null,
                "Write in Journal",
                "Track Mood",
                "Do Breathing Exercise");

            switch (choice)
            {
                case "Write in Journal":
                    await Shell.Current.GoToAsync("//Journal");
                    break;

                case "Track Mood":
                    await Shell.Current.GoToAsync("//Mood");
                    break;

                case "Do Breathing Exercise":
                    await Shell.Current.GoToAsync("//Breathing");
                    break;
            }

            // Always reset after finish
            _viewModel.Reset();
        }
    }
}
