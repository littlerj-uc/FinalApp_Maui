using FinalAppV4.Services;
using Microsoft.Maui.ApplicationModel;   // ✅ REQUIRED for MainThread
using Microsoft.Maui.Controls;

namespace FinalAppV4.Views
{
    public partial class PinLockPage : ContentPage
    {
        private readonly bool _hasExistingPin;
        private string? _firstPinEntry;

        public PinLockPage(bool hasPin)
        {
            InitializeComponent();
            _hasExistingPin = hasPin;
            ConfigureMode();
        }

        private void ConfigureMode()
        {
            if (_hasExistingPin)
            {
                // 🔓 Unlock mode
                TitleLabel.Text = "Welcome back";
                SubtitleLabel.Text = "Enter your PIN to continue";
                ConfirmPinEntry.IsVisible = false;
            }
            else
            {
                // 🔐 First‑time setup mode
                TitleLabel.Text = "Protect your privacy";
                SubtitleLabel.Text = "Create a 4‑digit PIN to secure your data";
                ConfirmPinEntry.IsVisible = true;
            }
        }

        private async void OnPinChanged(object sender, TextChangedEventArgs e)
        {
            ErrorLabel.IsVisible = false;

            if (string.IsNullOrWhiteSpace(e.NewTextValue) || e.NewTextValue.Length != 4)
                return;

            if (_hasExistingPin)
            {
                // ✅ Verify existing PIN
                bool valid = await PinService.VerifyPinAsync(e.NewTextValue);

                if (valid)
                {
                    EnterApp();
                }
                else
                {
                    ErrorLabel.Text = "That PIN didn’t match. Try again.";
                    ErrorLabel.IsVisible = true;
                    PinEntry.Text = string.Empty;
                }
            }
            else
            {
                // ✅ First step of PIN setup
                _firstPinEntry = e.NewTextValue;
                PinEntry.IsEnabled = false;
            }
        }

        private async void OnConfirmPinChanged(object sender, TextChangedEventArgs e)
        {
            if (_firstPinEntry == null || e.NewTextValue?.Length != 4)
                return;

            if (_firstPinEntry != e.NewTextValue)
            {
                ErrorLabel.Text = "PINs didn’t match. Try again.";
                ErrorLabel.IsVisible = true;

                PinEntry.Text = string.Empty;
                ConfirmPinEntry.Text = string.Empty;
                PinEntry.IsEnabled = true;
                _firstPinEntry = null;
                return;
            }

            // ✅ Save PIN permanently
            await PinService.SetPinAsync(_firstPinEntry);

            EnterApp();
        }

        /// <summary>
        /// ✅ Cleanly enters the main app
        /// - Replaces MainPage
        /// - Forces Home tab
        /// - Prevents Shell restoring last tab (Mood)
        /// </summary>
        private void EnterApp()
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                Application.Current!.MainPage = new AppShell();
                await Task.Delay(50);                 // allow Shell to initialize
                await Shell.Current.GoToAsync("//Home");
            });
        }
    }
}