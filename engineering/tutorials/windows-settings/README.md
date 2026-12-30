# Windows settings: from a spoken request to a confirmed change

[All tutorials](../README.md) · [Windows goal](../../goal-map/windows.md) · [Fixing common problems](../windows-problems/README.md)

> **Status: proposed. The page lookup and the read-only checks ran on Windows 11 build 26300. Nothing that changes a setting was run.** Written and reviewed 30 December 2026. Compared with [Godview 67e0a9f](https://github.com/Drewlized/Godview/tree/67e0a9f). The code is an example and is not part of the application. Items marked **[Unsourced]** have no source, so test them before relying on them.

## What this adds

GODVIEW opens the Settings home and 10 of its pages from fixed phrases in [Actions.cs](https://github.com/Drewlized/Godview/blob/main/src/Actions.cs), and changes only volume and mute directly. This guide adds:

- [settings.tsv](settings.tsv): 97 Settings pages with 303 phrases people use for them. Every address is on [Microsoft's list](https://learn.microsoft.com/en-us/windows/apps/develop/launch/launch-settings), dated 2 November 2026.
- [SettingsCatalog.cs](SettingsCatalog.cs): picks a page for a request, or returns nothing when it is unsure.
- [SystemControls.cs](SystemControls.cs): changes Wi-Fi, Bluetooth, brightness and media playback without clicking.

**What GODVIEW already does.** Do not rebuild these: the `Volume` class reads and sets volume and mute, [FineControl.cs](https://github.com/Drewlized/Godview/blob/main/src/FineControl.cs) moves a visible slider and reads it back, [ControlTransition.cs](https://github.com/Drewlized/Godview/blob/main/src/ControlTransition.cs) presses a switch once and confirms the change, and [UpdateCheck.cs](https://github.com/Drewlized/Godview/blob/main/src/UpdateCheck.cs) presses Check for updates. GODVIEW has no direct Wi-Fi, Bluetooth, brightness or media session control.

**One address to tidy up:** `Actions.cs` opens `ms-settings:network`. That address is not on Microsoft's current list. The listed one is `ms-settings:network-status`. The old address was not tested and may still work.

## Choose the most direct route

| Request | Best route | Confirm by |
|---|---|---|
| Volume, mute | Existing `Volume` class | Read the level again |
| Play, pause, "what's playing" | `SystemControls.SetPlaying`, `NowPlaying` | Read the playback status |
| Wi-Fi or Bluetooth on or off | Ask first, then `SystemControls.SetRadio` | Read the radio state |
| Laptop screen brightness | `SetLaptopBrightness` | Read the brightness |
| External monitor brightness | `SetExternalBrightness`, only if the monitor reports support | Read the brightness |
| Change speakers or microphone | Open `ms-settings:sound` and select the device through UI Automation | Read the default device |
| Any other switch or slider | Open the page and use [ControlActions](../app-controls/README.md) | Read the switch or slider |
| A page GODVIEW should only show | Open the page | The Settings window shows that page title |

Direct routes work without moving the pointer or taking the keyboard from the user.

## Steps

1. Copy `settings.tsv` to the output folder, next to `catalog.tsv`. Load it once with `SettingsCatalog.Load`.
2. Call `Find` only after GODVIEW knows the user wants to open or change a Windows setting. "What is dark mode?" is a question and "dark mode on YouTube" is about a website, but both contain a catalog phrase.
3. If `Find` returns null, ask which setting they mean. It also returns null when one request names two pages, such as "wifi and bluetooth".
4. Check the Needs column. A PC without a battery has no battery page. Microsoft notes that pages vary by Windows version and edition.
5. Open the page only from the catalog. Do not pass text from a model, web page or document to the shell.
6. Make the change, read it back, and report the value Windows returned.

```csharp
var pages = SettingsCatalog.Load(Path.Combine(AppContext.BaseDirectory, "settings.tsv"));
var page = SettingsCatalog.Find(pages, "make my screen resolution higher");
if (page != null) SystemControls.OpenSettings(page);          // ms-settings:display

// Only after the user says yes:
string result = await SystemControls.SetRadio(RadioKind.Bluetooth, on: true);   // "Bluetooth is On."
```

## Change a switch on a Settings page

There is no single documented API for every setting. Open the page, then use the switch the page shows:

1. Open the page and wait for the Settings window. [WindowActions.cs](https://github.com/Drewlized/Godview/blob/main/src/WindowActions.cs) already has `IsSettings` to recognize it.
2. Read it with `ControlActions.ReadWindow`. Settings loads its content after the window appears, so one early read is not enough. **[Unsourced]**
3. Find the switch by name with `Find`. If two match, ask. Names follow the Windows display language. **[Unsourced]**
4. Call `SetToggle(element, on: true)`. It reads the state first, so "turn on" never turns something off.
5. For a slider, call `SetSlider`.

## Limits to tell the user about

- **Default audio device.** Microsoft describes how [users change it](https://learn.microsoft.com/en-us/windows-hardware/drivers/audio/default-audio-endpoint-selection), and no documented API for apps turned up. Many tools use an interface called `IPolicyConfig`, as in [this Microsoft Q&A answer](https://learn.microsoft.com/en-us/answers/questions/226483/set-active-audio-endpoint). It could change without notice, so prefer the Settings page.
- **Dark mode.** [Reading it](https://learn.microsoft.com/en-us/windows/apps/desktop/modernize/ui/apply-windows-themes) is documented and is in `AppsUseDarkMode`. To change it, use the Colors page. Writing `AppsUseLightTheme` in the registry is a common shortcut, but some open windows may not update. **[Unsourced]**
- **Do Not Disturb.** Use the Notifications page. No documented way for an app to switch it was found.
- **External monitors.** Microsoft [warns](https://learn.microsoft.com/en-us/windows/win32/api/highlevelmonitorconfigurationapi/nf-highlevelmonitorconfigurationapi-setmonitorbrightness) that many monitors implement the standard only partly. Each call takes about 50 milliseconds, so do not call it repeatedly while a slider moves.
- **Radios.** Turning off Wi-Fi or Bluetooth can cut off the user's keyboard, headset or internet, so always ask first. `SetRadio` needs permission from Windows, which [may show a prompt the first time](https://learn.microsoft.com/en-us/uwp/api/windows.devices.radios.radio.requestaccessasync). The list of radios [can be empty](https://learn.microsoft.com/en-us/uwp/api/windows.devices.radios.radio.getradiosasync) when the program does not match the PC's processor type.
- **Advanced display.** Microsoft notes that on Windows 11 this address opens the Display page. The user or GODVIEW then has to choose Advanced display.
- **Media control.** Microsoft lists a `globalMediaControl` capability for [this API](https://learn.microsoft.com/en-us/uwp/api/windows.media.control.globalsystemmediatransportcontrolssessionmanager). An unpackaged test program could read the current session without it. Pausing and playing were not tried. `GetCurrentSession` is the session Windows prefers, which may not be the one the user means, so name the app before pausing.

## What was checked

Run on Windows 11 build 26300 with .NET SDK 10.0.405:

| Part | Result |
|---|---|
| Addresses | All 97 are on Microsoft's list. No address or phrase appears twice |
| `SettingsCatalog` | Every phrase finds its own page. 45 more requests picked the right page or correctly picked none |
| Dark mode | `AppsUseDarkMode` agreed with the Windows setting |
| Media session | A session and its status were read. Nothing was paused or played |
| Radios | One Wi-Fi and one Bluetooth radio were listed. Their state was not changed and access was not requested |
| Laptop brightness | Windows reported one panel that can be read and one that accepts changes. Brightness was not changed |
| External brightness | None of three monitors reported brightness support, so this route is unproven |

**Not run:** `OpenSettings`, `SetRadio`, `SetLaptopBrightness`, `SetExternalBrightness` and `SetPlaying`. No Settings page was opened, so the titles in the table come from Microsoft's list and general knowledge. `SystemControls.cs` needs the `System.Management` package.

**Corrected in review.** The first version sent "open file location" to location privacy, "text my family" to accounts and "open the start menu" to a Settings page. Single everyday words like these were replaced with phrases such as "location settings". "Wi fi", as speech recognition writes it, is now understood.

## Acceptance check

On a test PC, with the owner's agreement, switch Bluetooth off and on, set brightness to 40%, and pause a video in Chrome while typing in Notepad. Each reply must match what Windows shows, and Notepad must keep the keyboard.
