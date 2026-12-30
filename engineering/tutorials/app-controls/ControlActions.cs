using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Automation;

namespace GodviewGuides;

/// <summary>Reads a window's controls and acts through UI Automation patterns. Call from a worker thread, not the WPF UI thread.</summary>
public static class ControlActions
{
    public sealed record Seen(AutomationElement Element, string Name, string Id, string Kind, System.Windows.Rect Rect);
    public enum Outcome { Confirmed, SentUnconfirmed, NotSupported, Ambiguous, NotFound }

    /// <summary>
    /// Chromium and Electron build their tree on demand, so the first read can be nearly empty.
    /// Keep the best read and stop once two consecutive reads agree on a useful count.
    /// </summary>
    public static IReadOnlyList<Seen> ReadWindow(nint hwnd, CancellationToken ct, int budgetMs = 1500, int useful = 8)
    {
        IReadOnlyList<Seen> best = [];
        int last = -1;
        long end = Environment.TickCount64 + budgetMs;
        do
        {
            ct.ThrowIfCancellationRequested();
            var now = ReadOnce(hwnd);
            if (now.Count > best.Count) best = now;
            if (now.Count >= useful && now.Count == last) break;
            last = now.Count;
            ct.WaitHandle.WaitOne(120);
        } while (Environment.TickCount64 < end);
        return best;
    }

    static IReadOnlyList<Seen> ReadOnce(nint hwnd)
    {
        // One cached query replaces several cross-process calls per control.
        var cache = new CacheRequest { TreeScope = TreeScope.Element, AutomationElementMode = AutomationElementMode.Full };
        foreach (var p in new[] { AutomationElement.NameProperty, AutomationElement.AutomationIdProperty, AutomationElement.ControlTypeProperty,
                                  AutomationElement.BoundingRectangleProperty, AutomationElement.IsPasswordProperty }) cache.Add(p);
        var usable = new AndCondition(
            new PropertyCondition(AutomationElement.IsControlElementProperty, true),
            new PropertyCondition(AutomationElement.IsOffscreenProperty, false),
            new PropertyCondition(AutomationElement.IsEnabledProperty, true));
        try
        {
            using (cache.Activate())
                return AutomationElement.FromHandle(hwnd).FindAll(TreeScope.Descendants, usable).Cast<AutomationElement>()
                    .Where(e => !e.Cached.IsPassword && !e.Cached.BoundingRectangle.IsEmpty)
                    .Select(e => new Seen(e, e.Cached.Name ?? "", e.Cached.AutomationId ?? "",
                        e.Cached.ControlType.ProgrammaticName.Replace("ControlType.", ""), e.Cached.BoundingRectangle)).ToArray();
        }
        catch (Exception e) when (e is ElementNotAvailableException or COMException or InvalidOperationException) { return []; }
    }

