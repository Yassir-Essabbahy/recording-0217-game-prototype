using UnityEngine;

public class UISounds : MonoBehaviour
{
    public AudioClip clickSound;
    public AudioClip doubleClickSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayClick() => PlaySound(clickSound);
    public void PlayDoubleClick() => PlaySound(doubleClickSound);

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip);
    }
}
