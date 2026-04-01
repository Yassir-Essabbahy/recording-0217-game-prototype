using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem; // زدت هادي باش نقراو المانيطا

public class WallConversationPressE : MonoBehaviour
{
    [System.Serializable]
    public class DialogueLine
    {
        public string speaker;
        [TextArea] public string text;
    }

    [Header("End Game Fade")]
    public int endAtLineNumber = 12; 
    public bool endGameOnBlack = true; 

    [Header("Credits Scene")]
    public string creditsSceneName = "Credits";
    public float delayBeforeCreditsLoad = 0.5f;

    [Header("End Sound (Fade In/Out)")]
    public int startEndSoundAtLineNumber = 11;   
    public AudioSource endSoundSource;           
    public AudioClip endSoundClip;              
    public float endSoundTargetVolume = 1f;      
    public float endSoundFadeInDuration = 1.5f;  
    public float endSoundFadeOutDuration = 1.5f; 

    [Header("UI")]
    public GameObject subtitlePanel;
    public TextMeshProUGUI subtitleText;
    public GameObject continueHint;

    [Header("Fade (SetActive)")]
    public GameObject fadeObject;      
    public float fadeDuration = 1f;

    [Header("Room Switch")]
    public int switchAtLineNumber = 6; 
    public GameObject roomToDisable;
    public GameObject roomToEnable;

    [Header("Input")]
    public KeyCode continueKey = KeyCode.E;

    [Header("Typewriter")]
    public float charsPerSecond = 35f;

    [Header("Typing Sound (Multiple)")]
    public AudioSource typingSource;
    public List<AudioClip> typingLoopClips = new List<AudioClip>();
    public bool randomClipPerLine = true;
    [Range(0f, 1f)] public float typingVolume = 1f;

    [Header("Lock Player")]
    public MonoBehaviour[] disableWhileTalking;

    [Header("Dialogue")]
    public List<DialogueLine> lines = new List<DialogueLine>();
    public bool playOnce = true;

    bool played = false;
    bool inDialogue = false;
    bool isTyping = false;
    bool waitingForContinue = false;
    bool isTransitioning = false;

    bool endSoundStarted = false;

    int lineIndex = 0;
    Coroutine typingRoutine;
    string fullLineText = "";

    Coroutine endSoundFadeRoutine;

    void Awake()
    {
        if (subtitlePanel) subtitlePanel.SetActive(false);
        if (continueHint) continueHint.SetActive(false);
        ForceFadeOff();

        if (typingSource)
        {
            typingSource.loop = true;
            typingSource.playOnAwake = false;
            typingSource.volume = typingVolume;
        }

        if (endSoundSource)
        {
            endSoundSource.playOnAwake = false;
            endSoundSource.loop = true;
            endSoundSource.volume = 0f;
            if (endSoundClip) endSoundSource.clip = endSoundClip;
        }
    }

    void Update()
    {
        if (!isTransitioning)
            ForceFadeOff();

        if (!inDialogue || isTransitioning) return;

        // القالب باش يخدم الكيبورد والمانيطا بجوج بلا مشاكل:
        bool pressed = Input.GetKeyDown(continueKey);
        
        // إلى كانت المانيطا راكبة وبرك على الزر التحتاني (X في البلايستيشن / A في الإكس بوكس)
        if (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame)
        {
            pressed = true;
        }

        if (pressed)
        {
            if (isTyping) FinishTypingInstantly();
            else if (waitingForContinue) NextLine();
        }
    }

    void OnDisable()
    {
        ForceFadeOff();
        StopTypingSound();
        StopEndSoundImmediate();
    }

    void ForceFadeOff()
    {
        if (fadeObject && fadeObject.activeSelf)
            fadeObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (playOnce && played) return;

        played = true;
        StartDialogue();
    }

    void StartDialogue()
    {
        inDialogue = true;
        lineIndex = 0;
        endSoundStarted = false;

        LockPlayer(true);

        if (subtitlePanel) subtitlePanel.SetActive(true);
        if (continueHint) continueHint.SetActive(false);

        ShowLine(lineIndex);
    }

    void ShowLine(int index)
    {
        if (index >= lines.Count)
        {
            EndDialogue();
            return;
        }

        int startIndex = startEndSoundAtLineNumber - 1;
        if (!endSoundStarted && index >= startIndex)
        {
            endSoundStarted = true;
            StartEndSoundFadeIn();
        }

        fullLineText = $"<b>{lines[index].speaker}:</b> {lines[index].text}";

        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = StartCoroutine(TypeLine(fullLineText));
    }

    IEnumerator TypeLine(string text)
    {
        isTyping = true;
        waitingForContinue = false;
        if (continueHint) continueHint.SetActive(false);

        StartTypingSound();

        if (subtitleText) subtitleText.text = "";
        float delay = 1f / Mathf.Max(1f, charsPerSecond);

        for (int i = 0; i < text.Length; i++)
        {
            if (subtitleText) subtitleText.text += text[i];
            yield return new WaitForSeconds(delay);
        }

        StopTypingSound();

        isTyping = false;
        waitingForContinue = true;
        if (continueHint) continueHint.SetActive(true);
    }

