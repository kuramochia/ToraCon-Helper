using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;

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
        if (!double.IsFinite(Left) || !double.IsFinite(Top) || !double.IsFinite(Width) || !double.IsFinite(Height) ||
            Width <= 0 || Height <= 0)
            throw new InvalidDataException("Invalid window position or size.");
    }

    internal static WindowBounds? ReadLegacy(string xml)
    {
        var section = XDocument.Parse(xml).Descendants("ToraConHelper.Properties.Settings").SingleOrDefault();
        if (section == null) return null;
        double Get(string name)
        {
            var text = section.Elements("setting").Single(e => (string?)e.Attribute("name") == name).Element("value")?.Value;
            return double.Parse(text ?? throw new InvalidDataException($"Missing window setting: {name}"), CultureInfo.InvariantCulture);
        }
        var bounds = new WindowBounds
        {
            Left = Get("WindowLeft"), Top = Get("WindowTop"),
            Width = Get("WindowWidth"), Height = Get("WindowHeight"),
        };
        if (bounds.Width == 0 && bounds.Height == 0) return null;
        bounds.Validate();
        return bounds;
    }
}
