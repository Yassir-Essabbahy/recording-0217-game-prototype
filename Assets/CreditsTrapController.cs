// ========================================
// ScaryRecoveryController.cs
// ========================================
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class ScaryRecoveryController : MonoBehaviour
{
    [Header("UI Toolkit")]
    [SerializeField] private UIDocument uiDocument;

    [Header("Hallway (Canvas GameObject)")]
    [SerializeField] private CanvasGroup hallwayCanvasGroup;

    [Header("Audio")]
    [SerializeField] private AudioSource ambienceSource;
    [SerializeField] private AudioSource sfxSource;

    [SerializeField] private AudioClip menuAmbience;
    [SerializeField] private AudioClip glitchSfx;
    [SerializeField] private AudioClip uiClickSfx;
    [SerializeField] private AudioClip deniedSfx;

    [Header("Mode")]
    [Tooltip("Turn this ON in the Credits scene so the message is fixed (not random).")]
    [SerializeField] private bool isCreditsScene = false;

    private VisualElement root;
    private VisualElement startMenu;
    private Button startButton;
    private VisualElement desktop;
    private Label timeLabel;
    private Label glitchText;

    private bool startMenuOpen;
    private System.Random random = new System.Random();

    // =============================
    // UNITY
    // =============================

    void OnEnable()
    {
        if (uiDocument == null)
        {
            Debug.LogWarning("ScaryRecoveryController: UIDocument is not assigned.");
            return;
        }

        root = uiDocument.rootVisualElement;

        startButton = root.Q<Button>("start-button");
        startMenu = root.Q<VisualElement>("start-menu");
        desktop = root.Q<VisualElement>("desktop");
        timeLabel = root.Q<Label>("time-label");
        glitchText = root.Q<Label>("glitch-text");

        if (startButton != null)
            startButton.clicked += ToggleStartMenu;

        SetupMenuItem("diagnostics-item", OnDiagnosticsClicked);
        SetupMenuItem("exit-item", OnExitRecovery);
        SetupMenuItem("shutdown-item", OnShutdown);

        SetupDesktopIcon("beelzebub-icon", OnBeelzebubClicked);

        if (startMenu != null)
            startMenu.style.display = DisplayStyle.None;

        InvokeRepeating(nameof(UpdateTime), 0f, 1f);

        // In credits we want fixed message (not random spam),
        // but we can still keep a small glitch vibe.
        if (!isCreditsScene)
        {
            InvokeRepeating(nameof(GlitchEffect), 0f, 0.35f);
            StartCoroutine(RandomGlitchMessages());
        }
        else
        {
            // still allow occasional subtle glitch text if you want
            InvokeRepeating(nameof(GlitchEffect), 0f, 0.6f);

            // Show the “what happened” message immediately
            StartCoroutine(ShowCreditsTruth());
        }

        SetupAmbience();
    }

    void OnDisable()
    {
        CancelInvoke();

        if (startButton != null)
            startButton.clicked -= ToggleStartMenu;
    }

    void Update()
    {
        if (desktop == null) return;

        // Very subtle CRT flicker
        if (random.NextDouble() < 0.005f)
        {
            desktop.style.opacity = random.Next(90, 100) / 100f;
        }
        else
        {
            desktop.style.opacity = Mathf.Lerp(
                desktop.resolvedStyle.opacity,
                1f,
                Time.deltaTime * 5f
            );
        }

        // Ambient pitch drift
        if (ambienceSource != null)
        {
            ambienceSource.pitch = Mathf.Lerp(
                ambienceSource.pitch,
                1f + Mathf.Sin(Time.time * 0.2f) * 0.02f,
                Time.deltaTime
            );
        }
    }

    // =============================
    // UI
    // =============================

    void ToggleStartMenu()
    {
        PlaySfx(uiClickSfx, 0.6f);

        startMenuOpen = !startMenuOpen;

        if (startMenu != null)
            startMenu.style.display = startMenuOpen ? DisplayStyle.Flex : DisplayStyle.None;
    }

    void SetupMenuItem(string name, System.Action callback)
    {
        var item = root.Q<Button>(name);
        if (item == null) return;

        item.clicked += () =>
        {
            PlaySfx(uiClickSfx, 0.5f);
            callback?.Invoke();

            // close menu if it exists
            if (startMenu != null && startMenuOpen)
                ToggleStartMenu();
        };
    }

    void SetupDesktopIcon(string name, System.Action callback)
    {
        var icon = root.Q<Button>(name);
        if (icon == null) return;

        icon.clicked += () =>
        {
            PlaySfx(uiClickSfx, 0.5f);
            callback?.Invoke();
        };
    }

    // =============================
    // TIME & GLITCH
    // =============================

    void UpdateTime()
    {
        if (timeLabel == null) return;

        if (random.NextDouble() < 0.3f)
            timeLabel.text = $"{random.Next(0, 99)}:{random.Next(0, 99)}";
        else
            timeLabel.text = System.DateTime.Now.ToString("h:mm tt");
    }

    void GlitchEffect()
    {
        if (glitchText == null || random.NextDouble() > 0.08f) return;

        string[] msgs =
        {
            "ERROR_MEMORY_CORRUPTED",
            "UNKNOWN_ENTITY_DETECTED",
            "FORGIVE",
            "NO_ESCAPE",
            "█████████"
        };

        glitchText.text = msgs[random.Next(msgs.Length)];
        glitchText.style.display = DisplayStyle.Flex;

        PlaySfx(glitchSfx, Random.Range(0.2f, 0.4f));

        StartCoroutine(GlitchRevealHallway());
        StartCoroutine(HideGlitch());
    }

    IEnumerator HideGlitch()
    {
        yield return new WaitForSeconds(Random.Range(0.2f, 0.6f));
        if (glitchText != null)
            glitchText.style.display = DisplayStyle.None;
    }

    IEnumerator GlitchRevealHallway()
    {
        if (hallwayCanvasGroup == null || desktop == null) yield break;

        float originalHallwayAlpha = hallwayCanvasGroup.alpha;
        float originalDesktopAlpha = desktop.resolvedStyle.opacity;

        // Phase 1: Fast reveal
        hallwayCanvasGroup.alpha = 1f;
        desktop.style.opacity = 0.85f;

        yield return new WaitForSeconds(Random.Range(0.12f, 0.2f));

        // Phase 2: Micro linger
        yield return new WaitForSeconds(Random.Range(0.05f, 0.1f));

        // Phase 3: Snap back
        hallwayCanvasGroup.alpha = originalHallwayAlpha;
        desktop.style.opacity = originalDesktopAlpha;
    }

    IEnumerator RandomGlitchMessages()
    {
        while (true)
        {
            yield return new WaitForSeconds(random.Next(10, 25));
            if (random.NextDouble() < 0.5f)
                CreateGlitchWindow();
        }
    }

    // =============================
    // CREDITS MESSAGE (NEW)
    // =============================

    IEnumerator ShowCreditsTruth()
    {
        // small pause so UI has time to layout
        yield return new WaitForSeconds(0.8f);

        CreateScaryWindow(
            "RECOVERY FAILED",
            "This system did not save you.\n\n" +
            "The house remembers the shouting.\n" +
            "The silence that followed was permanent.\n\n" +
            "You trusted the voice behind the door.\n" +
            "It was the last thing you ever did."
        );

        // quick glitch punctuation
        if (glitchText != null)
        {
            glitchText.text = "NO WAY BACK";
            glitchText.style.display = DisplayStyle.Flex;
            yield return new WaitForSeconds(0.6f);
            glitchText.style.display = DisplayStyle.None;
        }
    }

    // =============================
    // WINDOWS
    // =============================

    void CreateScaryWindow(string title, string content)
    {
        if (desktop == null) return;

        var window = new VisualElement();
        window.AddToClassList("win95-window");
        window.style.position = Position.Absolute;
        window.style.left = random.Next(60, 420);
        window.style.top = random.Next(60, 300);

        var bar = new VisualElement();
        bar.AddToClassList("window-title-bar");

        var label = new Label("⚠ " + title);
        label.AddToClassList("window-title");

        var close = new Button { text = "×" };
        close.AddToClassList("window-close-button");

        close.clicked += () =>
        {
            // In credits: always close normally (no denied troll)
            if (!isCreditsScene && random.NextDouble() < 0.3f)
                PlaySfx(deniedSfx, 0.6f);
            else
                window.RemoveFromHierarchy();
        };

        bar.Add(label);
        bar.Add(close);

        var body = new Label(content);
        body.AddToClassList("window-content");
        body.AddToClassList("scary-content");

        window.Add(bar);
        window.Add(body);
        desktop.Add(window);
    }

    void CreateGlitchWindow()
    {
        CreateScaryWindow("ERROR", "SOMETHING IS WATCHING");
    }

    // =============================
    // ACTIONS
    // =============================

    void OnDiagnosticsClicked()
    {
        CreateScaryWindow("Diagnostics", "STATUS: CRITICAL\nUNKNOWN PROCESS RUNNING");
    }

    void OnExitRecovery()
    {
        CreateScaryWindow("Exit Failed", "YOU ARE TRAPPED");
    }

    void OnShutdown()
    {
        CreateScaryWindow("Shutting Down", "TERMINATING...");
        StartCoroutine(QuitGame());
    }

    IEnumerator QuitGame()
    {
        yield return new WaitForSeconds(2f);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void OnBeelzebubClicked()
    {
        // In credits, you may want it to do nothing, so it stays like a dead OS
        if (isCreditsScene)
        {
            CreateScaryWindow("ACCESS DENIED", "THERE IS NOTHING LEFT TO OPEN.");
            return;
        }

        CreateScaryWindow("Loading Memory", "ACCESSING BEELZEBUB...");
        StartCoroutine(LoadScene());
    }

    IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(2f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
    }

    // =============================
    // AUDIO
    // =============================

    void SetupAmbience()
    {
        if (!ambienceSource || !menuAmbience) return;

        ambienceSource.clip = menuAmbience;
        ambienceSource.loop = true;
        ambienceSource.volume = 0.25f;
        ambienceSource.Play();
    }

    void PlaySfx(AudioClip clip, float volume)
    {
        if (sfxSource && clip)
            sfxSource.PlayOneShot(clip, volume);
    }
}
