using Dalamud.Game.ClientState.Keys;
using Dalamud.Game.Command;
using Dalamud.Hooking;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.System.Input;
using GameFramework = FFXIVClientStructs.FFXIV.Client.System.Framework.Framework;

namespace FFXIVCameraToggle;

public sealed unsafe class Plugin : IDalamudPlugin
{
    private const string Command = "/camtoggle";
    private readonly ICommandManager commands;
    private readonly IChatGui chat;
    private readonly IClientState client;
    private readonly IKeyState keys;
    private readonly Hook<MouseDevice.Delegates.Update> updateHook;
    private readonly CameraButton button = new();
    private volatile bool enabled = true;

    public Plugin(ICommandManager commands, IChatGui chat, IClientState client, IKeyState keys, IGameInteropProvider interop)
    {
        this.commands = commands;
        this.chat = chat;
        this.client = client;
        this.keys = keys;
        var manager = InputDeviceManager.Instance();
        if (manager == null || manager->MouseDevice == null || manager->MouseDevice->VirtualTable == null)
            throw new InvalidOperationException("The FFXIV mouse device is unavailable.");

        var update = (nint)manager->MouseDevice->VirtualTable->Update;
        updateHook = interop.HookFromAddress<MouseDevice.Delegates.Update>(update, OnMouseUpdate);
        if (!commands.AddHandler(Command, new CommandInfo(OnCommand)
            { HelpMessage = "Enable or disable the Right Shift camera shortcut. Use /camtoggle on or /camtoggle off." }))
        {
            updateHook.Dispose();
            throw new InvalidOperationException("The /camtoggle command is already registered.");
        }
        try
        {
            updateHook.Enable();
        }
        catch
        {
            commands.RemoveHandler(Command);
            updateHook.Dispose();
            throw;
        }
    }

    private void OnMouseUpdate(MouseDevice* device, float deltaTime)
    {
        // Apply the hold after the device polls the mouse, before the game consumes this frame.
        updateHook.Original(device, deltaTime);
        var mouse = device->GetData();
        var game = GameFramework.Instance();
        if (mouse == null || game == null)
        {
            button.Reset();
            return;
        }

        bool active = enabled && client.IsLoggedIn && !game->WindowInactive && mouse->IsGameWindowFocused;
        button.Apply(ref *mouse, active, keys[VirtualKey.RSHIFT]);
    }

    private void OnCommand(string command, string arguments)
    {
        switch (arguments.Trim().ToLowerInvariant())
        {
            case "": enabled = !enabled; break;
            case "on": enabled = true; break;
            case "off": enabled = false; break;
            default:
                chat.Print("Usage: /camtoggle [on|off]");
                return;
        }

        chat.Print(enabled
            ? "Camera shortcut on. Tap Right Shift to switch between camera and cursor."
            : "Camera shortcut off. Mouse controls are back to normal.");
    }

    public void Dispose()
    {
        commands.RemoveHandler(Command);
        enabled = false;
        updateHook.Dispose();
    }
}
