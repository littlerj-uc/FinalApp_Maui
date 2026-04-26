namespace FinalAppV4;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
    }

    // Optional helper for alerts
    public static async Task DisplayToastAsync(string message)
    {
        if (Shell.Current is null)
            return;

        await Shell.Current.DisplayAlert(
            "Notice",
            message,
            "OK");
    }
}