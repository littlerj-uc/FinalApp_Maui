using FinalAppV4.ViewModels;

namespace FinalAppV4.Views;

public partial class MoodCheckInPage : ContentPage
{
    public MoodCheckInPage()
    {
        InitializeComponent();
        BindingContext = new MoodCheckInViewModel();
    }
}