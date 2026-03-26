using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CRTFlicker : MonoBehaviour
{
    private Volume volume;
    private FilmGrain grain;

    void Start()
    {
        volume = FindObjectOfType<Volume>();
        volume.profile.TryGet(out grain);
    }

    void Update()
    {
        if (grain == null) return;

        grain.intensity.value = 0.35f + Mathf.Sin(Time.time * 35f) * 0.03f;
    }
}
