using UnityEngine;
using System.Collections;

public class SoundTrigger : MonoBehaviour
{
    [Header("Sound (This Room)")]
    public AudioClip soundClip;
    public float volume = 1f;
    public bool loop = false;

    [Header("Previous Room Ambient")]
    public AudioSource previousAmbient;   // 🔥 صوت الغرفة السابقة
    public float fadeOutDuration = 2f;

    [Header("Settings")]
    public bool playOnce = true;

    private bool used = false;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = volume;
        audioSource.loop = loop;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (playOnce && used) return;

        used = true;

        // ▶️ شغّل صوت الغرفة الحالية
        if (soundClip != null)
        {
            audioSource.clip = soundClip;
            audioSource.volume = volume;
            audioSource.Play();
        }

        // 🔻 طفي تدريجياً صوت الغرفة السابقة
        if (previousAmbient != null && previousAmbient.isPlaying)
        {
            StartCoroutine(FadeOutOtherSound(previousAmbient));
        }
    }

    private IEnumerator FadeOutOtherSound(AudioSource source)
    {
        float startVolume = source.volume;
        float t = 0f;

        while (t < fadeOutDuration)
        {
            t += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, 0f, t / fadeOutDuration);
            yield return null;
        }

        source.Stop();
        source.volume = startVolume; // نرجعو الصوت الأصلي
    }
}
