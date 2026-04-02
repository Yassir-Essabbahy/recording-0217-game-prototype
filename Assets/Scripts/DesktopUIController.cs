using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
public class DesktopUIController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private UIDocument uiDocument;

    [Header("Cursor")]
    [SerializeField] private Texture2D cursorTexture; // your custom cursor image

    [Header("Windows")]
    public VisualTreeAsset notesDocUxml;
    public VisualTreeAsset timeLogUxml;
    public VisualTreeAsset iSeeUxml;
    public VisualTreeAsset spyUxml;
    public VisualTreeAsset buzzUxml;
    public VisualTreeAsset iDidItUxml;

    private VisualElement desktop;
    private VisualElement notesWindow;
    private VisualElement timeLogWindow;
    private VisualElement iSeeWindow;
    private VisualElement spyWindow;
    private VisualElement buzzWindow;
    private VisualElement iDidItWindow;

    private UISounds uiSounds;
    private WindowEffects windowEffects;

    private void OnEnable()
    {
        // ======== SET CUSTOM OS CURSOR ========
        if (cursorTexture != null)
        {
            // Vector2.zero means the cursor hotspot is top-left, change if needed
            UnityEngine.Cursor.SetCursor(cursorTexture, Vector2.zero, CursorMode.Auto);
         // --- هاد الجوج سطورة هما اللي غيفيقو الماوس ديريكت ---

        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;

        }

        var root = uiDocument.rootVisualElement;

        uiSounds = FindAnyObjectByType<UISounds>();
        windowEffects = FindAnyObjectByType<WindowEffects>();

        // ======== DESKTOP ========
        desktop = root.Q<VisualElement>("Desktop");
        if (desktop == null)
        {
            Debug.LogError("Desktop not found");
            return;
        }

        // ======== NOTES WINDOW ========
        notesWindow = notesDocUxml.Instantiate();
        notesWindow.style.position = Position.Absolute;
        notesWindow.style.left = 100;
        notesWindow.style.top = 80;
        notesWindow.style.width = 600;
        notesWindow.style.height = 400;
        desktop.Add(notesWindow);
        SetupWindowLogic(notesWindow, "close-notes");
        windowEffects?.FadeOut(notesWindow, 0f);

        // Notes folder click
        var notesFolder = root.Q<VisualElement>("folder-notes");
        if (notesFolder != null)
        {
            notesFolder.RegisterCallback<ClickEvent>(_ =>
            {
                OpenNotes();
                uiSounds?.PlayClick();
            });
        }

        // ======== FILE ICONS ========
        RegisterFile("time-log-file", timeLogUxml, () => timeLogWindow, w => timeLogWindow = w);
        RegisterFile("i-see-file", iSeeUxml, () => iSeeWindow, w => iSeeWindow = w);
        RegisterFile("spy-file", spyUxml, () => spyWindow, w => spyWindow = w);
        RegisterFile("buzz-file", buzzUxml, () => buzzWindow, w => buzzWindow = w);
        RegisterFile("i-did-it-file", iDidItUxml, () => iDidItWindow, w => iDidItWindow = w);
    }

    // ================= WINDOW LOGIC =================
    private void SetupWindowLogic(VisualElement window, string closeButtonName)
    {
        var titleBar = window.Q<VisualElement>(className: "title-bar");
        var closeBtn = window.Q<Button>(closeButtonName);
        var minimizeBtn = window.Q<Button>(className: "minimize-btn");
        var maximizeBtn = window.Q<Button>(className: "maximize-btn");

        Vector2 dragOffset = Vector2.zero;
        bool dragging = false;
        bool maximized = false;
        Rect lastRect = Rect.zero;

        // ----- CLOSE -----
        if (closeBtn != null)
        {
            closeBtn.clicked += () =>
            {
                uiSounds?.PlayClick();
                window.style.display = DisplayStyle.None;
                windowEffects?.FadeOut(window, 0.25f);
            };
        }

        // ----- MINIMIZE -----
        if (minimizeBtn != null)
        {
            minimizeBtn.clicked += () =>
            {
                uiSounds?.PlayClick();
                window.style.display = DisplayStyle.None;
            };
        }

        // ----- MAXIMIZE / RESTORE -----
        if (maximizeBtn != null)
        {
            maximizeBtn.clicked += () =>
            {
                uiSounds?.PlayClick();
                if (!maximized)
                {
                    lastRect = new Rect(
                        window.resolvedStyle.left,
                        window.resolvedStyle.top,
                        window.resolvedStyle.width,
                        window.resolvedStyle.height
                    );

                    window.style.left = 0;
                    window.style.top = 0;
                    window.style.width = Length.Percent(100);
                    window.style.height = Length.Percent(100);
                    maximized = true;
                }
                else
                {
                    window.style.left = lastRect.x;
                    window.style.top = lastRect.y;
                    window.style.width = lastRect.width;
                    window.style.height = lastRect.height;
                    maximized = false;
                }
            };
        }

        // ----- DRAG -----
        if (titleBar != null)
        {
            int currentPointerId = -1;

            titleBar.RegisterCallback<PointerDownEvent>(e =>
            {
                if (maximized) return;

                dragging = true;
                dragOffset = e.localPosition;
                currentPointerId = e.pointerId;
                titleBar.CapturePointer(currentPointerId);
                window.BringToFront();
            });

            titleBar.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (!dragging || maximized) return;

                Vector2 mousePos = e.position;
                window.style.left = mousePos.x - dragOffset.x;
                window.style.top = mousePos.y - dragOffset.y;
            });

            titleBar.RegisterCallback<PointerUpEvent>(e =>
            {
                if (e.pointerId != currentPointerId) return;

                dragging = false;
                titleBar.ReleasePointer(currentPointerId);
                currentPointerId = -1;
            });
        }
    }

    // ================= OPEN NOTES =================
    private void OpenNotes()
    {
        notesWindow.style.display = DisplayStyle.Flex;
        windowEffects?.FadeIn(notesWindow);
        notesWindow.BringToFront();
    }

    // ================= FILE ICONS =================
    private void RegisterFile(
        string iconName,
        VisualTreeAsset uxml,
        System.Func<VisualElement> getWindow,
        System.Action<VisualElement> setWindow)
    {
        var icon = notesWindow.Q<VisualElement>(iconName);
        if (icon == null) return;

        float lastClick = 0f;
        float doubleClickDelay = 0.35f;

        icon.RegisterCallback<PointerDownEvent>(_ =>
        {
            float t = Time.realtimeSinceStartup;

            if (t - lastClick < doubleClickDelay)
            {
                var win = getWindow();
                win = OpenFileWindow(uxml, win);
                setWindow(win);
                uiSounds?.PlayDoubleClick();
            }
            else
            {
                uiSounds?.PlayClick();
            }

            lastClick = t;
        });
    }

    private VisualElement OpenFileWindow(VisualTreeAsset uxml, VisualElement window)
    {
        if (window == null)
        {
            window = uxml.Instantiate();
            window.style.position = Position.Absolute;
            window.style.left = 150;
            window.style.top = 120;
            window.style.width = 700;
            window.style.height = 450;

            desktop.Add(window);
            SetupWindowLogic(window, "close-notepad");
            windowEffects?.FadeOut(window, 0f);
        }

        window.style.display = DisplayStyle.Flex;
        windowEffects?.FadeIn(window);
        window.BringToFront();
        return window;
    }

