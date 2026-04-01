using UnityEngine;

public class CameraStressShake : MonoBehaviour
{
    public float maxPosition = 0.08f;
    public float maxRotation = 2.2f;
    public float frequency = 22f;
    public float traumaDecay = 1.2f;

    float trauma = 0f;
    Vector3 startLocalPos;
    Quaternion startLocalRot;

    void Awake()
    {
        startLocalPos = transform.localPosition;
        startLocalRot = transform.localRotation;
    }

    void LateUpdate()
    {
        trauma = Mathf.Max(0f, trauma - traumaDecay * Time.deltaTime);

        float shake = trauma * trauma;
        float t = Time.time * frequency;

        float nx = Mathf.PerlinNoise(0.12f, t) * 2f - 1f;
        float ny = Mathf.PerlinNoise(1.73f, t) * 2f - 1f;
        float nr = Mathf.PerlinNoise(2.91f, t) * 2f - 1f;

        Vector3 posOffset = new Vector3(nx, ny, 0f) * (maxPosition * shake);
        Vector3 rotOffset = new Vector3(-ny, nx, nr) * (maxRotation * shake);

        transform.localPosition = startLocalPos + posOffset;
        transform.localRotation = startLocalRot * Quaternion.Euler(rotOffset);
    }

    public void AddTrauma(float amount)
    {
        trauma = Mathf.Clamp01(trauma + amount);
    }

    public void SetTrauma(float value)
    {
        trauma = Mathf.Clamp01(value);
    }

    public void ResetShake()
    {
        trauma = 0f;
        transform.localPosition = startLocalPos;
        transform.localRotation = startLocalRot;
    }
}
