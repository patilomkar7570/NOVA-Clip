using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using NOVA.Clip.Core.Models;

namespace NOVA.Clip.Infrastructure.Windows;

public sealed class SystemControlsService
{
    private const int WM_APPCOMMAND = 0x0319;
    private const int APPCOMMAND_VOLUME_MUTE = 0x80000;
    private const int APPCOMMAND_VOLUME_DOWN = 0x90000;
    private const int APPCOMMAND_VOLUME_UP = 0xA0000;
    private const int APPCOMMAND_MEDIA_NEXTTRACK = 0xB0000;
    private const int APPCOMMAND_MEDIA_PREVIOUSTRACK = 0xC0000;
    private const int APPCOMMAND_MEDIA_PLAY_PAUSE = 0xE0000;

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern IntPtr GetShellWindow();

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left, Top, Right, Bottom;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MONITORINFO
    {
        public int cbSize;
        public RECT rcMonitor;
        public RECT rcWork;
        public uint dwFlags;
    }

    private static void SendAppCommand(int command)
    {
        IntPtr target = GetShellWindow();
        if (target == IntPtr.Zero) target = GetForegroundWindow();
        if (target != IntPtr.Zero)
        {
            SendMessage(target, WM_APPCOMMAND, target, (IntPtr)command);
        }
    }

    public void MediaPlayPause() => SendAppCommand(APPCOMMAND_MEDIA_PLAY_PAUSE);
    public void MediaNext() => SendAppCommand(APPCOMMAND_MEDIA_NEXTTRACK);
    public void MediaPrevious() => SendAppCommand(APPCOMMAND_MEDIA_PREVIOUSTRACK);
    public void VolumeUp() => SendAppCommand(APPCOMMAND_VOLUME_UP);
    public void VolumeDown() => SendAppCommand(APPCOMMAND_VOLUME_DOWN);
    public void VolumeMuteToggle() => SendAppCommand(APPCOMMAND_VOLUME_MUTE);

    public MediaPlaybackInfo GetCurrentMediaInfo()
    {
        string[] mediaProcs = ["Spotify", "vlc", "foobar2000", "Music.UI", "AppleMusic", "YouTubeMusic"];
        foreach (string procName in mediaProcs)
        {
            try
            {
                var procs = Process.GetProcessesByName(procName);
                foreach (var p in procs)
                {
                    string title = p.MainWindowTitle?.Trim() ?? string.Empty;
                    if (!string.IsNullOrEmpty(title) &&
                        !string.Equals(title, procName, StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(title, "Spotify Free", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(title, "Spotify Premium", StringComparison.OrdinalIgnoreCase))
                    {
                        return new MediaPlaybackInfo
                        {
                            Title = title,
                            Subtitle = $"Playing via {procName}",
                            IsActive = true,
                            SourceApp = procName
                        };
                    }
                }
            }
            catch { }
        }

        string[] browsers = ["msedge", "chrome", "brave", "firefox"];
        foreach (string b in browsers)
        {
            try
            {
                var procs = Process.GetProcessesByName(b);
                foreach (var p in procs)
                {
                    string title = p.MainWindowTitle?.Trim() ?? string.Empty;
                    if (title.Contains("YouTube", StringComparison.OrdinalIgnoreCase) ||
                        title.Contains("Spotify", StringComparison.OrdinalIgnoreCase) ||
                        title.Contains("SoundCloud", StringComparison.OrdinalIgnoreCase))
                    {
                        return new MediaPlaybackInfo
                        {
                            Title = title,
                            Subtitle = $"Media tab in {b}",
                            IsActive = true,
                            SourceApp = b
                        };
                    }
                }
            }
            catch { }
        }

        return new MediaPlaybackInfo();
    }

    public bool IsForegroundFullscreen(IntPtr ownWindowHandle)
    {
        try
        {
            IntPtr fg = GetForegroundWindow();
            if (fg == IntPtr.Zero || fg == ownWindowHandle || fg == GetShellWindow())
                return false;

            if (!GetWindowRect(fg, out RECT winRect)) return false;

            IntPtr monitor = MonitorFromWindow(fg, 2); // MONITOR_DEFAULTTONEAREST
            var mi = new MONITORINFO { cbSize = Marshal.SizeOf<MONITORINFO>() };
            if (!GetMonitorInfo(monitor, ref mi)) return false;

            return winRect.Left <= mi.rcMonitor.Left &&
                   winRect.Top <= mi.rcMonitor.Top &&
                   winRect.Right >= mi.rcMonitor.Right &&
                   winRect.Bottom >= mi.rcMonitor.Bottom;
        }
        catch
        {
            return false;
        }
    }

    public void TriggerScreenSnip()
    {
        try
        {
            Process.Start(new ProcessStartInfo { FileName = "ms-screenclip:", UseShellExecute = true });
        }
        catch { }
    }

    public void OpenDownloadsFolder()
    {
        try
        {
            string downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            Process.Start(new ProcessStartInfo { FileName = downloads, UseShellExecute = true });
        }
        catch { }
    }

    public void OpenWindowsSettings(string uri = "ms-settings:")
    {
        try
        {
            Process.Start(new ProcessStartInfo { FileName = uri, UseShellExecute = true });
        }
        catch { }
    }
}
