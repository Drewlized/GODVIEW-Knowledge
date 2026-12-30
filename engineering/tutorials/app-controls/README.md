# How apps expose their buttons, and how to use them

[All tutorials](../README.md) · [Interaction goal](../../goal-map/interaction.md) · [Websites](../websites/README.md) · [Icons and logos](../icons-logos/README.md)

> **Status: proposed. The code ran against a WPF test window and Chrome on Windows 11 build 26300.** Written and reviewed 30 December 2026. Compared with [Godview 67e0a9f](https://github.com/Drewlized/Godview/tree/67e0a9f). The code is an example and is not part of the application. Items marked **[Unsourced]** have no source, so test them before relying on them.

## The idea

Windows apps describe their controls to screen readers through UI Automation. Each control has a name, a type, a position and *patterns*, which are the actions it accepts. Using a pattern is more reliable than clicking a position, because it names the control and lets GODVIEW read the result.

GODVIEW already uses UI Automation in [Desktop.cs](https://github.com/Drewlized/Godview/blob/main/src/Desktop.cs). It already fetches properties in one request, presses a switch once and confirms it with [ControlTransition.cs](https://github.com/Drewlized/Godview/blob/main/src/ControlTransition.cs), moves sliders with [FineControl.cs](https://github.com/Drewlized/Godview/blob/main/src/FineControl.cs), and numbers candidates with `NumberBoard.cs`. Those paths also check focus, cover and user takeover, which the example here does not. Keep them, and use this guide for the parts they lack: setting a switch to a requested state, `Expand`, and waiting for a page that is still loading.

This guide adds what to expect from each kind of app, which pattern to use, and what to do when an app exposes nothing. [ControlActions.cs](ControlActions.cs) is a worked example.

## Use the pattern that matches the request

| Control | Pattern | How to act | How to confirm |
|---|---|---|---|
| Button, link, menu item | Invoke | `Press` | Something visible changed. A button has no state to read |
| Switch, check box | Toggle | `SetToggle` | Toggle state |
| Radio button, tab, list item | SelectionItem | `Select` | `IsSelected` |
| Slider | RangeValue | `SetSlider` | Value, within one step |
| Text box | Value | `SetText` | Value matches the text |
| Menu, drop-down, tree branch | ExpandCollapse | `Expand` | Expanded state |
| Long list or page | Scroll, ScrollItem | Scroll the item into view | `IsOffscreen` is false |
| Document | Text | Read text and selection | Not applicable |

Microsoft's [pattern list](https://learn.microsoft.com/en-us/windows/win32/winauto/uiauto-controlpatternsoverview) has the full set. Patterns can appear and disappear. A text box supports Scroll only when its text overflows, so ask each time.

```csharp
var items = ControlActions.ReadWindow(hwnd, token);
var (found, item) = ControlActions.Find(items, "Dark mode", "Button", "CheckBox");
string reply = found switch
{
    ControlActions.Outcome.Ambiguous => "I see more than one. Which one do you mean?",
    ControlActions.Outcome.Confirmed when ControlActions.SetToggle(item!.Element, true) == ControlActions.Outcome.Confirmed => "It's on.",
    ControlActions.Outcome.Confirmed => "I tried, but I can't confirm it changed.",
    _ => "I can't find that here."
};
```

## What to expect from each kind of app

| App is built with | Examples | What GODVIEW sees | What to do |
|---|---|---|---|
| WPF, WinUI, Windows Forms | Settings, Calculator, many utilities | Usually complete names and patterns **[Unsourced]** | Use patterns |
| Chromium browsers | Chrome, Edge, Brave | Full page tree. Direct UI Automation support is [on by default since Chrome 138](https://developer.chrome.com/blog/windows-uia-support-update) | Read again if the first read is thin |
| Electron | Discord, Slack, VS Code | The same engine. The tree [turns on when assistive software is detected](https://www.electronjs.org/docs/latest/tutorial/accessibility) | Same. If it stays empty, use OCR |
| Java Swing | Older business tools, some IDEs | Often one blank area until Java Access Bridge is on | Ask the user before running [`jabswitch -enable`](https://docs.oracle.com/en/java/javase/21/docs/specs/man/jabswitch.html), then restart the app. Reading it needs the Java Access Bridge API **[Unsourced]** |
| Qt | VLC, OBS | Varies. Custom-drawn parts are often unnamed **[Unsourced]** | Try patterns, then keyboard shortcuts, then OCR |
| Games, 3D views, canvases | Games, Blender viewport | One element with nothing inside **[Unsourced]** | Use vision. Do not send input to online games. Anti-cheat can treat it as cheating **[Unsourced]** |
| Remote desktops, virtual machines | Remote Desktop, VirtualBox | A picture of another computer **[Unsourced]** | OCR and keyboard |

### Why the first read of a browser can be empty

Chromium [keeps accessibility off until something asks for it](https://chromium.googlesource.com/chromium/src/+/HEAD/docs/accessibility/overview.md), because building the tree costs time. The first read can return only the toolbar. `ReadWindow` handles this by reading again until two reads agree or 1.5 seconds pass. In this review Chrome gave the full page on every call without the flag, including the first call after its window appeared, so the thin first read was not reproduced.

For test windows, the `--force-renderer-accessibility` flag turns it on from the start. [FieldTrial.cs](https://github.com/Drewlized/Godview/blob/main/src/FieldTrial.cs) already does this. A test that passes only with the flag does not prove that the user's own browser works.

## When there is no usable control

Go down this list and stop at the first that works:

1. **Pattern** on the exact control.
2. **Pattern on a parent.** The text inside a button is often a separate element. Walk up two or three levels to the button.
3. **MSAA default action.** [AccessibleButton.cs](https://github.com/Drewlized/Godview/blob/main/src/AccessibleButton.cs) does this for older apps.
4. **The app's own keyboard shortcut,** when the app is in front.
5. **OCR or icon match, then a click,** after checking that the point still belongs to the same window and nothing covers it.
6. **Ask.** Number the candidates on screen. Windows voice access does the same when [a name matches several items](https://support.microsoft.com/en-US/Accessibility/windows/voice-access/use-voice-to-interact-with-items-on-the-screen).

## Make reading fast

- **Fetch properties in one request.** Each uncached property is a separate call to another program. `ReadOnce` uses a [cache request](https://learn.microsoft.com/en-us/windows/win32/winauto/uiauto-cachingforclients). Cached values are a snapshot, so read live values just before acting.
- **Search the smallest area.** Start at the window or page, not the desktop.
- **Stay off the interface thread.** Microsoft says to make calls from [a separate thread that owns no windows](https://learn.microsoft.com/en-us/windows/win32/winauto/uiauto-threading), or the app can become slow or stop responding. In C#, use a thread in the multithreaded apartment. Pool threads already are.
- **Expect elements to vanish.** Catch `ElementNotAvailableException` and search again. Do not reuse an old element after the page changes.
- **Offscreen is not missing.** Lists may create items only when they scroll into view. If an item is not found, scroll and search again before saying it is not there.

## What was checked

Run on a private desktop, so nothing appeared on the user's screen:

| Target | Result |
|---|---|
| WPF test window | Switch on twice stays on, three-state box, slider, text, tab, expand, one press per call, wrong pattern refused, password box left out, duplicate name asks. All passed |
| Chrome with a local page and a new profile | 30 of 30 page buttons read in under 0.6 seconds. Check box twice, text field and slider passed |

**Not run:** WinUI, Windows Forms, Electron, Java, Qt, games and remote desktops. The table above about those apps is guidance only.

**Corrected in review.** `Find` said "ambiguous" for one button when its label repeats inside it. `SetToggle` said "confirmed" for a switch that turned itself back off. Both are fixed.

## Acceptance check

For one app of each kind above, turn a setting on twice in a row. The second request must leave it on. Then ask for a name that appears twice. GODVIEW must ask, not guess.
