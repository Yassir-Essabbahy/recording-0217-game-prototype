using UnityEngine;

public class LightTrigger : MonoBehaviour
{
    [Header("Light")]
    public GameObject lightObject;   // Light GameObject (inactive at start)
    public Light targetLight;
    public float targetIntensity = 1.5f;

    [Header("Extra Object")]
    public GameObject objectToActivate; // 👈 NEW (graffiti, text, door msg, etc.)

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip lightOnSfx;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;

        // 🔊 Sound
        if (audioSource && lightOnSfx)
            audioSource.PlayOneShot(lightOnSfx);

        // 💡 Turn on light object
        if (lightObject != null)
            lightObject.SetActive(true);

        if (targetLight != null)
        {
            targetLight.enabled = true;
            targetLight.intensity = targetIntensity;
        }

        // 👁️ Activate extra object
        if (objectToActivate != null)
            objectToActivate.SetActive(true);
    }
}
