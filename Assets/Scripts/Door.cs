using UnityEngine;
using System.Collections;

public class Door : MonoBehaviour
{
    [Header("Door Settings")]
    public float openAngle = 90f;
    public float duration = 0.5f;
    public float autoCloseDelay = 3f;

    [Header("Sounds")]
    public AudioSource audioSource;
    public AudioClip openSfx;
    public AudioClip closeSfx;

    [Header("Behavior")]
    public bool stayOpen = false; // ✅ إذا true ما كيسدش حتى تنادي ForceClose()

    [Header("Close Trigger Gate")]
    public bool allowCloseTrigger = false;          // ✅ غير من بعد الصورة كنخليه true
    public bool playCloseSoundOnlyIfOpen = true;    // ✅ ما يلعبش close sound إلا كان مفتوح

    [Header("Fix")]
    public bool reactivateIfInactive = true;

    // حالات الباب
    private bool usedForward = false;
    private bool usedBackward = false;

    private Coroutine routine;
    private Quaternion closedRot;
    private Quaternion openRot;

    private void Awake()
    {
        closedRot = transform.rotation;
        openRot = Quaternion.Euler(0, openAngle, 0) * closedRot;
    }

    // --- فتح الطريق للأمام عند لمس اللاعب ---
    public void TriggerDoorForward()
    {
        if (usedForward) return;
        usedForward = true;

        // Forward: غالباً كيسد من بعد مدة
        StartDoorRoutineSafe(autoClose: true);
    }

    // --- فتح الطريق للعودة بعد فتح الصورة ---
    public void TriggerDoorBackward()
    {
        if (usedBackward) return;
        usedBackward = true;

        stayOpen = true;             // ✅ يبقى محلول
        allowCloseTrigger = true;    // ✅ دابا التريغر ديال السد يخدم

        StartDoorRoutineSafe(autoClose: false);
    }

    private void StartDoorRoutineSafe(bool autoClose)
    {
        if (!gameObject.activeInHierarchy)
        {
            if (reactivateIfInactive)
                gameObject.SetActive(true);
            else
                return;
        }

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(OpenRoutine(autoClose));
    }

    private IEnumerator OpenRoutine(bool autoClose)
    {
        if (audioSource && openSfx) audioSource.PlayOneShot(openSfx);

        Quaternion start = transform.rotation; // من الوضع الحالي
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            transform.rotation = Quaternion.Lerp(start, openRot, t);
            yield return null;
        }
        transform.rotation = openRot;

        // يبقى محلول
        if (!autoClose || stayOpen)
        {
            routine = null;
            yield break;
        }

        yield return new WaitForSeconds(autoCloseDelay);

        yield return CloseFromCurrent(playSound: true);
        routine = null;
    }

    private IEnumerator CloseFromCurrent(bool playSound)
    {
        if (playSound && audioSource && closeSfx)
            audioSource.PlayOneShot(closeSfx);

        Quaternion start = transform.rotation; // من الوضع الحالي
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            transform.rotation = Quaternion.Lerp(start, closedRot, t);
            yield return null;
        }
        transform.rotation = closedRot;
    }

    // ✅ يسد من بعد ما يدوز اللاعب (Trigger ورا الباب)
    public void ForceClose()
    {
        stayOpen = false;

        if (!gameObject.activeInHierarchy)
        {
            if (reactivateIfInactive)
                gameObject.SetActive(true);
            else
                return;
        }

        // ✅ إذا مازال close trigger ممنوع (قبل الصورة) ما ندير والو
        if (!allowCloseTrigger) return;

        // ✅ ما نلعبوش صوت السد إلا كان الباب فعلاً محلول/محرك
        bool movedFromClosed = Quaternion.Angle(transform.rotation, closedRot) > 1f;
        bool playSound = !playCloseSoundOnlyIfOpen || movedFromClosed;

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(CloseFromCurrent(playSound));
    }

    // --- Collider للمرحلة الأولى (فتح الطريق الأمامي) ---
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        TriggerDoorForward();
    }
}
