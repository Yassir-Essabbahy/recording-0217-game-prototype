using UnityEngine;
using System.Collections;

public class StressEffectController : MonoBehaviour
{
    [Header("Audio (looping)")]
    public AudioSource audioSource;
    public AudioClip ringingLoop;
    [Range(0f, 1f)] public float volume = 0.9f;

    [Header("Shake")]
    public CameraStressShake cameraShake;
    [Range(0f, 1f)] public float constantTrauma = 0.7f; // try 0.7 - 1.0

    bool active = false;
    Coroutine shakeRoutine;

    public void StartStress()
    {
        if (active) return;
        active = true;

        // Loop audio
        if (audioSource && ringingLoop)
        {
            audioSource.clip = ringingLoop;
            audioSource.loop = true;
            audioSource.volume = volume;
            audioSource.Play();
        }

        // Start continuous shake
        if (cameraShake != null)
        {
            if (shakeRoutine != null) StopCoroutine(shakeRoutine);
            shakeRoutine = StartCoroutine(ContinuousShake());
        }
        else
        {
            Debug.LogWarning("StressEffectController: cameraShake is NULL (assign it in Inspector).");
        }
    }

    public void StopStress(float fadeOutTime = 0.8f)
    {
        if (!active) return;
        active = false;

        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeRoutine = null;
        }

        if (cameraShake != null)
            cameraShake.ResetShake();

        if (audioSource != null && audioSource.isPlaying)
            StartCoroutine(FadeOutAndStop(fadeOutTime));
    }

    IEnumerator ContinuousShake()
    {
        while (active)
        {
            // 🔥 Force shake to stay strong (no decay issue)
            cameraShake.SetTrauma(constantTrauma);
            yield return null;
        }
    }

    IEnumerator FadeOutAndStop(float fadeTime)
    {
        float startVol = audioSource.volume;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.0001f, fadeTime);
            audioSource.volume = Mathf.Lerp(startVol, 0f, t);
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = startVol;
    }
}
