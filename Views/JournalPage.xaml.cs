using FinalAppV4.ViewModels;

namespace FinalAppV4.Views;

public partial class JournalPage : ContentPage
{
    public JournalPage()
    {
        InitializeComponent();
        BindingContext = new JournalViewModel();
    }
}