    /// <summary>Exact name first, then unique prefix. Two equal matches return Ambiguous rather than a guess.</summary>
    public static (Outcome Result, Seen? Item) Find(IReadOnlyList<Seen> items, string name, params string[] kinds)
    {
        var pool = items.Where(i => kinds.Length == 0 || kinds.Contains(i.Kind)).ToArray();
        var hits = pool.Where(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (hits.Length == 0) hits = pool.Where(i => i.Name.StartsWith(name, StringComparison.OrdinalIgnoreCase)).ToArray();
        // The text inside a button often repeats the button's name. That is one control, not two.
        if (hits.Length > 1)
            hits = hits.Where(t => t.Kind != "Text" || !hits.Any(o => o.Kind != "Text" && o.Name == t.Name && o.Rect.Contains(t.Rect))).ToArray();
        return hits.Length switch { 0 => (Outcome.NotFound, null), 1 => (Outcome.Confirmed, hits[0]), _ => (Outcome.Ambiguous, null) };
    }

    /// <summary>Sets a switch or check box to a requested state. Never toggles blindly.</summary>
    public static Outcome SetToggle(AutomationElement e, bool on)
    {
        if (!e.TryGetCurrentPattern(TogglePattern.Pattern, out var raw)) return Outcome.NotSupported;
        var toggle = (TogglePattern)raw;
        var want = on ? ToggleState.On : ToggleState.Off;
        for (int i = 0; i < 2 && toggle.Current.ToggleState != want; i++) // two steps cover three-state boxes
        {
            var before = toggle.Current.ToggleState;
            toggle.Toggle();
            if (!Wait(() => toggle.Current.ToggleState != before)) return Outcome.SentUnconfirmed;
        }
        // Some switches accept the change and then put themselves back. Look again before saying it worked.
        if (toggle.Current.ToggleState == want) Thread.Sleep(200);
        return toggle.Current.ToggleState == want ? Outcome.Confirmed : Outcome.SentUnconfirmed;
    }

    /// <summary>Sets a slider by percentage of its own range.</summary>
    public static Outcome SetSlider(AutomationElement e, double percent)
    {
        if (!e.TryGetCurrentPattern(RangeValuePattern.Pattern, out var raw)) return Outcome.NotSupported;
        var range = (RangeValuePattern)raw;
        if (range.Current.IsReadOnly) return Outcome.NotSupported;
        double min = range.Current.Minimum, max = range.Current.Maximum;
        double want = min + (max - min) * Math.Clamp(percent, 0, 100) / 100;
        double step = Math.Max(range.Current.SmallChange, (max - min) / 100);
        range.SetValue(want);
        return Wait(() => Math.Abs(range.Current.Value - want) <= step) ? Outcome.Confirmed : Outcome.SentUnconfirmed;
    }

    public static Outcome SetText(AutomationElement e, string text)
    {
        if (e.Current.IsPassword || !e.TryGetCurrentPattern(ValuePattern.Pattern, out var raw)) return Outcome.NotSupported;
        var value = (ValuePattern)raw;
        if (value.Current.IsReadOnly) return Outcome.NotSupported;
        value.SetValue(text);
        return Wait(() => value.Current.Value == text) ? Outcome.Confirmed : Outcome.SentUnconfirmed;
    }

    public static Outcome Select(AutomationElement e)
    {
        if (!e.TryGetCurrentPattern(SelectionItemPattern.Pattern, out var raw)) return Outcome.NotSupported;
        var item = (SelectionItemPattern)raw;
        item.Select();
        return Wait(() => item.Current.IsSelected) ? Outcome.Confirmed : Outcome.SentUnconfirmed;
    }

    public static Outcome Expand(AutomationElement e, bool open)
    {
        if (!e.TryGetCurrentPattern(ExpandCollapsePattern.Pattern, out var raw)) return Outcome.NotSupported;
        var menu = (ExpandCollapsePattern)raw;
        if (menu.Current.ExpandCollapseState == ExpandCollapseState.LeafNode) return Outcome.NotSupported;
        if (open) menu.Expand(); else menu.Collapse();
        var want = open ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed;
        return Wait(() => menu.Current.ExpandCollapseState == want) ? Outcome.Confirmed : Outcome.SentUnconfirmed;
    }

    /// <summary>A button has no state of its own. The caller supplies the visible change that proves success.</summary>
    public static Outcome Press(AutomationElement e, Func<bool> changed)
    {
        if (!e.TryGetCurrentPattern(InvokePattern.Pattern, out var raw)) return Outcome.NotSupported;
        ((InvokePattern)raw).Invoke();
        return Wait(changed, 2000) ? Outcome.Confirmed : Outcome.SentUnconfirmed;
    }

    static bool Wait(Func<bool> done, int ms = 800)
    {
        long end = Environment.TickCount64 + ms;
        while (Environment.TickCount64 < end)
        {
            try { if (done()) return true; }
            catch (Exception e) when (e is ElementNotAvailableException or COMException or InvalidOperationException) { return false; }
            Thread.Sleep(30);
        }
        return false;
    }
}
