using UnityEngine;
using System.Collections;

public class PictureFrameTrigger_TwoStages : MonoBehaviour
{
    [Header("UI")]
    public GameObject hintUI;
    public GameObject imagePanel;

    [Header("Stage 1 Switch")]
    public GameObject CouloirClean;   // يطفيها فالمرة 1
    public GameObject DirtyRoom;      // يشعلها فالمرة 1

    [Header("Stage 2 Switch")]
    public GameObject CleanRoom;      // يطفيها فالمرة 2
    public GameObject Hallway;        // يشعلها فالمرة 2

    [Header("Optional: Doors to open after switch")]
    public Door dirtyRoomDoor;        // (اختياري) Door.cs ديال باب DirtyRoom إذا بغيتي يفتح
    public Door hallwayDoor;          // (اختياري) Door.cs ديال باب Hallway إذا بغيتي يفتح

    [Header("Debug")]
    public int stage = 0; // 0 = next is stage1, 1 = next is stage2

    private bool playerInside = false;
    private bool imageOpened = false;

    void Start()
    {
        if (hintUI) hintUI.SetActive(false);
        if (imagePanel) imagePanel.SetActive(false);
    }

    void Update()
    {
        if (playerInside && !imageOpened && Input.GetKeyDown(KeyCode.E))
            OpenImage();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = true;
        if (hintUI) hintUI.SetActive(true);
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

    // اربطها مع زر Close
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

        // ✅ Stage 1
        if (stage == 0)
        {
            Debug.Log("Stage 1: CouloirClean OFF -> DirtyRoom ON ✅");

            if (DirtyRoom) DirtyRoom.SetActive(true);
            yield return null; // فريم باش يتفعل مزيان
            if (CouloirClean) CouloirClean.SetActive(false);

            // (اختياري) فتح باب DirtyRoom
            if (dirtyRoomDoor != null)
                dirtyRoomDoor.TriggerDoorBackward();

            stage = 1;
            yield break;
        }

        // ✅ Stage 2
        if (stage == 1)
        {
            Debug.Log("Stage 2: CleanRoom OFF -> Hallway ON ✅");

            if (Hallway) Hallway.SetActive(true);
            yield return null;
            if (CleanRoom) CleanRoom.SetActive(false);

            // (اختياري) فتح باب Hallway
            if (hallwayDoor != null)
                hallwayDoor.TriggerDoorBackward();

            stage = 2; // خلاص (إلى بغيتي تعاود دير stage=0)
            yield break;
        }

        Debug.Log("No more stages. stage=" + stage);
    }
}
