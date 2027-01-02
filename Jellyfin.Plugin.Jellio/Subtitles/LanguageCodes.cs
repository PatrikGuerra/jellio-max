using System.Collections.Generic;
using System.Globalization;

namespace Jellyfin.Plugin.Jellio.Subtitles;

/// <summary>
/// Compares language codes. Jellyfin files use three-letter codes, but a user types "pt", "pt-BR" or "por" and means the same language.
/// </summary>
internal static class LanguageCodes
{
    // Every spelling maps to the three-letter code. Only the common languages are listed, any other code is compared as it is.
    private static readonly Dictionary<string, string> Aliases = new()
    {
        ["en"] = "eng",
        ["pt"] = "por",
        ["pob"] = "por",
        ["es"] = "spa",
        ["fr"] = "fra",
        ["fre"] = "fra",
        ["de"] = "deu",
        ["ger"] = "deu",
        ["it"] = "ita",
        ["ja"] = "jpn",
        ["ko"] = "kor",
        ["zh"] = "zho",
        ["chi"] = "zho",
        ["ru"] = "rus",
        ["nl"] = "nld",
        ["dut"] = "nld",
        ["pl"] = "pol",
        ["tr"] = "tur",
        ["ar"] = "ara",
        ["hi"] = "hin",
        ["sv"] = "swe",
        ["da"] = "dan",
        ["no"] = "nor",
        ["fi"] = "fin",
        ["cs"] = "ces",
        ["cze"] = "ces",
        ["hu"] = "hun",
        ["el"] = "ell",
        ["gre"] = "ell",
        ["he"] = "heb",
        ["th"] = "tha",
        ["vi"] = "vie",
        ["id"] = "ind",
        ["uk"] = "ukr",
        ["ro"] = "ron",
        ["rum"] = "ron",
    };

    public static string Normalize(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return string.Empty;
        }

        // "pt-BR" and "pt_BR" are the language "pt" in a region.
        var language = code.Trim().ToLower(CultureInfo.InvariantCulture).Split('-', '_')[0];
        return Aliases.GetValueOrDefault(language, language);
    }

    /// <summary>
    /// Splits the text of a setting such as "por, eng" into normalized codes. Empty parts are dropped.
    /// </summary>
    /// <param name="text">The comma-separated language codes.</param>
    /// <returns>The normalized codes, in the order typed.</returns>
    public static IReadOnlyList<string> ParseList(string? text)
    {
        var codes = new List<string>();
        foreach (var part in (text ?? string.Empty).Split(',', ';', ' '))
        {
            var code = Normalize(part);
            if (code.Length > 0 && !codes.Contains(code))
            {
                codes.Add(code);
            }
        }

        return codes;
    }
}
