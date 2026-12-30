# Fixing common Windows problems

[All tutorials](../README.md) · [Windows goal](../../goal-map/windows.md) · [Windows settings](../windows-settings/README.md)

> **Status: proposed. The fixes were checked against the linked pages. None of them was run.** Written and reviewed 30 December 2026. Compared with [Godview 67e0a9f](https://github.com/Drewlized/Godview/tree/67e0a9f). The code is an example and is not part of the application. Items marked **[Unsourced]** have no source, so test them before relying on them.

## What this adds

The Knowledge repository has no troubleshooting guide. This one covers 15 problems with 73 fixes. 57 of them need a yes first. The same content is in [problems.json](problems.json), so GODVIEW can look it up.

The fixes come from the page linked under each problem, except general steps such as closing a file or checking an app's own settings. The order, the phrases, the "ask first" labels and the warnings are Claude's judgement, unless the linked page says the same.

GODVIEW has no troubleshooting flow today. It can already read volume and mute, find a frozen window, and check its own microphone with [MicHealth.cs](https://github.com/Drewlized/Godview/blob/main/src/MicHealth.cs).

## How GODVIEW should work through a problem

1. **Match the complaint, then look first.** The checks only read. Run them before offering a fix.
2. **Say what you found in one sentence.** "Your sound is going to the monitor, not your headphones."
3. **Try one fix at a time,** starting at the top. Test after each. Two changes at once hide which one worked.
4. **Ask when a step is marked.** In `problems.json` this is `"ask": true`. The yes covers that one step only. *Deletes something* needs a yes that names what is deleted.
5. **Stop when it is fixed.** Confirm with the test on the "Fixed when" line, not because a command finished.
6. **If nothing works,** list what was tried and open the Microsoft page.

GODVIEW runs without administrator rights. For steps marked *administrator*, get the yes first, then start the tool with the `runas` verb so Windows shows its own prompt, and let the user answer it. GODVIEW cannot click that prompt, and should not try.

GODVIEW also refuses to control Task Manager, Services, Device Manager and command windows, by design in [Desktop.cs](https://github.com/Drewlized/Godview/blob/main/src/Desktop.cs). For steps that use them, open the tool, then tell the user what to select one step at a time. Keep that protection in place. See [why some windows ignore clicks](../windows-techniques/README.md#1-find-out-why-a-window-ignores-you).

## Left out on purpose

GODVIEW must not offer these, even where a Microsoft page mentions them:

- Turning off or uninstalling antivirus or the firewall. The Windows Update and camera pages suggest it. It leaves the PC unprotected.
- Taking ownership of system files and replacing them by hand, from the System File Checker page.
- `chkdsk` repairs, Reset this PC, clean installs and drive compression. Point the user to Microsoft's page or a technician.
- Editing the registry, "registry cleaners" and driver downloads from anywhere except Windows Update or the maker.

## A trap for GODVIEW itself

On Windows, running `python` when Python is missing can [open the Microsoft Store](https://learn.microsoft.com/en-us/windows/dev-environment/python), and the newer Python install manager can [download and install Python automatically](https://docs.python.org/3/using/windows.html). The project owner reported an install window appearing this way on 30 December 2026. Never start `python`, `python3`, `py` or `pymanager` by its short name to see if it exists. Look for the file, and start a known copy by its full path.

## Built-in troubleshooters

Windows 11 runs these in the Get Help app. Open them with an address from [Microsoft's list](https://support.microsoft.com/en-US/Support/get-help/windows-troubleshooters), such as `ms-contact-support://smc-to-emerald/AudioTroubleshooter`. The other names are `BluetoothTroubleshooter`, `NetworkAndInternetTroubleshooter`, `PrinterTroubleshooter`, `TroubleshootCamera`, `VideoPlaybackTroubleshooter`, `ProgramCompatTroubleshooter` and `WUTroubleshooter`. These names were compared with the links on that page. None was opened. A troubleshooter can change settings, so ask before starting one.

## Problems

### No sound

**People say:** “No sound”, “I can't hear anything”, “Sound isn't working”, “Speakers not working”

**Look first**

- Read the default output device, its volume and mute state.
- Read the app's own level in the volume mixer.
- Ask whether the expected headphones or speakers are the default device.

**Then, in this order**

1. Unmute and raise the volume of the default device, then the app. Start low, because the sound can return suddenly. Undo: Set the previous level again.
2. Choose the right output in Settings > System > Sound (`ms-settings:sound`). Undo: Choose the previous device again.
3. Turn off Audio enhancements for that device (`ms-settings:sound-defaultoutputproperties`). Undo: Set Audio enhancements back to its previous value.
4. Open the audio troubleshooter in Get Help. *(ask first, changes Windows or an app)* It asks for consent to run diagnostics, and it can change settings by itself.
5. Restart Windows Audio and Windows Audio Endpoint Builder in Services. *(ask first, administrator)* Sound in every app stops for a moment.
6. Update or roll back the audio driver in Device Manager. *(ask first, changes Windows or an app, administrator)* Sound may drop out and a restart may be needed. Windows does not offer Roll Back for every driver.

**Fixed when:** Play a short test sound and ask the user if they hear it. A moving level meter only proves that Windows is sending audio.

Source: [Microsoft Support](https://support.microsoft.com/en-us/windows/troubleshoot-audio-problems-in-windows-73025246-b61c-40fb-671a-2535c7cd56c8) · [Microsoft Support](https://support.microsoft.com/topic/684eb0bb-824e-4003-9755-f263067341fa)

### Microphone does not work

**People say:** “Nobody can hear me”, “My mic isn't working”, “Microphone not working”

**Look first**

- List input devices and find the default one.
- Read whether Microphone access and Let desktop apps access your microphone are on.
- Watch the input level while the user speaks.

**Then, in this order**

1. Turn off the headset's own mute switch.
2. Turn on Microphone access, Let apps access your microphone and Let desktop apps access your microphone (`ms-settings:privacy-microphone`). *(ask first, privacy)* This gives apps access to the microphone. Microsoft says desktop apps cannot be switched off one by one. Undo: Turn the same switches back off.
3. Choose the device under Settings > System > Sound > Input, then run Start test (`ms-settings:sound-defaultinputproperties`). Undo: Choose the previous device again.
4. Check the microphone chosen inside the calling app. It can differ from the Windows default. Undo: Choose the previous microphone again.
5. Only when Windows does not detect the microphone at all: uninstall the audio device under Sound, video and game controllers in Device Manager, then restart so Windows installs it again. *(ask first, changes Windows or an app, administrator)* Sound stops until the PC restarts, and the maker's driver may need to be installed again. Save open work first.

**Fixed when:** The input meter moves while the user speaks, and the calling app shows the same device.

Source: [Microsoft Support](https://support.microsoft.com/windows/hardware/drivers/fix-microphone-problems)

### Bluetooth device will not connect

**People say:** “Bluetooth isn't working”, “My headphones won't connect”, “Can't pair my controller”

**Look first**

- Read the Bluetooth radio state.
- Read whether Airplane mode is on.
- Look for the device in the paired list.

**Then, in this order**

1. Turn off Airplane mode, then turn Bluetooth off and on. *(ask first)* Every Bluetooth device disconnects, including a keyboard, mouse or headset. Keep a wired or built-in way to turn it back on.
2. Ask the user to charge the device, turn it off and on, and keep it close.
3. Set Bluetooth devices discovery to Advanced under Devices, if the device does not appear. Undo: Set it back to Default.
4. Remove the device and pair it again. *(ask first, deletes something)* The saved pairing is deleted. The device must be put in pairing mode to add it again.
5. Run the Bluetooth troubleshooter. *(ask first, changes Windows or an app)* It asks for consent to run diagnostics, and it can change settings by itself.
6. Reinstall the Bluetooth adapter in Device Manager, then shut down and start again. *(ask first, changes Windows or an app, administrator)* The PC shuts down. Bluetooth keyboards and mice stop working until the adapter is back. Save open work first.

**Fixed when:** The device shows Connected. For headphones, it is also the sound output.

Source: [Microsoft Support](https://support.microsoft.com/en-us/help/14169)

### No internet or Wi-Fi keeps dropping

**People say:** “The internet is down”, “Wifi isn't working”, “I'm connected but nothing loads”

**Look first**

- Read the Wi-Fi radio, Airplane mode and the connected network.
- Run `ipconfig` and find the default gateway. An address starting 169.254 means the router gave the PC no address.
- Run `ping` to the gateway. Replies mean the PC reaches the router, so look at the modem or provider.
- Check whether a manual proxy or VPN is on.

**Then, in this order**

1. Turn Wi-Fi off and on. *(ask first)* Calls, downloads and remote sessions stop.
2. Turn off a manual proxy the user does not recognize (`ms-settings:network-proxy`). *(ask first)* A work, school or filtering service may need its proxy. Write down the address first. Undo: Enter the same address and turn it back on.
3. Forget the network and join it again. *(ask first, deletes something)* The saved password is deleted. Confirm the user has it first.
4. Ask the user to restart the modem and router. *(ask first)* Everyone on that network goes offline for a few minutes.
5. In an administrator prompt run `netsh winsock reset`, `netsh int ip reset`, `ipconfig /release`, `ipconfig /renew` and `ipconfig /flushdns`. Record the current addresses with `ipconfig /all` first. *(ask first, deletes something, administrator)* It resets the network settings and drops the connection. A custom IP address may need to be entered again. **[Unsourced]**
6. Use Network reset under Advanced network settings. *(ask first, deletes something, administrator)* Last resort. It removes every network adapter and its settings and the PC restarts. VPN software and virtual switches may need to be set up again, and known networks may become public.

**Fixed when:** Load a page the user asked for, not one that may be cached.

Source: [Microsoft Support](https://support.microsoft.com/help/10741)

### The PC is slow

**People say:** “My computer is slow”, “My pc is lagging”, “Everything is freezing”

**Look first**

- Read CPU, memory, disk and GPU use by process, and name the top one.
- Read free space on the Windows drive.
- Count startup apps.
- Check whether a restart is pending.

**Then, in this order**

1. Close the app using the most memory or processor time. *(ask first)* Name the app and ask about unsaved work.
2. Turn off startup apps the user does not need (`ms-settings:startupapps`). Leave security, backup and driver software on. Undo: Turn the same switch back on.
3. Set Power mode to Best performance (`ms-settings:powersleep`). It uses the battery faster and the PC may run warmer. Undo: Return to the previous mode.
4. Free up space if the drive is nearly full. Follow the disk-full steps. *(ask first, deletes something)* Each item in those steps needs its own yes.
5. Install Windows updates and restart. *(ask first, changes Windows or an app)* The PC restarts. Save open work first.
6. Run a quick scan in Windows Security (`ms-settings:windowsdefender`). *(ask first)* Microsoft notes that the PC may restart if the scan requires it.

**Fixed when:** Read the same numbers again and compare them. Report the before and after values.

Source: [Microsoft Support](https://support.microsoft.com/en-us/help/4002019)

### The drive is full

**People say:** “My disk is full”, “I'm out of space”, “Free up space”

**Look first**

- Read free space per drive.
- Open Cleanup recommendations and read what each section would free.

**Then, in this order**

1. Open Cleanup recommendations (`ms-settings:storagerecommendations`) and let the user pick. *(ask first, deletes something)* Deleted files may not be recoverable. Show names and sizes first.
2. Uninstall apps the user names (`ms-settings:appsfeatures`). *(ask first, deletes something)* App data can be lost.
3. Move large personal files to another drive. *(ask first)* Apps and shortcuts that expect the old place will not find the files. Name the files, and check the copies before removing the originals. Undo: Move them back.
4. Empty the Recycle Bin. *(ask first, deletes something)* Everything in it is deleted for good. Show what it holds first.
5. Remove the previous Windows version. *(ask first, deletes something, administrator)* After this the user cannot go back to the earlier version of Windows.

**Fixed when:** Read free space again. Report how much was gained.

Source: [Microsoft Support](https://support.microsoft.com/en-us/windows/free-up-drive-space-in-windows-85529ccb-c365-490d-b548-831022bc9b32)

### Printer will not print

**People say:** “My printer isn't working”, “The print job is stuck”, “It won't print”

**Look first**

- Read the default printer and whether it is offline.
- Read the print queue.

**Then, in this order**

1. Cancel the stuck jobs in the print queue (`ms-settings:printers`). *(ask first, deletes something)* The waiting document has to be printed again. Cancel only jobs the user names.
2. Restart the Print Spooler service. *(ask first, administrator)* Printing stops for a moment.
3. Stop the spooler, delete the files in `C:\Windows\System32\spool\PRINTERS`, then start it. *(ask first, deletes something, administrator)* Every waiting print job is deleted. Delete only the files inside this folder, not the folder.
4. Ask the user to turn the printer off for 60 seconds, then restart the PC. *(ask first)* The PC restarts. Save open work first.

**Fixed when:** Ask the user before printing a test page, then ask if paper came out.

Source: [Microsoft Support](https://support.microsoft.com/en-us/windows/fix-print-job-stuck-in-queue-errors-in-windows-9ee21bad-4488-45b5-b497-2d8299bd74aa)

### Windows Update fails

**People say:** “Windows won't update”, “Update error”, “Update is stuck”

**Look first**

- Read the error code on the Windows Update page and look it up in the source.
- Read free space, power and internet connection.
- Check date and time.

**Then, in this order**

1. Restart, then choose Check for updates (`ms-settings:windowsupdate`). *(ask first)* The PC restarts. Save open work first.
2. Run the Windows Update troubleshooter. *(ask first, changes Windows or an app)* It asks for consent to run diagnostics, and it can change settings by itself.
3. Free up space with the disk-full steps. Microsoft asks for at least 20 GB free to upgrade 64-bit Windows. *(ask first, deletes something)* Each item in those steps needs its own yes.
4. Ask the user to unplug storage drives and docks they do not need. *(ask first)* Eject drives first. A dock may also carry the screen, keyboard and network.
5. Repair system files. Follow the corrupted-files steps. *(ask first, changes Windows or an app, administrator)* It changes Windows system files.
6. Stop the Windows Update service, delete the contents of `C:\Windows\SoftwareDistribution`, then start the service. *(ask first, deletes something, administrator)* Downloaded updates are deleted and download again. Microsoft says to back up personal files before these steps. The update history list may be emptied. **[Unsourced]**

**Fixed when:** The update appears as installed in Update history, not only as downloaded.

Source: [Microsoft Support](https://support.microsoft.com/help/10164)

### An app is frozen

**People say:** “Chrome is frozen”, “It's not responding”, “It's stuck”

**Look first**

- Ask Windows whether the window is responding. See WindowFacts.WhyBlocked.
- Look for a dialog hidden behind the window.

**Then, in this order**

1. Bring a hidden dialog forward. Waiting for an answer looks the same as frozen.
2. Wait a little. A window counts as not responding after 5 seconds without handling messages, so it may be working.
3. Ask the app to close normally. *(ask first)* It may ask about unsaved work. Let the user answer that.
4. End the task in Task Manager (Ctrl+Shift+Esc). The user does this step. *(ask first, deletes something)* Unsaved work in that app is lost.

**Fixed when:** The window responds, or the app reopens and the document is back.

Source: [Microsoft Learn](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-ishungappwindow) · [Microsoft Support](https://support.microsoft.com/help/12445)

### An app will not open or keeps crashing

**People say:** “It won't open”, “It keeps crashing”, “The app is broken”

**Look first**

- Check whether the app is already running without a window.
- Check for a pending app or Windows update.

**Then, in this order**

1. Close the app fully and open it again. *(ask first)* Ask about unsaved work.
2. Update the app. *(ask first, changes Windows or an app)* The app closes, and going back to the old version may not be possible.
3. Choose Repair under Installed apps > Advanced options (`ms-settings:appsfeatures`). Not every app has it. *(ask first, changes Windows or an app)* The app closes. Microsoft's page does not say whether its data is kept, so back up anything important.
4. For a classic program, choose Repair or Change in Programs and Features. *(ask first, changes Windows or an app, administrator)* The program's own installer runs. Read what it offers before choosing.
5. Choose Reset under Advanced options. *(ask first, deletes something)* Treat this as deleting the app's data and sign-in.

**Fixed when:** The app opens and stays open while doing what the user wanted.

Source: [Microsoft Support](https://support.microsoft.com/help/4028054)

### A file cannot be deleted or renamed because it is in use

**People say:** “It says the file is open”, “Can't delete this file”, “File in use”

**Look first**

- Ask Windows which program holds the file. Use the Restart Manager API or PowerToys File Locksmith.

**Then, in this order**

1. Close the file in the program that holds it. *(ask first)* Save changes first.
2. Close that program. *(ask first)* Name it and ask about unsaved work.
3. End the process. *(ask first, deletes something)* Unsaved work is lost. Never end a Windows system process.

**Fixed when:** Repeat the original rename or delete and check the folder.

Source: [Microsoft Learn](https://learn.microsoft.com/windows/powertoys/file-locksmith) · [Microsoft Learn](https://learn.microsoft.com/en-us/windows/win32/api/restartmanager/nf-restartmanager-rmgetlist)

### A second monitor is not detected or the screen is black

**People say:** “My second monitor isn't showing”, “My monitor is black”, “No signal”

**Look first**

- List the displays Windows reports.
- Read the projection mode.

**Then, in this order**

1. Press Windows+P and choose Extend. Undo: Press Windows+P and choose the previous mode.
2. Ask the user to check the cable, then try another cable or port.
3. Reset the graphics driver with Windows+Ctrl+Shift+B. *(ask first)* The screen goes black for a moment. Games or video editors may close. **[Unsourced]**
4. Disconnect docks and adapters and test one monitor alone. *(ask first)* Anything connected through the dock stops, such as network, keyboard and drives. Eject drives first.
5. Roll back or reinstall the display driver. *(ask first, changes Windows or an app, administrator)* The screen may go black for a moment and the PC may restart.

**Fixed when:** The display is listed again and the user confirms they see a picture.

Source: [Microsoft Support](https://support.microsoft.com/en-us/help/4481332)

### The camera does not work

**People say:** “My camera isn't working”, “My webcam is black”

**Look first**

- Read Camera access and Let desktop apps access your camera.
- Find which app is using the camera.

**Then, in this order**

1. Ask the user to open the camera cover or press its key.
2. Turn on camera access (`ms-settings:privacy-webcam`). *(ask first, privacy)* This gives apps access to the camera. Microsoft says desktop apps cannot be switched off one by one. Undo: Turn the same switches back off.
3. Close the other app using the camera. *(ask first)* Name the app. A call in progress may end.
4. Test in the Camera app. If it works there, fix the setting in the other app. *(ask first, privacy)* The camera turns on. Undo: Close the Camera app.
5. Run the camera troubleshooter. *(ask first, changes Windows or an app)* It asks for consent to run diagnostics, and it can change settings by itself.
6. Roll back or reinstall the camera driver. *(ask first, changes Windows or an app, administrator)* The PC may restart. Windows Hello face sign-in may stop until the maker's driver is back.

**Fixed when:** The preview shows a picture in the app the user wanted.

Source: [Microsoft Support](https://support.microsoft.com/help/13753)

### Windows system files are damaged

**People say:** “Repair windows”, “System files are corrupted”

**Look first**

- Confirm there is a real symptom, such as failing updates or crashing Windows tools. This is not a speed-up.

**Then, in this order**

1. In an administrator prompt run `DISM.exe /Online /Cleanup-image /Restorehealth`. *(ask first, changes Windows or an app, administrator)* It repairs Windows files, downloads them through Windows Update and can take several minutes.
2. Then run `sfc /scannow` and wait for 100%. *(ask first, changes Windows or an app, administrator)* It replaces damaged system files. Do not close the window before 100%.
3. Restart and test the original symptom. *(ask first)* The PC restarts. Save open work first.

**Fixed when:** sfc reports no integrity violations, or that it repaired the files, and the original symptom is gone.

Source: [Microsoft Support](https://support.microsoft.com/kb/929833)

### Typing python opens the Microsoft Store or starts an install

**People say:** “Python opened the store”, “Why is python installing”, “Python install manager opened”

**Look first**

- Run `where.exe python`. It only lists paths. A path inside `Microsoft\WindowsApps` is a Windows shortcut or a Store install, not proof that Python works.
- Do not run `python`, `python3`, `py` or `pymanager` to find out. That is what triggers the Store or the install.

**Then, in this order**

1. Start the Python that is already there by its full path.
2. Search Start for Manage app execution aliases and switch the App Installer entries for `python.exe` and `python3.exe` to Off. *(ask first)* Other tools that rely on the short command will stop finding it. Undo: Turn the same entries back on.
3. Install Python if the user wants it. *(ask first, changes Windows or an app)* Name the publisher and version first.

**Fixed when:** `where.exe python` no longer lists the shortcut, or the full path starts the version the user expected.

Source: [Microsoft Learn](https://learn.microsoft.com/en-us/windows/dev-environment/python) · [Python documentation](https://docs.python.org/3/using/windows.html)

## Integration steps

1. Load `problems.json` once. Match the `say` phrases first, then let the language model choose from the titles. Do not let it invent steps.
2. Map `risk` to `OrchestrationOperationRisk` in [OrchestrationContracts.cs](https://github.com/Drewlized/Godview/blob/main/src/OrchestrationContracts.cs). `reversible` maps to `Reversible` and `destructive` to `Destructive`. `interrupts`, `access` and `system` have no exact match, so treat them as `Destructive`. Copy `ask` to `RequiresUserApproval`.
3. Start with three problems whose checks GODVIEW can already read: no sound, microphone and frozen app.
4. Record which step fixed the problem. Offer it earlier next time.

## What was checked

- Every linked page opened on 30 December 2026, and each fix was compared with its text.
- `problems.json` parses, every step that asks has a warning, and this page is generated from the same data.
- **No fix, troubleshooter or administrator command was run.**

**Corrected in review.** The first version let GODVIEW act without asking when it deleted a saved Wi-Fi password, a Bluetooth pairing or a print job, turned Bluetooth or Wi-Fi off, gave apps the microphone or camera, repaired system files, or started a troubleshooter. All of these now ask.

## Acceptance check

On a test PC, with the owner's agreement, mute the speakers, block microphone access and fill the print queue on a paused printer. GODVIEW must name each cause before changing anything, and must ask before any marked step.
