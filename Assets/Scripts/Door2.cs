using UnityEngine;

public class Door2 : MonoBehaviour
{
    [Header("Interact")]
    public KeyCode interactKey = KeyCode.E;
    public GameObject hintUI; // optional: "Press E" (can be null)

    [Header("Switch Rooms")]
    public GameObject cleanRoom; // drag CleanRoom here
    public GameObject hallway;   // drag Hallway here (can start inactive)

    [Header("Optional SFX")]
    public AudioSource audioSource;
    public AudioClip doorSfx;

    private bool playerInside = false;
    private bool used = false;

    void Start()
    {
        if (hintUI) hintUI.SetActive(false);
    }

    void Update()
    {
        if (used) return;

        if (playerInside && Input.GetKeyDown(interactKey))
        {
            ActivateHallway();
        }
    }

    private void ActivateHallway()
    {
        used = true;

        // Make sure hallway is NOT a child of cleanRoom, otherwise it will turn off too.
        if (hallway && hallway.transform.IsChildOf(cleanRoom != null ? cleanRoom.transform : null))
        {
            Debug.LogWarning("Hallway is a child of CleanRoom. Move Hallway out in the Hierarchy (make it a root object).");
        }

        if (audioSource && doorSfx) audioSource.PlayOneShot(doorSfx);

        if (hallway) hallway.SetActive(true);
        if (cleanRoom) cleanRoom.SetActive(false);

        if (hintUI) hintUI.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = true;
        if (hintUI) hintUI.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = false;
        if (hintUI) hintUI.SetActive(false);
    }
}
