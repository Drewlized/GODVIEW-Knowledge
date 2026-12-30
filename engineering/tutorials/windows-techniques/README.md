# Windows techniques that are easy to miss

[All tutorials](../README.md) · [Interaction goal](../../goal-map/interaction.md) · [App controls](../app-controls/README.md)

> **Status: proposed. The code for techniques 1 to 4 ran on Windows 11 build 26300. Techniques 5 to 11 are descriptions.** Written and reviewed 30 December 2026. Compared with [Godview 67e0a9f](https://github.com/Drewlized/Godview/tree/67e0a9f). The code is an example and is not part of the application. Items marked **[Unsourced]** have no source, so test them before relying on them.

These are separate, small improvements. Each has the problem it solves, how to do it and where to put it. [WindowFacts.cs](WindowFacts.cs) contains the first four.

## 1. Find out why a window ignores you

**Problem.** GODVIEW clicks and nothing happens.

**Why.** A program can send input only to programs [at the same or a lower privilege level](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-sendinput). If an app runs as administrator, Windows drops the click. The return value and error code do not say so.

**GODVIEW today.** [Desktop.cs](https://github.com/Drewlized/Godview/blob/main/src/Desktop.cs) already refuses these windows. Hidden, frozen and disabled windows share one message, "Choose an available app window first." Administrator apps and apps Windows would not let it inspect share another.

**Do this.** Call `WindowFacts.WhyBlocked(window)` when that check fails, to give the exact reason. For `HigherPrivilege`, say "That app is running as administrator, so I can't control it. You can do this step, or reopen it normally." The same applies to the Windows permission prompt.

`CannotInspect` means Windows would not say, so treat it as blocked too. `Disabled` usually means the app's own dialog is waiting for an answer.

A `uiAccess` build can reach more windows. Microsoft [lists the conditions](https://learn.microsoft.com/en-us/windows/win32/winauto/uiauto-securityoverview): the program is signed, is installed in a protected folder, and is started by a user with administrator rights. That is a security decision for the owner, not a quick fix. Do not run all of GODVIEW as administrator to get around this.

## 2. Skip windows that are open but invisible

**Problem.** GODVIEW lists or picks a window the user cannot see.

**Why.** Windows can [cloak a window](https://learn.microsoft.com/en-us/windows/win32/api/dwmapi/ne-dwmapi-dwmwindowattribute). It still counts as visible to `IsWindowVisible`. Suspended Store apps and windows on another virtual desktop are common cases. **[Unsourced]**

**GODVIEW today.** `Candidate` in [Desktop.cs](https://github.com/Drewlized/Godview/blob/main/src/Desktop.cs) already skips cloaked windows.

**Do this.** When the app the user named has only cloaked windows, say it may be on another desktop, not that it is closed. `WhyBlocked` returns `Cloaked` for this. Microsoft says [only the user should switch desktops](https://learn.microsoft.com/en-us/windows/win32/api/shobjidl_core/nn-shobjidl_core-ivirtualdesktopmanager).

## 3. Use the edge the user sees

**Problem.** Highlights and side-by-side windows are a few pixels off.

**Why.** `GetWindowRect` [includes an invisible border used for resizing](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getwindowrect). On the test window it was 7 pixels on the left, right and bottom.

**GODVIEW today.** `Bounds` in [Desktop.cs](https://github.com/Drewlized/Godview/blob/main/src/Desktop.cs) uses `GetWindowRect`.

**Do this.** Use `WindowFacts.VisibleFrame` for drawing and comparing. Microsoft notes that this value is not adjusted for display scaling, so the program must be aware of scaling, as GODVIEW is. When moving a window, add the difference between the two rectangles.

## 4. Stay quiet at the right time

**Problem.** GODVIEW speaks or pops up during a game or presentation.

**Do this.** Check `WindowFacts.ShouldStayQuiet()` before anything the user did not ask for. It uses [the state Windows provides](https://learn.microsoft.com/en-us/windows/win32/api/shellapi/ne-shellapi-query_user_notification_state) for full-screen apps, full-screen games and presentation mode. Still answer when spoken to.

## 5. Bring a window forward without tricks

**Problem.** `SetForegroundWindow` sometimes only flashes the taskbar.

**Why.** Windows [limits which programs may take focus](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setforegroundwindow). One allowed case is the program that received the last input. A voice command is probably not input in this sense, so a voice request may fail where a button press works. **[Unsourced]**

**Do this.**

1. Use a UI Automation pattern when possible. Many do not need the window in front.
2. Restore the window if it is minimized, call `SetForegroundWindow`, then check `GetForegroundWindow`. GODVIEW's `Focus` already does this.
3. If it did not work, try `SetFocus()` on the window's automation element. **[Unsourced]**
4. If that fails, tell the user which window to click. Do not type.

## 6. Wait for events, not for time

**Problem.** Fixed delays are too long on a fast PC and too short on a slow one.

**Do this.** Listen with [`SetWinEventHook`](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setwineventhook) for the [events that matter](https://learn.microsoft.com/en-us/windows/win32/winauto/event-constants): `EVENT_SYSTEM_FOREGROUND` (0x0003) when another window comes forward, and `EVENT_OBJECT_NAMECHANGE` (0x800C) when a title or label changes. The thread that sets the hook needs a message loop. Keep a reference to the callback so .NET does not remove it.

Name changes are very frequent. Filter by process and window at once. Always keep a time limit, because some apps send no events.

## 7. Notice when the user takes over

**Problem.** GODVIEW and the user use the mouse at the same moment.

**GODVIEW today.** [Presence.cs](https://github.com/Drewlized/Godview/blob/main/src/Presence.cs) already stops when new input appears, using [`GetLastInputInfo`](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getlastinputinfo).

**Keep it that way.** That function gives only the time of the last input, not who caused it. A low-level input hook could tell them apart, but it would see every key the user presses. GODVIEW avoids input hooks on purpose, so do not add one. Do check that no key is held down before sending keys, since Microsoft notes that held keys interfere.

## 8. Borrow the clipboard politely

**Problem.** Pasting long text replaces what the user copied.

**Do this.**

1. Save the clipboard content.
2. Set the new text and read [`GetClipboardSequenceNumber`](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getclipboardsequencenumber).
3. Paste, then wait until the text appears in the field.
4. Restore the old content only if the number is unchanged. If it changed, the user copied something new, so leave it.

Some content, such as large pictures or cut files, does not survive saving. In that case type instead. **[Unsourced]** To keep the text out of clipboard history, add the [`ExcludeClipboardContentFromMonitorProcessing` format](https://learn.microsoft.com/en-us/windows/win32/dataxchg/clipboard-formats).

## 9. Find which program holds a file

**Problem.** "The file is open in another program" does not say which.

**Do this.** The [Restart Manager](https://learn.microsoft.com/en-us/windows/win32/api/restartmanager/nf-restartmanager-rmgetlist) answers this. Start a session, register the file, call `RmGetList`, then end the session. It only reports. Do not call [`RmShutdown`](https://learn.microsoft.com/en-us/windows/win32/api/restartmanager/nf-restartmanager-rmshutdown), which closes programs. If PowerToys is installed, `PowerToys.FileLocksmith.CLI.exe --json <file>` [gives the same answer](https://learn.microsoft.com/windows/powertoys/file-locksmith).

## 10. Keep GODVIEW out of its own pictures

**Problem.** GODVIEW reads its own labels and glow as part of the screen.

**GODVIEW today.** The glow, marks and labels already do this, in `ListeningGlow.cs`, `OrbitMarks.cs` and `LabelSurface.cs`.

**Do this.** Check every other GODVIEW window that can be on screen during a capture. The setting is `WDA_EXCLUDEFROMCAPTURE` with [`SetWindowDisplayAffinity`](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setwindowdisplayaffinity). The user still sees them and captures do not. It also hides the overlay from recordings, so offer a switch for people making videos.

## 11. Use Windows shortcuts as a second route

From [Microsoft's list](https://support.microsoft.com/help/12445). They work from any app.

| Request | Keys |
|---|---|
| Sound output list | Windows+Ctrl+V |
| Quick settings | Windows+A |
| Notifications | Windows+N |
| Clipboard history, off until the user turns it on | Windows+V |
| Snip part of the screen | Windows+Shift+S |
| Record part of the screen | Windows+Shift+R |
| Snap layouts | Windows+Z |
| Move window to the other monitor | Windows+Shift+Left or Right |
| Second screen mode | Windows+P |
| New, close, switch desktop | Windows+Ctrl+D, F4, Left or Right |
| Reset the graphics driver | Windows+Ctrl+Shift+B |

Windows+L locks the PC. A program cannot send it as keys and must call [`LockWorkStation`](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-lockworkstation). **[Unsourced]** Ask before locking, closing a desktop or resetting the graphics driver.

## Suggested order

Start with 1 and 5. They explain "I clicked and nothing happened", which the backlog lists first as P0-01. Then do 6, because it can shorten the wait after many actions.

## What was checked

| Part of `WindowFacts.cs` | Result on Windows 11 build 26300 |
|---|---|
| `WhyBlocked` | Right for open, hidden, cloaked, disabled, frozen and closed test windows on a private desktop. The frozen one was reported after about 5 seconds |
| `Integrity` | Medium for the test program. High and system levels were read from other processes. About 105 of 330 processes would not answer |
| `VisibleFrame` | 10 of 17 open windows were narrower than `GetWindowRect` said |
| `ShouldStayQuiet` | Returned false during normal use. Full-screen, game and presentation states were not tried |

**Not run:** `WhyBlocked` on a real administrator window or on a window on another virtual desktop, and techniques 5 to 11.

**Corrected in review.** `WhyBlocked` reported nothing wrong for a disabled window, and for programs Windows would not let it inspect. `IsHungAppWindow`, which `WhyBlocked` uses, is documented by Microsoft as not intended for general use.

## Acceptance check

Open Notepad as administrator, a window on a second desktop and a frozen test app. GODVIEW must give the right reason for each, without sending any input.
