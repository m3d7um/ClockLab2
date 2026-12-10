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
        StopwatchDisplay.Value = FormatElapsed(_stopwatch.Elapsed);
    }

    private void OnStartClicked(object sender, EventArgs e)
    {
        if (_stopwatch.IsRunning)
            return;

        _stopwatch.Start();

        Dispatcher.StartTimer(TimeSpan.FromMilliseconds(30), () =>
        {
            StopwatchDisplay.Value = FormatElapsed(_stopwatch.Elapsed);
            return _stopwatch.IsRunning;
        });
    }

    private void OnPauseClicked(object sender, EventArgs e)
    {
        _stopwatch.Stop();
        StopwatchDisplay.Value = FormatElapsed(_stopwatch.Elapsed);
    }

    private void OnResetClicked(object sender, EventArgs e)
    {
        _stopwatch.Reset();
        StopwatchDisplay.Value = FormatElapsed(_stopwatch.Elapsed);
    }

    // Формат времени формируется здесь, вне графического компонента.
    private static string FormatElapsed(TimeSpan elapsed)
    {
        int minutes = (int)elapsed.TotalMinutes;
        int seconds = elapsed.Seconds;
        int hundredths = elapsed.Milliseconds / 10;

        return $"{minutes:00}:{seconds:00}:{hundredths:00}";
    }
}
