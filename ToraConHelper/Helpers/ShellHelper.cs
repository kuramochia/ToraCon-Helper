using System.Diagnostics;

namespace ToraConHelper.Helpers;

internal static class ShellHelper
{
    internal static void Open(string target) => Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
}
