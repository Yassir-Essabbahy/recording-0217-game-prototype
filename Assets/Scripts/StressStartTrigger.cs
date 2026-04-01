using UnityEngine;
using System.Collections;

public class StressStartTrigger : MonoBehaviour
{
    [Header("Stress Controller")]
    public StressEffectController stressController;

    [Header("Room Switch")]
    public GameObject dirtyRoom;
    public GameObject nextRoomToEnable;

    [Header("Music Sequence")]
    public AudioSource musicSource;
    public AudioClip firstClip;
    public AudioClip secondClip;

    [Header("Optional Fade Between")]
    public bool fadeBetween = false;
    public float musicFadeDuration = 1.5f;

    public bool playOnce = true;
    private bool used = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (playOnce && used) return;
        used = true;

        if (stressController != null)
            stressController.StartStress();

        if (nextRoomToEnable != null)
            nextRoomToEnable.SetActive(true);

        if (musicSource == null || firstClip == null || secondClip == null)
        {
            Debug.LogWarning("StressStartTrigger: Assign musicSource + firstClip + secondClip!");
            return;
        }

        // مهم: رجّع الفوليوم
        musicSource.mute = false;
        musicSource.volume = 1f;

        StartCoroutine(PlayTwoSoundsThenDisableRoom());
    }

    private IEnumerator PlayTwoSoundsThenDisableRoom()
    {
        // 1) play first
        musicSource.Stop();
        musicSource.clip = firstClip;
        musicSource.loop = false;
        musicSource.Play();

        // wait until finished
        yield return new WaitUntil(() => !musicSource.isPlaying);

        // optional fade between (small fade-out then restore)
        if (fadeBetween)
        {
            yield return StartCoroutine(FadeOutAudio(musicSource, musicFadeDuration));
            musicSource.volume = 1f; // رجّع الصوت قبل الثاني
        }

        // 2) play second
        musicSource.Stop();
        musicSource.clip = secondClip;
        musicSource.loop = false;
        musicSource.Play();

        // دابا تقدر تطفي DirtyRoom بلا ما تقتل الصوت الأول قبل ما يسالي
        if (dirtyRoom != null)
            dirtyRoom.SetActive(false);
    }

    private IEnumerator FadeOutAudio(AudioSource source, float duration)
    {
        float startVolume = source.volume;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, 0f, t / duration);
            yield return null;
        }

        source.volume = 0f;
        source.Stop();
    }
}
