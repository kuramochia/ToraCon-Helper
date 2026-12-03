using System;

namespace ToraConHelper.Views;

public enum RemainingTimeWarning { None, Yellow, Red }

public static class DisplayFormatting
{
    public static double Miles(double kilometres) => Math.Round(kilometres / 1.609344, 1);
    public static string Distance(float? kilometres, string? game) =>
        kilometres.HasValue && !string.IsNullOrEmpty(game)
            ? $"{kilometres:0} km" + (game == "ATS" ? $" ({Miles(kilometres.Value):0} mile)" : "")
            : "";
    public static string Duration(TimeSpan? time) =>
        time.HasValue ? $"{Math.Floor(time.Value.TotalHours)}:{time.Value.Minutes:00}" : "";
    public static RemainingTimeWarning Warning(TimeSpan? remaining) =>
        !remaining.HasValue ? RemainingTimeWarning.None :
        remaining <= TimeSpan.FromHours(1) ? RemainingTimeWarning.Red :
        remaining <= TimeSpan.FromHours(2) ? RemainingTimeWarning.Yellow : RemainingTimeWarning.None;
}