    void FinishTypingInstantly()
    {
        if (typingRoutine != null) StopCoroutine(typingRoutine);

        if (subtitleText) subtitleText.text = fullLineText;
        StopTypingSound();

        isTyping = false;
        waitingForContinue = true;
        if (continueHint) continueHint.SetActive(true);
    }

    void NextLine()
    {
        waitingForContinue = false;
        if (continueHint) continueHint.SetActive(false);

        int nextIndex = lineIndex + 1;

        if (nextIndex == endAtLineNumber)
        {
            StartCoroutine(EndGameFade());
            return;
        }

        int switchIndex = switchAtLineNumber - 1;
        if (nextIndex == switchIndex)
        {
            StartCoroutine(RoomSwitchAndContinue(nextIndex));
            return;
        }

        lineIndex = nextIndex;
        ShowLine(lineIndex);
    }

    IEnumerator RoomSwitchAndContinue(int nextIndex)
    {
        isTransitioning = true;

        StopTypingSound();

        if (fadeObject) fadeObject.SetActive(true);
        yield return new WaitForSeconds(fadeDuration);

        if (roomToDisable) roomToDisable.SetActive(false);
        if (roomToEnable) roomToEnable.SetActive(true);

        if (fadeObject) fadeObject.SetActive(false);
        yield return null;

        lineIndex = nextIndex;
        ShowLine(lineIndex);

        isTransitioning = false;
    }

    void EndDialogue()
    {
        inDialogue = false;

        if (subtitlePanel) subtitlePanel.SetActive(false);
        if (continueHint) continueHint.SetActive(false);
        if (subtitleText) subtitleText.text = "";

        ForceFadeOff();
        StopTypingSound();
        StopEndSoundImmediate();
        LockPlayer(false);
    }

    void StartTypingSound()
    {
        if (!typingSource) return;
        if (typingLoopClips == null || typingLoopClips.Count == 0) return;

        typingSource.volume = typingVolume;

        if (randomClipPerLine || typingSource.clip == null)
        {
            int idx = Random.Range(0, typingLoopClips.Count);
            typingSource.clip = typingLoopClips[idx];
        }

        if (!typingSource.isPlaying)
            typingSource.Play();
    }

    void StopTypingSound()
    {
        if (typingSource && typingSource.isPlaying)
            typingSource.Stop();
    }

    void StartEndSoundFadeIn()
    {
        if (!endSoundSource || !endSoundClip) return;

        endSoundSource.clip = endSoundClip;
        if (!endSoundSource.isPlaying) endSoundSource.Play();

        if (endSoundFadeRoutine != null) StopCoroutine(endSoundFadeRoutine);
        endSoundFadeRoutine = StartCoroutine(FadeAudio(endSoundSource, endSoundSource.volume, endSoundTargetVolume, endSoundFadeInDuration));
    }

    IEnumerator FadeOutEndSound()
    {
        if (!endSoundSource) yield break;

        if (endSoundFadeRoutine != null) StopCoroutine(endSoundFadeRoutine);
        endSoundFadeRoutine = StartCoroutine(FadeAudio(endSoundSource, endSoundSource.volume, 0f, endSoundFadeOutDuration));
        yield return endSoundFadeRoutine;

        if (endSoundSource.isPlaying) endSoundSource.Stop();
    }

    void StopEndSoundImmediate()
    {
        if (!endSoundSource) return;
        if (endSoundFadeRoutine != null) StopCoroutine(endSoundFadeRoutine);
        endSoundSource.volume = 0f;
        if (endSoundSource.isPlaying) endSoundSource.Stop();
    }

    IEnumerator FadeAudio(AudioSource src, float from, float to, float dur)
    {
        if (!src) yield break;

        if (dur <= 0f)
        {
            src.volume = to;
            yield break;
        }

        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float a = Mathf.Clamp01(t / dur);
            src.volume = Mathf.Lerp(from, to, a);
            yield return null;
        }
        src.volume = to;
    }

    void LockPlayer(bool locked)
    {
        if (disableWhileTalking == null) return;
        foreach (var script in disableWhileTalking)
            if (script) script.enabled = !locked;
    }

    IEnumerator EndGameFade()
    {
        isTransitioning = true;
        StopTypingSound();

        if (subtitlePanel) subtitlePanel.SetActive(false);
        if (continueHint) continueHint.SetActive(false);

        yield return StartCoroutine(FadeOutEndSound());

        if (fadeObject) fadeObject.SetActive(true);
        yield return new WaitForSeconds(fadeDuration);

        LockPlayer(true);
        inDialogue = false;

        yield return new WaitForSeconds(delayBeforeCreditsLoad);
        SceneManager.LoadScene("quit");
    }
}