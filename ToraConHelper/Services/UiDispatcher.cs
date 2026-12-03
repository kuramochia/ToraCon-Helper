using Microsoft.UI.Dispatching;
using System;
using System.Diagnostics;

namespace ToraConHelper.Services;

public sealed class UiDispatcher : IDisposable
{
    private readonly DispatcherQueue queue = DispatcherQueue.GetForCurrentThread()
        ?? throw new InvalidOperationException("The UI dispatcher must be created on the UI thread.");
    private volatile bool isExiting;

    public void Enqueue(Action action)
    {
        if (isExiting) return;
        if (queue.HasThreadAccess)
        {
            action();
        }
        else if (!queue.TryEnqueue(() => { if (!isExiting) action(); }))
        {
            if (!isExiting)
            {
                Debug.WriteLine("The UI dispatcher rejected an update before shutdown.");
                throw new InvalidOperationException("The UI dispatcher rejected an update.");
            }
        }
    }

    public void Dispose() => isExiting = true;
}
