using UnityEngine;

public class DoorCloseTrigger : MonoBehaviour
{
    [Header("Door Reference")]
    public Door door;          // جرّ Door.cs هنا

    [Header("Settings")]
    public bool closeOnce = true; // يسد غير مرة وحدة

    private bool used = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (closeOnce && used) return;

        used = true;

        if (door != null)
        {
            door.ForceClose(); // ✅ يسد الباب من بعد ما يدوز اللاعب
        }
        else
        {
            Debug.LogWarning("DoorCloseTrigger: Door is NOT assigned!");
        }
    }
}
