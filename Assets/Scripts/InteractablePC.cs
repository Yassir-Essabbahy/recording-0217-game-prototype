using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem; // هاد السطر ضروري

public class InteractablePC : MonoBehaviour
{
    [Header("Interact (New Input System)")]
    // عوض KeyCode، درنا InputAction باش تقبل الكيبورد أو المانيطا
    public InputAction interactAction; 

    [Header("UI Hint")]
    public GameObject hintUI;          // Assign the HintPanel (child of Canvas)

    [Header("Scene")]
    public string sceneToLoad = "Beelzebub";

    [Header("Interaction Settings")]
    public float interactDistance = 3f; // optional, if using distance check instead of trigger

    private bool playerNearby = false;

    // ضروري نفعلو الأكشن ملي يبدا السكربت
    private void OnEnable()
    {
        interactAction.Enable();
    }

    // وضروري نحبسوه ملي يطفى الكائن
    private void OnDisable()
    {
        interactAction.Disable();
    }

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
        // هنا فين كاين التغيير: WasPressedThisFrame عوض Input.GetKeyDown
        if (playerNearby && interactAction.WasPressedThisFrame())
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