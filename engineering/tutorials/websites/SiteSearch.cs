using System;
using System.Collections.Generic;

namespace GodviewGuides;

/// <summary>Builds a search address for a known site. Pure code: nothing is opened here.</summary>
public static class SiteSearch
{
    // {0} is the encoded query. Documented = the owner publishes this format; the others are the addresses the sites use today.
    public sealed record Route(string Host, string Template, bool Documented);

    public static readonly IReadOnlyDictionary<string, Route> Routes = new Dictionary<string, Route>(StringComparer.OrdinalIgnoreCase)
    {
        ["google maps"] = new("www.google.com", "https://www.google.com/maps/search/?api=1&query={0}", true),
        ["wikipedia"] = new("en.wikipedia.org", "https://en.wikipedia.org/w/index.php?search={0}", false),
        ["github"] = new("github.com", "https://github.com/search?q={0}", false),
        ["google"] = new("www.google.com", "https://www.google.com/search?q={0}", false),
        ["youtube"] = new("www.youtube.com", "https://www.youtube.com/results?search_query={0}", false),
        ["reddit"] = new("www.reddit.com", "https://www.reddit.com/search/?q={0}", false),
        ["amazon"] = new("www.amazon.com", "https://www.amazon.com/s?k={0}", false),
        ["twitch"] = new("www.twitch.tv", "https://www.twitch.tv/search?term={0}", false),
        ["bing"] = new("www.bing.com", "https://www.bing.com/search?q={0}", false),
    };

    public static Uri? Build(string site, string query)
    {
        query = query.Trim();
        if (query.Length is 0 or > 500 || !Routes.TryGetValue(site.Trim(), out var route)) return null;
        return new Uri(string.Format(route.Template, Uri.EscapeDataString(query)));
    }

    /// <summary>Fallback for a site without a route: a Google search limited to that host.</summary>
    public static Uri? ViaGoogle(string host, string query)
    {
        if (Uri.CheckHostName(host) != UriHostNameType.Dns || string.IsNullOrWhiteSpace(query)) return null;
        return new Uri("https://www.google.com/search?q=" + Uri.EscapeDataString("site:" + host + " " + query.Trim()));
    }

    /// <summary>After navigation, check the browser is on the intended site and still carries the query.</summary>
    public static bool Landed(Uri wanted, string? addressBar)
    {
        if (string.IsNullOrWhiteSpace(addressBar)) return false;
        if (!addressBar.Contains("://")) addressBar = "https://" + addressBar; // browsers hide the scheme
        if (!Uri.TryCreate(addressBar, UriKind.Absolute, out var now)) return false;
        static string Bare(string h) => h.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? h[4..] : h;
        static string Plain(string s) => Uri.UnescapeDataString(s.Replace('+', ' ')).Replace('_', ' ').Trim();
        static IEnumerable<(string Name, string Value)> Pairs(Uri u)
        {
            foreach (string part in u.Query.TrimStart('?').Split('&'))
                if (part.Split('=', 2) is { Length: 2 } p) yield return (Plain(p[0]), Plain(p[1]));
        }
        static bool Same(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);
        if (now.Scheme is not ("http" or "https") || !Same(Bare(now.Host), Bare(wanted.Host))) return false;

        var ask = ("", "");
        foreach (var p in Pairs(wanted)) ask = p; // every template puts the query last
        string path = now.AbsolutePath.TrimEnd('/');
        // Same results page and exactly the same query. A sign-in or robot-check page can carry the query too, so compare the path.
        if (Same(path, wanted.AbsolutePath.TrimEnd('/')))
            foreach (var p in Pairs(now)) if (p.Name == ask.Item1) return Same(p.Value, ask.Item2);
        // An exact title can redirect to the article itself: "Alan Turing" becomes /wiki/Alan_Turing.
        if (wanted.Host.EndsWith(".wikipedia.org", StringComparison.Ordinal) && path.StartsWith("/wiki/", StringComparison.Ordinal))
            return Same(Plain(path[6..]), ask.Item2);
        // Google Maps moves the query into the path: /maps/search/coffee+shops/@...
        const string maps = "/maps/search/";
        return wanted.AbsolutePath.StartsWith(maps, StringComparison.Ordinal) && path.StartsWith(maps, StringComparison.Ordinal)
            && Same(Plain(path[maps.Length..].Split('/')[0]), ask.Item2);
    }
}
