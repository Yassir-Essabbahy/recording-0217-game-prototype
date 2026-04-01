using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;

public class AutoGamepadCursor : MonoBehaviour
{
    [Header("سرعة الماوس بالمانيطا")]
    public float cursorSpeed = 1000f; 

    private RectTransform cursorRect;
    private VirtualMouseInput virtualMouseInput;

    void Start()
    {
        cursorRect = GetComponent<RectTransform>();
        virtualMouseInput = FindFirstObjectByType<VirtualMouseInput>();

        // نحطو السهم وسط الشاشة ملي تبدا اللعبة
        cursorRect.position = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
    }

    void Update()
    {
        Vector2 currentScreenPos = cursorRect.position;

        // -------- 1. تحريك السهم بالمانيطا --------
        if (Gamepad.current != null)
        {
            Vector2 stick = Gamepad.current.leftStick.ReadValue();
            if (stick.sqrMagnitude > 0.05f)     
            {
                currentScreenPos += stick * cursorSpeed * Time.unscaledDeltaTime;
            }
        }

        // -------- 2. تحريك السهم بالماوس الحقيقي --------
        if (Mouse.current != null)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            if (delta.sqrMagnitude > 0.1f) // إلى حركتي الماوس الحقيقي غيتبعو
            {
                currentScreenPos = Mouse.current.position.ReadValue();
            }
        }

        // -------- 3. باش السهم ما يخرجش على الشاشة --------
        currentScreenPos.x = Mathf.Clamp(currentScreenPos.x, 0, Screen.width);
        currentScreenPos.y = Mathf.Clamp(currentScreenPos.y, 0, Screen.height);

        // تطبيق الحركة على التصويرة (بزز منها غتحرك دابا)
        cursorRect.position = currentScreenPos;

        // -------- 4. ربط الحركة بالكليك ديال النظام --------
        if (virtualMouseInput != null && virtualMouseInput.virtualMouse != null)
        {
            InputState.Change(virtualMouseInput.virtualMouse.position, currentScreenPos);

            // إلى بركتي على X بالمانيطا
            if (Gamepad.current != null && (Gamepad.current.buttonSouth.wasPressedThisFrame || Gamepad.current.buttonSouth.wasReleasedThisFrame))
            {
                virtualMouseInput.virtualMouse.CopyState<MouseState>(out var mouseState);
                mouseState.WithButton(MouseButton.Left, Gamepad.current.buttonSouth.isPressed);
                InputState.Change(virtualMouseInput.virtualMouse, mouseState);
            }
        }
    }
}