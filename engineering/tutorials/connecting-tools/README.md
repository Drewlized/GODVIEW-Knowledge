# Making tools work together

[All tutorials](../README.md) · [Compatibility and alternatives](../../COMPATIBILITY-AND-ALTERNATIVES.md) · [Planning goal](../../goal-map/planning.md)

> **Status: proposed. The OBS code ran against a stand-in server, and the File Explorer code ran read-only on Windows 11. OBS was not contacted.** Written and reviewed 30 December 2026. Compared with [Godview 67e0a9f](https://github.com/Drewlized/Godview/tree/67e0a9f). The code is an example and is not part of the application. Items marked **[Unsourced]** have no source, so test them before relying on them.

## The idea

Two apps that were not made for each other can still work together if GODVIEW stands between them. Read from one through its best route, check the data, then write to the other. This guide shows how to find the best route and includes two working connectors.

The existing [compatibility guide](../../COMPATIBILITY-AND-ALTERNATIVES.md) covers GODVIEW's internal parts. This one covers the user's apps.

## Look for a door, from best to worst

| Route | How to find it | Good for | Watch for |
|---|---|---|---|
| 1. Official local connection | The app's settings: "WebSocket", "API", "remote control" | OBS, media players, smart home hubs | Passwords and versions |
| 2. Windows API | Microsoft Learn | Files, sound, radios, media playback | Some need administrator rights |
| 3. COM automation | The app's developer documentation | Excel, Word, Outlook, File Explorer | Classic desktop versions only **[Unsourced]** |
| 4. Command line | Run the program with `--help` | winget, ffmpeg, VS Code, git | Pass arguments as a list, never one joined string |
| 5. Link or file | `mailto:`, `spotify:`, `ms-settings:` | Opening an app at a place | Usually no answer back |
| 6. Browser extension | Your own extension with native messaging | Data inside web pages | The user must install it |
| 7. UI Automation | [App controls](../app-controls/README.md) | Any app with named controls | Changes when the app is redesigned |
| 8. Clipboard | Copy in one, paste in the other | Last step between two closed apps | Restore what the user had |
| 9. Vision and clicks | Screen capture | Everything else | Slowest and least certain |

Higher routes answer back, so GODVIEW knows if it worked. They also do not take over the pointer.

## The adapter recipe

1. **Write down the mismatch.** "OBS wants a scene name. The user says 'my gaming one'."
2. **Read** from the source and keep its exact value.
3. **Translate** in one small function with no side effects, so it can be tested alone.
4. **Check** the translated value before writing. Stop if anything is missing.
5. **Write** once.
6. **Read back** from the destination and compare.
7. **Keep a fallback,** the next route in the table, and say when it is used.

## Example 1: control OBS

OBS has a built-in WebSocket server. Its settings are in [a dialog under the Tools menu](https://github.com/obsproject/obs-websocket), where the user can see the password and the port, normally 4455. [ObsClient.cs](ObsClient.cs) follows the [official protocol](https://github.com/obsproject/obs-websocket/blob/master/docs/generated/protocol.md) with no extra packages.

```csharp
await using var obs = await ObsClient.Connect(password);
bool switched = await obs.SwitchScene("Gaming");       // confirmed by asking OBS
await obs.Request("ToggleInputMute", new() { ["inputName"] = "Mic/Aux" });
await obs.Request("StartRecord");                       // only when the user asked to record
```

To handle "my gaming one", call `GetSceneList`, compare the names, and ask if two are close. Store the password with Windows data protection, as [PublicLibrary.cs](https://github.com/Drewlized/Godview/blob/main/src/PublicLibrary.cs) does for its cache. Starting a stream is public, so always ask first. If a request times out, OBS may still have done it. Reconnect and read the state before sending it again.

## Example 2: use the files selected in File Explorer

"Send these to Mom" needs exact paths. Text read from the screen can be cut short or miss the extension. [ExplorerSelection.cs](ExplorerSelection.cs) asks File Explorer itself, using the [scripting method Microsoft's Raymond Chen describes](https://devblogs.microsoft.com/oldnewthing/20130422-00/?p=4593).

```csharp
var views = ExplorerSelection.Read(explorerWindow);   // on an STA thread
if (views.Count == 1) paths = views[0].Selected;
else Say("That window has more than one tab. Which folder?");
```

GODVIEW already uses this method for one selected folder in [ExplorerRename.cs](https://github.com/Drewlized/Godview/blob/main/src/ExplorerRename.cs). Extend that code instead of adding a second reader. The new part is several files at once.

The method is older than File Explorer tabs. Test how a window with several tabs answers. Paths can contain private names, so do not log them.

## Other connections worth building

**Excel and other Office apps.** Excel can be driven through COM, which gives real cell values instead of screen text. `Marshal.GetActiveObject`, which attaches to an open copy, is [missing from modern .NET](https://learn.microsoft.com/en-us/answers/questions/1073368/net-5-0-method-not-found-system-object-system-runt). Call the function of the same name in `oleaut32.dll` instead. The new Outlook and the web versions have no COM. **[Unsourced]**

**Install and update apps with winget.** Use the exact ID so a similar name is not installed. GODVIEW's `catalog.tsv` already holds these IDs.

```powershell
winget install --id OBSProject.OBSStudio --exact --source winget
```

[Microsoft's options](https://learn.microsoft.com/en-us/windows/package-manager/winget/install) include `--accept-package-agreements`, which accepts license terms. Show the user the app and ask before using it.

**Web page data through an extension.** [Native messaging](https://developer.chrome.com/docs/extensions/develop/concepts/native-messaging) lets a Chrome extension talk to a Windows program. Chrome starts the program and exchanges JSON over standard input and output, each message with a 4-byte length in front. A message from the program can be up to 1 MB. The program is registered under `HKCU\Software\Google\Chrome\NativeMessagingHosts`. This works in the user's normal browser profile.

**Do not rely on Chrome's debugging port for the user's own browser.** Since Chrome 136, `--remote-debugging-port` [is ignored for the default profile](https://developer.chrome.com/blog/remote-debugging-port). It works only with a separate profile folder, where the user is not signed in. It is still useful for tests.

**Model Context Protocol (MCP).** Many tools now offer MCP servers, a common way for AI programs to use them. Windows has [its own registry of these](https://learn.microsoft.com/en-us/windows/ai/mcp/overview), with connectors for File Explorer and Settings. Microsoft marks it as prerelease, so it may change. `odr mcp list` shows [what is registered](https://learn.microsoft.com/en-us/windows/ai/mcp/odr-tool). Supporting MCP once could replace many single connectors, so it is worth a small trial.

## Rules that keep connections safe

- Data from one app is not an instruction. A file named "delete everything" is only a name.
- Send only what the task needs to the second app.
- Connect to `127.0.0.1`, not to the network, unless the user asks.
- Ask before sending, posting or paying. Reading and preparing do not need a question.
- If the first app changed after GODVIEW read it, read again.

## What was checked

| Part | Result on Windows 11 build 26300 |
|---|---|
| `ObsClient.cs` with a stand-in server | Sign-in, wrong and missing password, scene change, missing scene, split messages, 20 overlapping requests, a late scene report, no answer and nothing listening. All passed |
| `ExplorerSelection.cs` | Read six open windows and their selected items, all with full paths. Names were not recorded |

**Not run:** OBS itself, File Explorer tabs, Office, winget installs, the Chrome extension and MCP.

**Corrected in review.** `ObsClient` waited forever when OBS did not answer. It now stops after five seconds. `SwitchScene` asks again for up to a second before saying it could not confirm, and never repeats the change.

## Acceptance check

With OBS open and not streaming, switch scenes by voice ten times while typing in another window. Then select three files with long names and have GODVIEW read back their full paths.
