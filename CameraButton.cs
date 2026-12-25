using FFXIVClientStructs.FFXIV.Client.System.Input;
using static FFXIVClientStructs.FFXIV.Client.System.Input.MouseButtonFlags;

namespace FFXIVCameraToggle;

internal sealed class CameraButton
{
    private bool shiftWasDown;
    private bool latched;
    private bool rightWasHeld;

    public void Apply(ref CursorInputData mouse, bool enabled, bool rightShiftDown)
    {
        bool wasLatched = latched;
        if (!enabled)
            latched = false;
        else if (rightShiftDown && !shiftWasDown)
            latched = !latched;
        shiftWasDown = rightShiftDown;

        // A physical right-button hold can overlap the shortcut. Only send edges
        // when the combined hold changes, so the game sees one continuous drag.
        bool held = latched || (mouse.MouseButtonHeldFlags & RBUTTON) != 0;
        if (latched || wasLatched)
        {
            mouse.MouseButtonPressedFlags &= ~RBUTTON;
            mouse.MouseButtonReleasedFlags &= ~RBUTTON;
            if (held)
                mouse.MouseButtonHeldFlags |= RBUTTON;
            if (held && !rightWasHeld)
                mouse.MouseButtonPressedFlags |= RBUTTON;
            if (!held && rightWasHeld)
                mouse.MouseButtonReleasedFlags |= RBUTTON;
        }
        rightWasHeld = held;
    }

    public void Reset()
    {
        latched = false;
        shiftWasDown = false;
        rightWasHeld = false;
    }
}
