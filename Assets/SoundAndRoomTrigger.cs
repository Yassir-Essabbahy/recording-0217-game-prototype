using UnityEngine;

public class SoundAndRoomTrigger : MonoBehaviour
{
    [Header("Sound")]
    public AudioSource audioSource;   // جرّ AudioSource هنا
    public AudioClip clip;            // (اختياري) إلا بغيتي تبدّل الكليب
    public bool playOneShot = true;   // OneShot ولا Play()

    [Header("Room Switch")]
    public GameObject roomToEnable;   // Next room
    public GameObject roomToDisable;  // (اختياري) Room قديمة تطفى

    [Header("Settings")]
    public bool playOnce = true;
    private bool used = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (playOnce && used) return;
        used = true;

        // Enable next room
        if (roomToEnable != null) roomToEnable.SetActive(true);

        // Disable old room (optional)
        if (roomToDisable != null) roomToDisable.SetActive(false);

        // Play sound
        if (audioSource != null)
        {
            if (clip != null) audioSource.clip = clip;

            if (playOneShot && audioSource.clip != null)
                audioSource.PlayOneShot(audioSource.clip);
            else
                audioSource.Play();
        }
        else
        {
            Debug.LogWarning("SoundAndRoomTrigger: audioSource is NOT assigned!");
        }
    }
}
