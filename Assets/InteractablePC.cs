using UnityEngine;
using UnityEngine.SceneManagement;

public class InteractablePC : MonoBehaviour
{
    [Header("UI Hint")]
    public GameObject hintUI;          // Assign the HintPanel (child of Canvas)

    [Header("Scene")]
    public string sceneToLoad = "Beelzebub";

    [Header("Interaction Settings")]
    public float interactDistance = 3f; // optional, if using distance check instead of trigger

    private bool playerNearby = false;

    void Start()
    {
        // Make sure hint is hidden at start
        if (hintUI) hintUI.SetActive(false);
    }

    // Using trigger collider for proximity detection
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            // Show the hint
            if (hintUI) hintUI.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            // Hide the hint
            if (hintUI) hintUI.SetActive(false);
        }
    }

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            // Hide hint immediately
            if (hintUI) hintUI.SetActive(false);

            // Unlock and show mouse cursor for the OS scene
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Load the OS scene
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
