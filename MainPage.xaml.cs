using System.Diagnostics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;

namespace ClockLab;

public partial class MainPage : ContentPage
{
    private readonly Stopwatch _stopwatch = new();

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnStartClicked(object sender, EventArgs e)
    {
        if (_stopwatch.IsRunning)
            return;

        _stopwatch.Start();

        Dispatcher.StartTimer(TimeSpan.FromMilliseconds(30), () =>
        {
            StopwatchDisplay.Elapsed = _stopwatch.Elapsed;
            return _stopwatch.IsRunning;
        });
    }

    private void OnPauseClicked(object sender, EventArgs e)
    {
        _stopwatch.Stop();
        StopwatchDisplay.Elapsed = _stopwatch.Elapsed;
    }

    private void OnResetClicked(object sender, EventArgs e)
    {
        _stopwatch.Reset();
        StopwatchDisplay.Elapsed = TimeSpan.Zero;
    }
}
