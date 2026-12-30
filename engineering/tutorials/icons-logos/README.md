# Recognizing icons and logos

[All tutorials](../README.md) · [Vision knowledge](../../../knowledge/VISION.md) · [App controls](../app-controls/README.md)

> **Status: proposed. The code ran on Windows 11 with that PC's own icons, using drawn crops and not screen captures.** Written and reviewed 30 December 2026. Compared with [Godview 67e0a9f](https://github.com/Drewlized/Godview/tree/67e0a9f). The code is an example and is not part of the application. Items marked **[Unsourced]** have no source, so test them before relying on them.

## The idea

"Click the gear" and "open that purple one" have no text to read. GODVIEW already compares shapes with a set of symbols in [Symbols.cs](https://github.com/Drewlized/Godview/blob/main/src/Symbols.cs). Two things are missing: colored app logos, and the reference pictures for them.

[Apps.cs](https://github.com/Drewlized/Godview/blob/main/src/Apps.cs) already lists installed apps from the same Windows folder, but without pictures. Reuse that list and its safety filter when adding icons.

The best references are already on the PC. Windows holds the exact icon of every installed app. [AppIcons.cs](AppIcons.cs) collects them, and [IconMatch.cs](IconMatch.cs) compares them with what is on screen.

## Ask for the name before looking at pixels

1. **Accessible name.** Taskbar buttons, toolbars and most web icons have one. It is exact and free.
2. **Tooltip.** Resting the pointer on an icon may show its name. This moves the pointer, so use it only when the user is not using the mouse.
3. **Owner.** For a window or its title bar icon, the running program identifies the app. [PointedApp.cs](https://github.com/Drewlized/Godview/blob/main/src/PointedApp.cs) covers pointed apps.
4. **Icon match** with this guide's code.
5. **Vision model** for anything else. Treat its answer as a guess.

When two sources disagree, say what each suggests or ask. Do not average them.

## Three kinds of icon

| Kind | Example | Method |
|---|---|---|
| Interface symbol, one color | Gear, bin, magnifier | Shape only. `Symbols.cs` does this |
| App icon | Spotify, Chrome | `IconMatch` against icons from this PC |
| Brand logo on a web page | A shop's logo | Read the link's name and address first. Then compare with the site's own icon |

## Match an app icon

```csharp
// Once, on a background STA thread. Refresh when apps are installed or removed.
var references = AppIcons.FromStartMenu();

// crop: a tight picture of one icon, from the screen capture
var match = AppIcons.Identify(crop, references);
if (match.Name != null) Say($"That looks like {match.Name}.");
else Say("I'm not sure which app that is.");
```

How it works:

1. Draw each reference on the background color found at the corners of the crop. An icon with transparent parts looks different on a dark taskbar and a white desktop.
2. Trim both to the part that differs from the background, so a loose crop still lines up.
3. Compare a 14 by 14 grid of colors.
4. Name the app only if it scores at least 0.90 and beats the second-best app by 0.10. Otherwise return nothing.

### Measured result

Test: 200 known brand icons and 40 unknown ones, drawn as flat logos and as rounded tiles. There were 2,880 crops at three sizes, on dark and light backgrounds, some shifted by a pixel, all with slight noise.

| | Known icons (2,400) | Unknown icons (480) |
|---|---|---|
| Named correctly | 2,314 (96.4%) | |
| Named wrongly | 0 | 0 |
| "Not sure" | 86 | 480 |

These are clean, drawn icons on plain backgrounds. Real screens add wallpapers, badges, hover effects and scaling, so expect lower numbers. The first version used a common image fingerprint. At settings strict enough to avoid most mistakes it named fewer than half of the known icons, so it was replaced.

### Result with real icons from a Windows PC

`AppIcons` returned pictures for 130 apps, including all 23 Store apps. Each icon was fetched again at 64 pixels, drawn at 36 on dark, light and blue backgrounds, and compared with the stored 24, 32 and 48 pixel sets.

| Per background, 130 icons | Result |
|---|---|
| Named correctly | 77 to 80 (about 60%) |
| Store apps named correctly | 22 or 23 of 23 |
| Named wrongly | 0 |
| "Not sure" | 50 to 53 |

34 of the 130 apps share an identical picture with another app, such as documents and tools with a default icon. They can never be told apart by looking, so "not sure" is right for them. When an app's own icon was removed from the references, 10 of 130 took the name of another app with the same picture. So a match means "it has this app's icon", not "it is this app".

### Cost

Collecting the references took about 5 seconds for 130 apps at three sizes. Comparing one crop took about 12 milliseconds. Do both away from the interface thread.

Each crop is compared with every reference. Keep the results for icons that have not changed. If you check many crops at once, store each prepared reference per background color, because preparing them is the slow part.

## Interface symbols people name

Code points from Microsoft's [Segoe Fluent Icons list](https://learn.microsoft.com/en-us/windows/apps/design/style/segoe-fluent-icons-font). The words people use are Claude's additions.

| People say | Official name | Code |
|---|---|---|
| Gear, cog, settings | Settings | E713 |
| Magnifying glass | Search | E721 |
| Three dots, more | More | E712 |
| Three lines, hamburger menu | GlobalNavButton | E700 |
| X, close | Cancel, ChromeClose | E711, E8BB |
| Bin, trash | Delete | E74D |
| Pencil | Edit | E70F |
| Floppy disk | Save | E74E |
| Plus | Add | E710 |
| Circle arrow | Refresh | E72C |
| House | Home | E80F |
| Star | FavoriteStar, FavoriteStarFill | E734, E735 |
| Pin | Pin | E718 |
| Paperclip | Attach | E723 |
| Paper plane | Send | E724 |
| Funnel | Filter | E71C |
| Padlock | Lock | E72E |
| Speaker, crossed speaker | Volume, Mute | E767, E74F |
| Microphone, camera | Microphone, Camera | E720, E722 |
| Arrow into a tray | Download | E896 |
| Person | Contact | E77B |
| Envelope | Mail | E715 |
| Box with an arrow | Share | E72D |

Windows 11 includes this font, so GODVIEW can draw these symbols itself as references. Windows 10 does not include it. Do not ship the font file.

**The same shape can mean different things.** X can close a window, clear a field or be the X logo. Three dots can belong to the page or to one video. Use the position and the nearest named control to decide. **[Unsourced]**

**A filled icon often means "on".** A solid heart or star usually means it is already liked or saved, so pressing it would undo that. Read the toggle state first. **[Unsourced]**

## Brand logos

[Simple Icons](https://github.com/simple-icons/simple-icons) has more than 3,400 brand symbols. They are single-color shapes, so they suit website logos more than full-color app icons. The collection is CC0, but [individual icons may have other terms](https://github.com/simple-icons/simple-icons/blob/develop/DISCLAIMER.md), and logos are trademarks. Using them to recognize a logo is different from displaying them in GODVIEW. Check the terms before shipping them.

For the site the user is on, its own icon is a better reference. Sites link it in the page with [`rel="icon"`](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Attributes/rel) or list it in their [app manifest](https://developer.mozilla.org/en-US/docs/Web/Progressive_web_apps/Manifest/Reference/icons).

**A matching logo does not prove a site is genuine.** Fake sites copy logos. Check the address before the user signs in or pays.

## What was checked

Both files ran on Windows 11 build 26300 with the results above. Flat, tiny and noisy crops named nothing. The drawn-logo test with 2,880 crops is the author's result and was not repeated. All 27 symbol codes match Microsoft's list.

**Not run:** crops from a real taskbar or desktop, other display scaling, badges and hover effects.

## Acceptance check

Hide the accessible names from the test. Capture 30 taskbar and desktop icons on the PC at 100% and 150% scaling. Count correct, wrong and "not sure". Accept it only with zero wrong names.
