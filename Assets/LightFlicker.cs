using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public Light lightSource;
    public float minIntensity = 0.8f;
    public float maxIntensity = 1.2f;
    public float speed = 10f;

    void Update()
    {
        lightSource.intensity = Mathf.Lerp(
            minIntensity,
            maxIntensity,
            Mathf.PerlinNoise(Time.time * speed, 0f)
        );
    }
}
