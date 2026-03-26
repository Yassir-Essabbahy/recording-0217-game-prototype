using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [Header("Drag these from Hierarchy")]
    public GameObject menuUI;     // MenuUI
    public GameObject escPanel;   // Esc
    public GameObject controlsUI; // Controls (Image GameObject)

    private bool paused = false;

    void Start()
    {
        menuUI.SetActive(false);
        if (controlsUI) controlsUI.SetActive(false);

        ResumeGame(); // just in case
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (paused) CloseMenu();
            else OpenMenu();
        }
    }

    public void OpenMenu()
    {
        paused = true;
        menuUI.SetActive(true);
        escPanel.SetActive(true);
        if (controlsUI) controlsUI.SetActive(false);

        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void CloseMenu()
    {
        paused = false;
        if (controlsUI) controlsUI.SetActive(false);
        menuUI.SetActive(false);

        ResumeGame();
    }

    // Your "Controls" button/page
    public void ShowControls()
    {
        if (controlsUI) controlsUI.SetActive(true);
    }

    // Your "Close" button inside settings
    public void HideControls()
    {
        if (controlsUI) controlsUI.SetActive(false);
    }

    // Your "Exit" button
    public void ExitGame()
    {
        Application.Quit();
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
