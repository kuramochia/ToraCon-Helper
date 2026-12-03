using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using Windows.Graphics;

namespace ToraConHelper.Views;

public sealed class WindowPositionSettings
{
    private readonly Window window;
    private readonly string filePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ToraCon-Helper", "ToraCon-Helper_Window.json");

    public WindowPositionSettings(Window window) => this.window = window;

    public void LoadWindowState()
    {
        WindowBounds? bounds = null;
        if (File.Exists(filePath))
            bounds = JsonSerializer.Deserialize<WindowBounds>(File.ReadAllText(filePath))
                ?? throw new JsonException("Window settings must not be null.");
        else
        {
            var legacy = LegacyFiles().Where(File.Exists).OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault();
            if (legacy != null)
            {
                bounds = WindowBounds.ReadLegacy(File.ReadAllText(legacy));
                if (bounds != null)
                {
                    Services.SettingsFile.Write(filePath, JsonSerializer.Serialize(bounds));
                }
            }
        }

        var handle = WinRT.Interop.WindowNative.GetWindowHandle(window);
        var scale = NativeWindow.GetDpiForWindow(handle) / 96d;
        bounds ??= new WindowBounds { Width = 800, Height = 800 };
        bounds.Validate();
        var savedScale = bounds.Dpi == 0 ? scale : bounds.Dpi / 96d;
        var savedLeft = bounds.Left * savedScale;
        var savedTop = bounds.Top * savedScale;
        var point = new PointInt32(
            (int)Math.Clamp(Math.Round(savedLeft), int.MinValue, int.MaxValue),
            (int)Math.Clamp(Math.Round(savedTop), int.MinValue, int.MaxValue));
        var work = DisplayArea.GetFromPoint(point, DisplayAreaFallback.Nearest).WorkArea;
        window.AppWindow.Move(new PointInt32(work.X, work.Y));
        scale = NativeWindow.GetDpiForWindow(handle) / 96d;
        var width = (int)Math.Round(Math.Min(work.Width, Math.Max(480, bounds.Width) * scale));
        var height = (int)Math.Round(Math.Min(work.Height, Math.Max(320, bounds.Height) * scale));
        var left = (int)Math.Clamp(Math.Round(savedLeft), work.X, work.X + work.Width - width);
        var top = (int)Math.Clamp(Math.Round(savedTop), work.Y, work.Y + work.Height - height);
        window.AppWindow.MoveAndResize(new RectInt32(left, top, width, height));
    }

    public void SaveWindowState()
    {
        if (window.AppWindow.Presenter is OverlappedPresenter { State: not OverlappedPresenterState.Restored }) return;
        var scale = NativeWindow.GetDpiForWindow(WinRT.Interop.WindowNative.GetWindowHandle(window)) / 96d;
        var position = window.AppWindow.Position;
        var size = window.AppWindow.Size;
        var bounds = new WindowBounds
        {
            Left = position.X / scale, Top = position.Y / scale,
            Width = size.Width / scale, Height = size.Height / scale,
            Dpi = (uint)Math.Round(scale * 96),
        };
        bounds.Validate();
        Services.SettingsFile.Write(filePath, JsonSerializer.Serialize(bounds));
    }

    private static IEnumerable<string> LegacyFiles()
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var roots = new List<string> { Path.Combine(local, "ToraConHelper") };
        const int noPackage = 15700; // APPMODEL_ERROR_NO_PACKAGE
        const int insufficientBuffer = 122;
        uint length = 0;
        var result = GetCurrentPackageFullName(ref length, IntPtr.Zero);
        if (result == insufficientBuffer)
        {
            roots.Add(Path.Combine(local, "Packages", Windows.ApplicationModel.Package.Current.Id.FamilyName, "LocalCache", "Local", "ToraConHelper"));
        }
        else if (result != noPackage)
        {
            throw new Win32Exception(result);
        }

        foreach (var root in roots.Where(Directory.Exists))
        foreach (var app in Directory.EnumerateDirectories(root, "ToraConHelper.exe_*"))
        foreach (var version in Directory.EnumerateDirectories(app))
            yield return Path.Combine(version, "user.config");
    }

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern int GetCurrentPackageFullName(ref uint length, IntPtr packageFullName);
}
