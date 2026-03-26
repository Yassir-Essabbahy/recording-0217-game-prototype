using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class BootManager : MonoBehaviour
{
    [Header("UI Documents")]
    [SerializeField] private UIDocument bootUI;
    [SerializeField] private UIDocument desktopUI;

    [Header("Boot Settings")]
    [SerializeField] private float bootDuration = 5f;
    [SerializeField] private float fadeOutDuration = 1.5f;
    [SerializeField] private float glitchIntensity = 0.15f;

    [Header("Audio")]
    [SerializeField] private AudioSource bootAudio;

    private VisualElement bootRoot;
    private Label loadingDots;
    private Label statusText;
    private int dotIndex = 0;
    private bool isGlitching = false;

    private string[] creepyMessages = new string[]
    {
        "SYSTEM FAILURE",
        "ERROR: SOUL NOT FOUND",
        "YOU SHOULDN'T BE HERE",
        "LOADING ANOMALY...",
        "ACCESS DENIED",
        "CORRUPTED MEMORY"
    };

    private void Start()
    {
        // Initial state
        bootUI.gameObject.SetActive(true);
        desktopUI.gameObject.SetActive(false);

        // Get root element
        bootRoot = bootUI.rootVisualElement.Q<VisualElement>("boot-root");
        if (bootRoot == null)
            bootRoot = bootUI.rootVisualElement.Q<VisualElement>(className: "boot-root");

        // Get loading dots element
        loadingDots = bootUI.rootVisualElement.Q<Label>("LoadingDots");
        
        // Get status text
        statusText = bootUI.rootVisualElement.Q<Label>("StatusText");

        if (bootAudio != null)
            bootAudio.Play();

        StartCoroutine(BootSequence());
        if (loadingDots != null)
            StartCoroutine(AnimateLoadingDots());
        
        StartCoroutine(RandomGlitchEffect());
    }

    private IEnumerator AnimateLoadingDots()
    {
        string[] dotPatterns = new string[]
        {
            "█ □ □",
            "□ █ □",
            "□ □ █",
            "□ □ □",
            "█ █ □",
            "█ █ █"
        };

        while (bootUI.gameObject.activeSelf)
        {
            loadingDots.text = dotPatterns[dotIndex % dotPatterns.Length];
            dotIndex++;
            yield return new WaitForSeconds(0.3f);
        }
    }

    private IEnumerator RandomGlitchEffect()
    {
        while (bootUI.gameObject.activeSelf)
        {
            yield return new WaitForSeconds(Random.Range(2f, 5f));
            
            if (!isGlitching && Random.value < glitchIntensity)
            {
                StartCoroutine(GlitchFlash());
            }
        }
    }

    private IEnumerator GlitchFlash()
    {
        isGlitching = true;
        
        // Quick flicker
        for (int i = 0; i < 3; i++)
        {
            if (bootRoot != null)
                bootRoot.style.opacity = Random.Range(0.3f, 0.7f);
            yield return new WaitForSeconds(0.05f);
            if (bootRoot != null)
                bootRoot.style.opacity = 1f;
            yield return new WaitForSeconds(0.05f);
        }
        
        isGlitching = false;
    }

    private IEnumerator BootSequence()
    {
        // Wait for most of boot duration
        yield return new WaitForSeconds(bootDuration - 2f);

        // Sudden creepy message flash
        if (statusText != null)
        {
            string originalText = statusText.text;
            statusText.text = creepyMessages[Random.Range(0, creepyMessages.Length)];
            statusText.style.color = new Color(1f, 0f, 0f, 1f);
            
            // Flash the message
            yield return new WaitForSeconds(0.15f);
            statusText.text = "";
            yield return new WaitForSeconds(0.1f);
            statusText.text = creepyMessages[Random.Range(0, creepyMessages.Length)];
            yield return new WaitForSeconds(0.15f);
            statusText.text = "";
            yield return new WaitForSeconds(0.1f);
            statusText.text = creepyMessages[Random.Range(0, creepyMessages.Length)];
            
            yield return new WaitForSeconds(1.2f);
        }

        // Fade out animation with final glitch
        yield return StartCoroutine(FadeOutBoot());

        // Switch to desktop immediately
        bootUI.gameObject.SetActive(false);
        desktopUI.gameObject.SetActive(true);
    }

    private IEnumerator FadeOutBoot()
    {
        if (bootRoot == null) yield break;

        float elapsed = 0f;
        
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / fadeOutDuration;
            
            // Add some jitter to the fade
            float jitter = Random.Range(-0.05f, 0.05f);
            bootRoot.style.opacity = Mathf.Clamp01(1f - progress + jitter);
            
            yield return null;
        }

        bootRoot.style.opacity = 0;
    }
}