using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class StoryItem25D : MonoBehaviour
{
    [Header("Settings")]
    public string itemName = "Strange Letter";
    [SerializeField] private float pickupDuration = 0.4f;
    [SerializeField] private AudioClip rustleSound;

    [Header("Visual Feedback")]
    [Tooltip("The UI Prompt object (e.g., a small 'E' sprite)")]
    [SerializeField] private GameObject interactionPrompt; 
    [Tooltip("How high the object floats when you get close")]
    [SerializeField] private float hoverHeight = 0.2f;

    private bool isPlayerInRange = false;
    private bool isPickedUp = false;
    private Transform playerTransform;
    private Vector3 originalPos;

    void Start()
    {
        // 1. Setup the trigger automatically
        SphereCollider col = GetComponent<SphereCollider>();
        col.isTrigger = true;
        if(col.radius < 0.5f) col.radius = 1.5f; // Ensure it's big enough to walk into

        // 2. Hide prompt initially
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }

        originalPos = transform.position;
    }

    void Update()
    {
        if (isPickedUp) return;

        // --- Proximity Logic ---
        if (isPlayerInRange)
        {
            // 1. Cool Effect: The object floats up gently when you are close
            // This is "Little Nightmares" style - the world reacts to you.
            Vector3 hoverPos = originalPos + new Vector3(0, hoverHeight, 0);
            transform.position = Vector3.Lerp(transform.position, hoverPos, Time.deltaTime * 5f);

            // 2. Input Check
            if (Input.GetKeyDown(KeyCode.E))
            {
                StartCoroutine(PickupSequence());
            }
        }
        else
        {
            // Return to table if player walks away
            transform.position = Vector3.Lerp(transform.position, originalPos, Time.deltaTime * 5f);
        }
    }

    // --- Trigger Detection ---
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            playerTransform = other.transform;
            if (interactionPrompt != null) interactionPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (interactionPrompt != null) interactionPrompt.SetActive(false);
        }
    }

    // --- The "Cool" Pickup Animation ---
    private System.Collections.IEnumerator PickupSequence()
    {
        isPickedUp = true;
        
        // Hide prompt immediately
        if (interactionPrompt != null) interactionPrompt.SetActive(false);

        // Play sound
        if (rustleSound != null) AudioSource.PlayClipAtPoint(rustleSound, transform.position);

        float timer = 0f;
        Vector3 startPos = transform.position;
        Vector3 startScale = transform.localScale;

        // Loop to make the object fly toward the player
        while (timer < pickupDuration)
        {
            timer += Time.deltaTime;
            float t = timer / pickupDuration;

            // Move object to player's center (approx 1 unit up from feet)
            Vector3 target = playerTransform.position + Vector3.up * 1.0f;
            
            transform.position = Vector3.Lerp(startPos, target, t * t); // Accelerate into player
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t); // Shrink away

            yield return null;
        }

        Debug.Log("Collected: " + itemName);
        Destroy(gameObject);
    }
}