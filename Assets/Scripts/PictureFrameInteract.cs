using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PictureFrameTrigger_TwoStages : MonoBehaviour
{
    [Header("Interact (New Input System)")]
    public InputAction interactAction; // open (E or X)
    public InputAction closeAction;    // close

    [Header("UI")]
    public GameObject hintUI;
    public GameObject imagePanel;

    [Header("Stage 1 Switch")]
    public GameObject CouloirClean;
    public GameObject DirtyRoom;

    [Header("Stage 2 Switch")]
    public GameObject CleanRoom;
    public GameObject Hallway;

    [Header("Optional: Doors to open after switch")]
    public Door dirtyRoomDoor;
    public Door hallwayDoor;

    [Header("Scene After Stage 2")]
    public string nextSceneName = "quit";
    public float loadDelay = 1f;

    [Header("Debug")]
    public int stage = 0;

    private bool playerInside = false;
    private bool imageOpened = false;
    private bool isLoadingScene = false;

    private void OnEnable()
    {
        interactAction.Enable();
        closeAction.Enable();
    }

    private void OnDisable()
    {
        interactAction.Disable();
        closeAction.Disable();
    }

    void Start()
    {
        if (hintUI) hintUI.SetActive(false);
        if (imagePanel) imagePanel.SetActive(false);
    }

    void Update()
    {
        if (isLoadingScene) return;

        if (playerInside && !imageOpened && interactAction.WasPressedThisFrame())
        {
            OpenImage();
        }

        if (imageOpened && closeAction.WasPressedThisFrame())
        {
            CloseImage();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = true;
        if (!imageOpened && hintUI) hintUI.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = false;
        if (hintUI) hintUI.SetActive(false);
    }

    void OpenImage()
    {
        imageOpened = true;

        if (hintUI) hintUI.SetActive(false);
        if (imagePanel) imagePanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void CloseImage()
    {
        StartCoroutine(CloseRoutine());
    }

    private IEnumerator CloseRoutine()
    {
        if (imagePanel) imagePanel.SetActive(false);

        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        imageOpened = false;

        if (stage == 0)
        {
            Debug.Log("Stage 1: CouloirClean OFF -> DirtyRoom ON");

            if (DirtyRoom) DirtyRoom.SetActive(true);
            yield return null;
            if (CouloirClean) CouloirClean.SetActive(false);

            if (dirtyRoomDoor != null)
                dirtyRoomDoor.TriggerDoorBackward();

            stage = 1;
            yield break;
        }

        if (stage == 1)
        {
            Debug.Log("Stage 2: CleanRoom OFF -> Hallway ON");

            if (Hallway) Hallway.SetActive(true);
            yield return null;
            if (CleanRoom) CleanRoom.SetActive(false);

            if (hallwayDoor != null)
                hallwayDoor.TriggerDoorBackward();

            stage = 2;

            Debug.Log("Stage 2 completed. Loading next scene: " + nextSceneName);
            isLoadingScene = true;

            yield return new WaitForSeconds(loadDelay);
            SceneManager.LoadScene(nextSceneName);

            yield break;
        }

        Debug.Log("No more stages. stage=" + stage);
    }
}