private void Update()
    {
        if (Gamepad.current == null || Mouse.current == null) return;

        // 🎮 Move cursor with stick (غير ملي كتحرك العصا)
        Vector2 stick = Gamepad.current.leftStick.ReadValue();
        if (stick.sqrMagnitude > 0.01f) 
        {
            Vector2 pos = Mouse.current.position.ReadValue();
            pos += stick * 1000f * Time.unscaledDeltaTime;

            pos.x = Mathf.Clamp(pos.x, 0, Screen.width);
            pos.y = Mathf.Clamp(pos.y, 0, Screen.height);

            Mouse.current.WarpCursorPosition(pos);
        }

        // 🖱 Click with A button (يبرك ويطلق)
        if (Gamepad.current.buttonSouth.wasPressedThisFrame || Gamepad.current.buttonSouth.wasReleasedThisFrame)
        {
            bool isPressed = Gamepad.current.buttonSouth.isPressed;
            Mouse.current.CopyState<MouseState>(out var mouseState);
            
            //  الحل النقي باش مايطلعش الإيرور 
            if (isPressed)
                mouseState.buttons |= 1; // شعل الكليك اليسار
            else
                mouseState.buttons = (ushort)(mouseState.buttons & ~1); // طفي الكليك اليسار

            InputState.Change(Mouse.current, mouseState);
        }
    }
}
