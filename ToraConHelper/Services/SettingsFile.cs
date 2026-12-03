using System;
using System.Diagnostics;
using System.IO;

namespace ToraConHelper.Services;

internal static class SettingsFile
{
    internal static void Write(string path, string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, content);
            File.Move(temporary, path, true);
        }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); }
            catch (IOException ex) { Debug.WriteLine($"Failed to remove temporary settings file: {ex}"); }
        }
    }
}
