using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Interop;

namespace ToraConHelper.Views;

public sealed class WindowPositionSettings
{
    private const uint SwpNoSize = 0x0001;
    private const uint SwpNoZOrder = 0x0004;
    private const uint SwpNoActivate = 0x0010;

    private readonly Window window;
    private readonly string filePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ToraCon-Helper", "ToraCon-Helper_Window.json");

    public WindowPositionSettings(Window window) => this.window = window;

    public void LoadWindowState()
    {
        WindowBounds bounds;
        if (File.Exists(filePath))
        {
            bounds = JsonSerializer.Deserialize<WindowBounds>(File.ReadAllText(filePath))
                ?? throw new JsonException("Window settings must not be null.");
        }
        else
        {
            bounds = new WindowBounds { Width = 800, Height = 800 };
        }

        bounds.Validate();
        var handle = new WindowInteropHelper(window).Handle;
        var scale = GetDpiScale(handle);
        var savedScale = bounds.Dpi == 0 ? scale : bounds.Dpi / 96d;
        var savedLeft = bounds.Left * savedScale;
        var savedTop = bounds.Top * savedScale;
        var screen = Screen.FromPoint(new System.Drawing.Point(ToInt32(savedLeft), ToInt32(savedTop)));
        var work = screen.WorkingArea;

        SetWindowPosition(handle, work.Left, work.Top, 0, 0, SwpNoSize);

        scale = GetDpiScale(handle);
        var width = ToBoundedDimension(bounds.Width, scale, work.Width, 480);
        var height = ToBoundedDimension(bounds.Height, scale, work.Height, 320);
        var left = ToBoundedPosition(savedLeft, work.Left, work.Right - width);
        var top = ToBoundedPosition(savedTop, work.Top, work.Bottom - height);
        SetWindowPosition(handle, left, top, width, height, 0);
    }

    public void SaveWindowState()
    {
        var json = GetSerializedWindowBounds();
        if (json != null) WriteSettingsFile(json);
    }

    public Task SaveWindowStateAsync()
    {
        var json = GetSerializedWindowBounds();
        return json == null
            ? Task.CompletedTask
            : Task.Run(() => WriteSettingsFile(json));
    }

    private void WriteSettingsFile(string content)
    {
        var directory = Path.GetDirectoryName(filePath)
            ?? throw new ArgumentException("The settings file path must include a directory.", nameof(filePath));
        Directory.CreateDirectory(directory);
        var temporary = filePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, content);
            if (File.Exists(filePath)) File.Replace(temporary, filePath, null);
            else File.Move(temporary, filePath);
        }
        finally
        {
            try
            {
                if (File.Exists(temporary)) File.Delete(temporary);
            }
            catch (IOException ex)
            {
                Debug.WriteLine($"Failed to remove temporary settings file: {ex}");
            }
        }
    }

    private string? GetSerializedWindowBounds()
    {
        if (window.WindowState != WindowState.Normal) return null;

        var handle = new WindowInteropHelper(window).Handle;
        if (handle == IntPtr.Zero) return null;
        if (!GetWindowRect(handle, out var rectangle))
            throw new Win32Exception(Marshal.GetLastWin32Error());

        var scale = GetDpiScale(handle);
        var bounds = new WindowBounds
        {
            Left = rectangle.Left / scale,
            Top = rectangle.Top / scale,
            Width = (rectangle.Right - rectangle.Left) / scale,
            Height = (rectangle.Bottom - rectangle.Top) / scale,
            Dpi = (uint)Math.Round(scale * 96),
        };
        bounds.Validate();
        return JsonSerializer.Serialize(bounds);
    }

    private static double GetDpiScale(IntPtr handle)
    {
        var dpi = GetDpiForWindow(handle);
        if (dpi == 0) throw new InvalidOperationException("Could not retrieve the window DPI.");
        return dpi / 96d;
    }

    private static int ToInt32(double value)
    {
        if (double.IsNaN(value)) return 0;
        if (value <= int.MinValue) return int.MinValue;
        if (value >= int.MaxValue) return int.MaxValue;
        return (int)Math.Round(value);
    }

    private static int ToBoundedDimension(double value, double scale, int maximum, int minimum)
    {
        var dimension = Math.Min(maximum, Math.Max(minimum, value) * scale);
        return Math.Max(1, ToInt32(dimension));
    }

    private static int ToBoundedPosition(double value, int minimum, int maximum)
    {
        return ToInt32(Math.Max(minimum, Math.Min(maximum, value)));
    }

    private static void SetWindowPosition(IntPtr handle, int x, int y, int width, int height, uint flags)
    {
        if (!SetWindowPos(handle, IntPtr.Zero, x, y, width, height, flags | SwpNoZOrder | SwpNoActivate))
            throw new Win32Exception(Marshal.GetLastWin32Error());
    }

    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr handle);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowRect(IntPtr handle, out NativeRect rectangle);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(IntPtr handle, IntPtr insertAfter, int x, int y, int width, int height, uint flags);

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }
}
