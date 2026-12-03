using System;
using System.Runtime.InteropServices;

namespace ToraConHelper;

internal static class NativeWindow
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "MessageBoxW")]
    private static extern int MessageBox(IntPtr hwnd, string message, string title, uint flags);
    [DllImport("user32.dll")]
    internal static extern uint GetDpiForWindow(IntPtr hwnd);
    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr CreateIcon(IntPtr instance, int width, int height, byte planes, byte bits, byte[] mask, byte[] color);
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr icon);

    internal static void ShowError(string message) => MessageBox(IntPtr.Zero, message, "ToraCon-Helper", 0x10);

    internal static void SetRunningOverlay(IntPtr hwnd, bool running)
    {
        var taskbar = (ITaskbarList3)new TaskbarList();
        IntPtr icon = IntPtr.Zero;
        try
        {
            if (running)
            {
                var mask = new byte[32];
                var pixels = new byte[16 * 16 * 4];
                for (var y = 0; y < 16; y++)
                for (var x = 0; x < 16; x++)
                {
                    if (x > 14 - Math.Abs(8 - y) * 2)
                    {
                        mask[y * 2 + x / 8] |= (byte)(0x80 >> (x % 8));
                        continue;
                    }
                    var i = (y * 16 + x) * 4;
                    pixels[i] = 0xD4;
                    pixels[i + 1] = 0x78;
                    pixels[i + 3] = 0xFF;
                }
                icon = CreateIcon(IntPtr.Zero, 16, 16, 1, 32, mask, pixels);
                if (icon == IntPtr.Zero) throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
            }
            taskbar.HrInit();
            taskbar.SetOverlayIcon(hwnd, icon, running ? "テレメトリー動作中" : "");
        }
        finally
        {
            if (icon != IntPtr.Zero) DestroyIcon(icon);
            Marshal.ReleaseComObject(taskbar);
        }
    }

    [ComImport, Guid("56FDF344-FD6D-11d0-958A-006097C9A090"), ClassInterface(ClassInterfaceType.None)]
    private class TaskbarList { }

    [ComImport, Guid("EA1AFB91-9E28-4B86-90E9-9E9F8A5EEFAF"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface ITaskbarList3
    {
        void HrInit();
        void AddTab(IntPtr hwnd);
        void DeleteTab(IntPtr hwnd);
        void ActivateTab(IntPtr hwnd);
        void SetActiveAlt(IntPtr hwnd);
        void MarkFullscreenWindow(IntPtr hwnd, [MarshalAs(UnmanagedType.Bool)] bool fullscreen);
        void SetProgressValue(IntPtr hwnd, ulong completed, ulong total);
        void SetProgressState(IntPtr hwnd, int state);
        void RegisterTab(IntPtr tab, IntPtr parent);
        void UnregisterTab(IntPtr tab);
        void SetTabOrder(IntPtr tab, IntPtr before);
        void SetTabActive(IntPtr tab, IntPtr parent, uint reserved);
        void ThumbBarAddButtons(IntPtr hwnd, uint count, IntPtr buttons);
        void ThumbBarUpdateButtons(IntPtr hwnd, uint count, IntPtr buttons);
        void ThumbBarSetImageList(IntPtr hwnd, IntPtr images);
        void SetOverlayIcon(IntPtr hwnd, IntPtr icon, [MarshalAs(UnmanagedType.LPWStr)] string description);
    }
}
