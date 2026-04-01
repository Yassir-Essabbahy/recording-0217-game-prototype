using UnityEngine;
using UnityEngine.InputSystem;   

public class Door2 : MonoBehaviour
{
    [Header("Interact (New Input System)")]
    public InputAction interactAction; 
    public GameObject hintUI;

    [Header("Switch Rooms")]
    public GameObject cleanRoom;
    public GameObject hallway;

    [Header("Optional SFX")]
    public AudioSource audioSource;
    public AudioClip doorSfx;

    private bool playerInside = false;
    private bool used = false;

    private void OnEnable()
    {
        interactAction.Enable();
    }

    private void OnDisable()
    {
        interactAction.Disable();
    }

    void Start()
    {
        if (hintUI) hintUI.SetActive(false);
    }

    void Update()
    {
        if (used) return;

        if (playerInside && interactAction.WasPressedThisFrame())
        {
            ActivateHallway();
        }
    }

    private void ActivateHallway()
    {
        used = true;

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