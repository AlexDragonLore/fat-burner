using System.Globalization;
using System.Text.RegularExpressions;

namespace MotivatorBot.Domain.ValueObjects;

public sealed record Weight
{
    private static readonly Regex Pattern = new(
        @"^\s*(\d{2,3}([.,]\d{1,2})?)\s*(кг|kg)?\s*$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public decimal Kg { get; }

    private Weight(decimal kg)
    {
        Kg = kg;
    }

    public static Weight? TryParse(string input)
    {
        var match = Pattern.Match(input.Trim());
        if (!match.Success) return null;

        var raw = match.Groups[1].Value.Replace(',', '.');
        if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var kg))
            return null;

        if (kg < 30 || kg > 300) return null;

        return new Weight(Math.Round(kg, 1));
    }
}
