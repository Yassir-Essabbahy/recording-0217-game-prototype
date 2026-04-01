using UnityEngine;

public class StressStopTrigger : MonoBehaviour
{
    public StressEffectController stressController;
    public float fadeOutTime = 0.8f;
    public bool playOnce = true;

    bool used = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (playOnce && used) return;

        used = true;

        if (stressController != null)
            stressController.StopStress(fadeOutTime);
        else
            Debug.LogWarning("StressStopTrigger: stressController is NULL");
    }
}
