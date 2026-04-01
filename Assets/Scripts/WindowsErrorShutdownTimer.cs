using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class WindowsErrorShutdownTimer : MonoBehaviour
{
    [Header("UI Toolkit")]
    [SerializeField] private UIDocument uiDocument;

    [Tooltip("UXML: name=\"error-window\"")]
    [SerializeField] private string windowName = "error-window";

    [Tooltip("UXML: name=\"timer-label\"")]
    [SerializeField] private string timerLabelName = "timer-label";

    [Tooltip("UXML: name=\"ok-button\"")]
    [SerializeField] private string okButtonName = "ok-button";

    [Header("Timer")]
    [SerializeField] private float durationSeconds = 120f;

    [Header("Ending")]
    [SerializeField] private GameObject blackScreen;       // Canvas/BlackScreen
    [SerializeField] private string endSceneName = "End";
    [SerializeField] private float shutdownDelay = 1.5f;   // pause after blackout

    [Header("Audio Source")]
    [SerializeField] private AudioSource sfxSource;        // AudioSource to play/loop UI sounds

    [Header("Rising Panic Sound")]
    [SerializeField] private AudioClip risingLoop;         // LOOPABLE tone/hum that rises via pitch
    [SerializeField] private float startPitch = 0.8f;
    [SerializeField] private float endPitch = 2.0f;
    [SerializeField] private float startVolume = 0.15f;
    [SerializeField] private float endVolume = 1.0f;
    [SerializeField] private float riseCurvePower = 1.6f;  // >1 = slow then fast at the end

    [Header("Final Sound (optional)")]
    [SerializeField] private AudioClip endErrorSound;      // final error sound at the end

    [Header("Panic Effects")]
    [SerializeField] private bool enablePanicEffects = true;
    [SerializeField] private float shakePixels = 3f;       // small jitter
    [SerializeField] private float flickerChance = 0.08f;  // per-frame chance to flicker label visibility
    [SerializeField] private float lastSecondsBoost = 15f; // stronger panic in last N seconds

    private VisualElement window;
    private Label timerLabel;
    private Button okBtn;

    private float remaining;
    private bool endingStarted = false;

    // For shaking
    private float baseLeft, baseTop;
    private bool hasBasePos = false;

    private void OnEnable()
    {
        if (!uiDocument) uiDocument = GetComponent<UIDocument>();
        if (!uiDocument) return;

        var root = uiDocument.rootVisualElement;

        window = root.Q<VisualElement>(windowName);
        timerLabel = root.Q<Label>(timerLabelName);
        okBtn = root.Q<Button>(okButtonName);

        if (okBtn != null)
            okBtn.clicked += HideWindow;

        remaining = durationSeconds;

        CacheBaseWindowPosition();
        StartRisingLoop();

        StartCoroutine(TimerRoutine());
    }

    private void OnDisable()
    {
        if (okBtn != null)
            okBtn.clicked -= HideWindow;

        StopRisingLoop();
    }

    private void HideWindow()
    {
        if (window != null)
            window.style.display = DisplayStyle.None;
    }

    private IEnumerator TimerRoutine()
    {
        UpdateTimerLabel();

        while (remaining > 0f)
        {
            remaining -= Time.deltaTime;
            UpdateTimerLabel();

            UpdateRisingLoop(); // <-- pitch/volume rise here

            if (enablePanicEffects)
                PanicTick();

            yield return null;
        }

        StartEnding();
    }

    private void UpdateTimerLabel()
    {
        if (timerLabel == null) return;

        int t = Mathf.Max(0, Mathf.CeilToInt(remaining));
        int m = t / 60;
        int s = t % 60;

        timerLabel.text = $"SYSTEM SHUTDOWN IN {m:0}:{s:00}";
    }

    private void CacheBaseWindowPosition()
    {
        if (window == null || hasBasePos) return;

        baseLeft = window.resolvedStyle.left;
        baseTop = window.resolvedStyle.top;
        hasBasePos = true;
    }

    private void PanicTick()
    {
        if (window == null) return;

        if (!hasBasePos)
            CacheBaseWindowPosition();

        float intensity = 1f;
        if (remaining <= lastSecondsBoost)
        {
            float t = Mathf.InverseLerp(lastSecondsBoost, 0f, remaining);
            intensity = Mathf.Lerp(1f, 2.2f, t);
        }

        if (hasBasePos)
        {
            float jx = Random.Range(-shakePixels, shakePixels) * intensity;
            float jy = Random.Range(-shakePixels, shakePixels) * intensity;

            window.style.marginLeft = jx;
            window.style.marginTop = jy;
        }

        if (timerLabel != null)
        {
            float chance = flickerChance * intensity;
            if (Random.value < chance)
            {
                timerLabel.style.visibility =
                    (timerLabel.style.visibility.value == Visibility.Hidden)
                        ? Visibility.Visible
                        : Visibility.Hidden;
            }
            else
            {
                timerLabel.style.visibility = Visibility.Visible;
            }
        }
    }

    // =========================
    // Rising Loop Audio
    // =========================
    private void StartRisingLoop()
    {
        if (sfxSource == null || risingLoop == null) return;

        sfxSource.loop = true;
        sfxSource.clip = risingLoop;
        sfxSource.pitch = startPitch;
        sfxSource.volume = startVolume;
        sfxSource.Play();
    }

    private void UpdateRisingLoop()
    {
        if (sfxSource == null || risingLoop == null) return;
        if (!sfxSource.isPlaying) return;

        // progress: 0 at start, 1 at end
        float progress = 1f - Mathf.Clamp01(remaining / Mathf.Max(0.001f, durationSeconds));

        // curve it (slow at first, fast at the end)
        float curved = Mathf.Pow(progress, riseCurvePower);

        sfxSource.pitch = Mathf.Lerp(startPitch, endPitch, curved);
        sfxSource.volume = Mathf.Lerp(startVolume, endVolume, curved);
    }

    private void StopRisingLoop()
    {
        if (sfxSource == null) return;

        if (sfxSource.isPlaying && sfxSource.loop)
            sfxSource.Stop();

        // Reset to not affect other sounds
        sfxSource.loop = false;
        sfxSource.clip = null;
        sfxSource.pitch = 1f;
        sfxSource.volume = 1f;
    }

    // =========================
    // Ending
    // =========================
    private void StartEnding()
    {
        if (endingStarted) return;
        endingStarted = true;

        StartCoroutine(EndingSequence());
    }

    private IEnumerator EndingSequence()
    {
        // Stop rising tone, play final crash (optional)
        StopRisingLoop();

        if (timerLabel != null)
        {
            timerLabel.style.visibility = Visibility.Visible;
            timerLabel.text = "SYSTEM FAILURE. SHUTTING DOWN...";
        }

        if (sfxSource != null && endErrorSound != null)
            sfxSource.PlayOneShot(endErrorSound, 1f);

        yield return new WaitForSeconds(0.6f);

        if (blackScreen != null)
            blackScreen.SetActive(true);

        if (uiDocument != null)
            uiDocument.enabled = false;

        yield return new WaitForSeconds(shutdownDelay);

        SceneManager.LoadScene(endSceneName);
    }
}
