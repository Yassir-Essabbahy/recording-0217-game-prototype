using UnityEngine;
using System.Collections;

public class EarRingingTrigger : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;     // AudioSource on this trigger or on a manager
    public AudioClip ringingClip;       // your ear ringing sound
    [Range(0f, 1f)] public float volume = 0.9f;

    [Header("Behavior")]
    public bool playOnce = true;
    public bool loop = true;
    public float stopAfterSeconds = 3.5f;   // set 0 to never auto-stop
    public float fadeOutTime = 0.8f;

    [Header("Optional: Camera shake")]
    public CameraStressShake cameraShake;
    public float shakeTrauma = 0.7f;

    bool triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (playOnce && triggered) return;
        triggered = true;

        if (audioSource == null || ringingClip == null)
        {
            Debug.LogWarning("EarRingingTrigger: Missing audioSource or ringingClip.");
            return;
        }

        audioSource.clip = ringingClip;
        audioSource.loop = loop;
        audioSource.volume = volume;
        audioSource.Play();

        if (cameraShake != null)
            cameraShake.AddTrauma(shakeTrauma);

        if (stopAfterSeconds > 0f)
            StartCoroutine(StopWithFade(stopAfterSeconds, fadeOutTime));
    }

    IEnumerator StopWithFade(float delay, float fadeTime)
    {
        yield return new WaitForSeconds(delay);

        float startVol = audioSource.volume;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.0001f, fadeTime);
            audioSource.volume = Mathf.Lerp(startVol, 0f, t);
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = startVol; // reset for next time (if playOnce = false)
    }
}
