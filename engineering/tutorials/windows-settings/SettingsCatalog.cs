using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace GodviewGuides;

/// <summary>Maps spoken setting names to Settings pages. Pure code: no window or registry access.</summary>
public static class SettingsCatalog
{
    public sealed record Page(string Uri, string Title, string[] Phrases, string Needs);

    public static IReadOnlyList<Page> Load(string tsvPath) => File.ReadLines(tsvPath)
        .Skip(1).Where(line => line.Length > 0)
        .Select(line => line.Split('\t'))
        .Select(c => c.Length == 4 ? new Page(c[0], c[1], c[2].Split('|'), c[3])
                                   : throw new FormatException("Expected 4 columns: " + string.Join(" / ", c)))
        .ToArray();

    static string Words(string s) // speech recognizers write "wi fi"
    {
        string plain = Regex.Replace(s.ToLowerInvariant(), @"[^\p{L}\p{N}]+", " ").Trim();
        return Regex.Replace(plain, @"\bwi fi\b", "wifi");
    }

    /// <summary>
    /// Returns the page whose phrase is the longest whole-word match.
    /// Returns null when nothing matches, or when the request also names a different page, so the caller can ask.
    /// </summary>
    public static Page? Find(IReadOnlyList<Page> pages, string request)
    {
        string text = " " + Words(request) + " ";
        var hits = pages
            .SelectMany(p => p.Phrases.Select(f => (Page: p, Phrase: Words(f))))
            .Where(h => h.Phrase.Length > 0)
            .Select(h => (h.Page, h.Phrase, Start: text.IndexOf(" " + h.Phrase + " ", StringComparison.Ordinal)))
            .Where(h => h.Start >= 0).OrderByDescending(h => h.Phrase.Length).ToArray();
        if (hits.Length == 0) return null;
        var best = hits[0];
        // "network" inside "forget a network" is the same request. "wifi and bluetooth" is two.
        bool Inside((Page Page, string Phrase, int Start) h) =>
            h.Start >= best.Start && h.Start + h.Phrase.Length <= best.Start + best.Phrase.Length && h.Phrase.Length < best.Phrase.Length;
        return hits.All(h => h.Page == best.Page || Inside(h)) ? best.Page : null;
    }
}
