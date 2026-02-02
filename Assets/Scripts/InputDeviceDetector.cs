using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.XInput;

public enum InputDeviceType
{
    KeyboardMouse,
    XBox,
    Playstation,
    Nintendo,
    Unknown,
}

public class InputDeviceDetector : MonoBehaviour
{
    public InputDeviceType detectedDeviceType = InputDeviceType.Unknown;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            detectedDeviceType = InputDeviceType.KeyboardMouse;
        }

        if (Mouse.current != null && Mouse.current.wasUpdatedThisFrame)
        {
            detectedDeviceType = InputDeviceType.KeyboardMouse;
        }

        if (Gamepad.current != null && Gamepad.current.wasUpdatedThisFrame)
        {
            if (Gamepad.current is DualShockGamepad)
            {
                detectedDeviceType = InputDeviceType.Playstation;
            }
            else if (Gamepad.current is XInputController)
            {
                detectedDeviceType = InputDeviceType.XBox;
            }
        }
    }
}
