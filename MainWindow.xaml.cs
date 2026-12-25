using System.Runtime.InteropServices;
using System.Windows.Threading;
using System.Windows;
using System.Windows.Input;

namespace NeonBatteryWidget;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _batteryTimer;

    public MainWindow()
    {
        InitializeComponent();
        _batteryTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(30)
        };
        _batteryTimer.Tick += (_, _) => UpdateBatteryStatus();
        UpdateBatteryStatus();
        _batteryTimer.Start();
    }

    private void UpdateBatteryStatus()
    {
        if (!GetSystemPowerStatus(out var status))
        {
            BatteryPercentText.Text = "--%";
            BatteryStateText.Text = "STATUS UNAVAILABLE";
            return;
        }

        if (status.BatteryFlag == 128)
        {
            BatteryPercentText.Text = "N/A";
            BatteryStateText.Text = "NO BATTERY";
            return;
        }

        BatteryPercentText.Text = status.BatteryLifePercent <= 100
            ? $"{status.BatteryLifePercent}%"
            : "--%";

        BatteryStateText.Text = (status.BatteryFlag & 8) != 0
            ? "CHARGING"
            : status.ACLineStatus == 1
                ? "PLUGGED IN"
                : status.ACLineStatus == 0
                    ? "ON BATTERY"
                    : "POWER STATUS UNKNOWN";
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left && e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void ResizeGrip_DragDelta(object sender, System.Windows.Controls.Primitives.DragDeltaEventArgs e)
    {
        Width = Math.Max(MinWidth, ActualWidth + e.HorizontalChange);
        Height = Math.Max(MinHeight, ActualHeight + e.VerticalChange);
    }

    private void KeepOnTopMenuItem_Click(object sender, RoutedEventArgs e)
    {
        Topmost = KeepOnTopMenuItem.IsChecked;
    }

    private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
    {
        _batteryTimer.Stop();
        Close();
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetSystemPowerStatus(out SystemPowerStatus systemPowerStatus);

    [StructLayout(LayoutKind.Sequential)]
    private struct SystemPowerStatus
    {
        public byte ACLineStatus;
        public byte BatteryFlag;
        public byte BatteryLifePercent;
        public byte SystemStatusFlag;
        public int BatteryLifeTime;
        public int BatteryFullLifeTime;
    }
}
