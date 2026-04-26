using FinalAppV4.Services;
using FinalAppV4.Views;

namespace FinalAppV4
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Page startPage;

            // CreateWindow cannot be async, so we block safely here
            var hasPinTask = PinService.HasPinAsync();
            hasPinTask.Wait();

            // ✅ Always go to the PIN page (it decides set vs unlock)
            startPage = new PinLockPage(hasPinTask.Result);

            return new Window(startPage);
        }
    }
}
