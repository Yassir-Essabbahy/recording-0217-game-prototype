using UnityEngine;

public class DoorOpenWithWhisper : MonoBehaviour
{
    [Header("Door")]
    public Transform door;          // الباب نفسه
    public float openAngle = 90f;   // زاوية الفتح
    public float openSpeed = 2f;

    [Header("Sound")]
    public AudioSource whisperSource;
    public AudioClip whisperClip;

    private bool opened = false;
    private Quaternion closedRot;
    private Quaternion openRot;

    void Start()
    {
        closedRot = door.localRotation;
        openRot = Quaternion.Euler(0, openAngle, 0) * closedRot;
    }

    void OnTriggerEnter(Collider other)
    {
        if (opened) return;

        if (other.CompareTag("Player"))
        {
            opened = true;

            // تشغيل الصوت
            whisperSource.clip = whisperClip;
            whisperSource.Play();

            // فتح الباب
            StartCoroutine(OpenDoor());
        }
    }

    System.Collections.IEnumerator OpenDoor()
    {
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * openSpeed;
            door.localRotation = Quaternion.Slerp(closedRot, openRot, t);
            yield return null;
        }
    }
}
