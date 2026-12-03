using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using ToraConHelper.Helpers;

namespace ToraConHelper;

internal sealed class MessageOnlyWindow : IDisposable
{
    private readonly IntPtr window;
    private readonly SubclassProc callback;
    private readonly Action shutdown;

    internal MessageOnlyWindow(IntPtr window, Action shutdown)
    {
        this.window = window;
        this.shutdown = shutdown;
        callback = ProcessMessage;
        if (!SetWindowSubclass(window, callback, 1, IntPtr.Zero))
            throw new Win32Exception(Marshal.GetLastWin32Error());
    }

    private IntPtr ProcessMessage(IntPtr hwnd, uint message, IntPtr wParam, IntPtr lParam, UIntPtr id, IntPtr data)
    {
        if (message == 0x11)
        {
            if ((lParam.ToInt64() & 1) != 0)
                Marshal.ThrowExceptionForHR(unchecked((int)RelaunchHelper.RegisterApplicationRestart(null,
                    RelaunchHelper.RestartFlags.RESTART_NO_CRASH | RelaunchHelper.RestartFlags.RESTART_NO_HANG | RelaunchHelper.RestartFlags.RESTART_NO_REBOOT)));
            return new IntPtr(1);
        }
        if (message == 0x16 && wParam != IntPtr.Zero) shutdown();
        return DefSubclassProc(hwnd, message, wParam, lParam);
    }

    public void Dispose() => RemoveWindowSubclass(window, callback, 1);

    private delegate IntPtr SubclassProc(IntPtr hwnd, uint message, IntPtr wParam, IntPtr lParam, UIntPtr id, IntPtr data);
    [DllImport("comctl32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowSubclass(IntPtr hwnd, SubclassProc callback, UIntPtr id, IntPtr data);
    [DllImport("comctl32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RemoveWindowSubclass(IntPtr hwnd, SubclassProc callback, UIntPtr id);
    [DllImport("comctl32.dll")]
    private static extern IntPtr DefSubclassProc(IntPtr hwnd, uint message, IntPtr wParam, IntPtr lParam);
}
