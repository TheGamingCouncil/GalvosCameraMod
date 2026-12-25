# Galvo's Camera Mod from Chance

Tap **Right Shift** to steer in FINAL FANTASY XIV without holding the right mouse button. Tap it again to bring back the cursor. Right-click works normally in cursor mode.

For character turning, select **Standard Type** under **Character Configuration → Control Settings → General → Movement Settings**. The mod uses the game's usual right-drag controls.

## Install

1. Download the [latest ZIP](https://github.com/TheGamingCouncil/GalvosCameraMod/releases/latest/download/GalvosCameraMod.zip) and extract it to a permanent folder.
2. In Dalamud, open **Settings → Experimental → Dev Plugin Locations** and add the full path to `FFXIVCameraToggle.dll` from that folder. Save the settings.
3. Open `/xlplugins` and enable **Galvo's Camera Mod from Chance** under **Dev Plugins**.

The shortcut starts enabled. Use `/camtoggle off` to disable it or `/camtoggle on` to enable it again. Losing game focus or logging out resets camera mode.

## Compatibility

Windows, Dalamud API 15. The release passed simulated input checks. Live camera and cursor behavior still needs verification in FFXIV.

Square Enix [prohibits third-party tools](https://na.finalfantasyxiv.com/lodestone/topics/detail/36c4d699763603fadd2e61482b0c5d56cb2e4547).

## Build

With .NET 10 SDK and Dalamud API 15 development files installed, run `dotnet build -c Release`. The packaged plugin is in `bin/Release/FFXIVCameraToggle/latest.zip`.
