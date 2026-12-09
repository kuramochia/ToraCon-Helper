using System;
using System.IO;

namespace ToraConHelper.Views;

public sealed class WindowBounds
{
    public double Left { get; set; }
    public double Top { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public uint Dpi { get; set; }

    public void Validate()
    {
        if (double.IsNaN(Left) || double.IsInfinity(Left) ||
            double.IsNaN(Top) || double.IsInfinity(Top) ||
            double.IsNaN(Width) || double.IsInfinity(Width) ||
            double.IsNaN(Height) || double.IsInfinity(Height) ||
            Width <= 0 || Height <= 0)
        {
            throw new InvalidDataException("Invalid window position or size.");
        }
    }
}
