using FFXIVClientStructs.FFXIV.Client.System.Input;
using static FFXIVClientStructs.FFXIV.Client.System.Input.MouseButtonFlags;

namespace FFXIVCameraToggle;

internal sealed class CameraButton
{
    private bool physicalDown;
    private bool suppressUntilUp;
    public bool Latched { get; private set; }

    public void Apply(ref CursorInputData mouse, bool enabled)
    {
        bool down = (mouse.MouseButtonHeldFlags & RBUTTON) != 0;
        bool pressed = (mouse.MouseButtonPressedFlags & RBUTTON) != 0;
        bool wasLatched = Latched;

        if (!enabled)
        {
            Latched = false;
            suppressUntilUp = false;
        }
        else if (pressed && !physicalDown)
        {
            Latched = !Latched;
            suppressUntilUp = !Latched;
        }

        physicalDown = down;
        if (Latched)
        {
            mouse.MouseButtonHeldFlags |= RBUTTON;
            mouse.MouseButtonReleasedFlags &= ~RBUTTON;
            if (wasLatched)
                mouse.MouseButtonPressedFlags &= ~RBUTTON;
        }
        else if (wasLatched || suppressUntilUp)
        {
            // The second press ends the drag. Consume its matching physical release.
            mouse.MouseButtonHeldFlags &= ~RBUTTON;
            mouse.MouseButtonPressedFlags &= ~RBUTTON;
            mouse.MouseButtonHeldThrottledFlags &= ~RBUTTON;
            mouse.MouseButtonReleasedFlags &= ~RBUTTON;
            if (wasLatched)
                mouse.MouseButtonReleasedFlags |= RBUTTON;
            suppressUntilUp = down;
        }
    }

    public void Reset()
    {
        Latched = false;
        physicalDown = false;
        suppressUntilUp = false;
    }
}
