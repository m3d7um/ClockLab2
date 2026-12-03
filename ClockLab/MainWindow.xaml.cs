using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace ClockLab;

public partial class MainWindow : Window
{
    private readonly Stopwatch _stopwatch = new();
    private readonly DispatcherTimer _stopwatchTimer;

    public MainWindow()
    {
        InitializeComponent();

        _stopwatchTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(50)
        };
        _stopwatchTimer.Tick += (_, _) => UpdateStopwatchDisplay();
        _stopwatchTimer.Start();

        UpdateStopwatchDisplay();
    }

    private void Start_Click(object sender, RoutedEventArgs e)
    {
        _stopwatch.Start();
    }

    private void Pause_Click(object sender, RoutedEventArgs e)
    {
        _stopwatch.Stop();
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        _stopwatch.Reset();
        UpdateStopwatchDisplay();
    }

    private void UpdateStopwatchDisplay()
    {
        TimeSpan elapsed = _stopwatch.Elapsed;
        int hours = (int)elapsed.TotalHours;
        StopwatchDisplay.Value = $"{hours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";
    }
}
