using System.Diagnostics;
using Microsoft.Maui.Dispatching;

namespace Lab3_5_MAUI
{
    public partial class MainPage : ContentPage
    {
        private bool animationInProgress = false;
        private bool bold = false;
        private readonly Stopwatch stopwatch = new Stopwatch();

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnButtonPressed(object? sender, EventArgs args)
        {
            stopwatch.Start();
            animationInProgress = true;

            Dispatcher.StartTimer(TimeSpan.FromMilliseconds(20), () =>
            {
                label.Rotation = 360 * (stopwatch.Elapsed.TotalSeconds % 1);
                return animationInProgress;
            });
        }

        private void OnButtonReleased(object? sender, EventArgs args)
        {
            animationInProgress = false;
            stopwatch.Stop();
        }

        private void OnSwitchToggled(object? sender, ToggledEventArgs args)
        {
            bold = args.Value;

            if (bold)
            {
                button.FontAttributes = FontAttributes.Bold;
            }
            else
            {
                button.FontAttributes = FontAttributes.None;
            }
        }
    }
}
