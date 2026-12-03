using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using System;
using System.Threading;

namespace ToraConHelper;

public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var install = args.Length == 1 && string.Equals("-install", args[0], StringComparison.OrdinalIgnoreCase);
        using var singleInstanceEvent = new EventWaitHandle(false, EventResetMode.AutoReset, install ? null : "ToraConHelper", out var createdNew);
        if (!install && !createdNew)
        {
            singleInstanceEvent.Set();
            return;
        }

        WinRT.ComWrappersSupport.InitializeComWrappers();
        Application.Start(parameters =>
        {
            SynchronizationContext.SetSynchronizationContext(
                new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread()));
            _ = new App(singleInstanceEvent, install);
        });
    }
}
