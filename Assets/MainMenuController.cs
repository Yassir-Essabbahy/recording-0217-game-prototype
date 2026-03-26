using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string beelzebubSceneName = "Beelzebub";
    
    [Header("Audio")]
    [SerializeField] private AudioSource hoverSound;
    [SerializeField] private AudioSource clickSound;

    private UIDocument uiDocument;
    private VisualElement sceneBeelzebub;
    private VisualElement sceneTwo;
    private VisualElement sceneThree;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        
        if (uiDocument != null)
        {
            var root = uiDocument.rootVisualElement;
            
            // Get scene cards
            sceneBeelzebub = root.Q<VisualElement>("SceneBeelzebub");
            sceneTwo = root.Q<VisualElement>("SceneTwo");
            sceneThree = root.Q<VisualElement>("SceneThree");
            
            // Register click events
            if (sceneBeelzebub != null)
            {
                sceneBeelzebub.RegisterCallback<ClickEvent>(evt => OnBeelzebubClicked());
                sceneBeelzebub.RegisterCallback<MouseEnterEvent>(evt => OnCardHover());
            }
            
            if (sceneTwo != null)
            {
                sceneTwo.RegisterCallback<ClickEvent>(evt => OnLockedSceneClicked());
                sceneTwo.RegisterCallback<MouseEnterEvent>(evt => OnLockedCardHover());
            }
            
            if (sceneThree != null)
            {
                sceneThree.RegisterCallback<ClickEvent>(evt => OnLockedSceneClicked());
                sceneThree.RegisterCallback<MouseEnterEvent>(evt => OnLockedCardHover());
            }
        }
    }

    private void Update()
    {
        // ESC to quit
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }

    private void OnBeelzebubClicked()
    {
        if (clickSound != null)
            clickSound.Play();
        
        Debug.Log("Loading Beelzebub scene...");
        
        // Add a small delay for the click sound
        Invoke(nameof(LoadBeelzebubScene), 0.2f);
    }

    private void LoadBeelzebubScene()
    {
        SceneManager.LoadScene(beelzebubSceneName);
    }

    private void OnLockedSceneClicked()
    {
        // Play a different sound or show a message
        Debug.Log("This memory is not yet available...");
    }

    private void OnCardHover()
    {
        if (hoverSound != null)
            hoverSound.Play();
    }

    private void OnLockedCardHover()
    {
        // Could play a different hover sound for locked cards
        if (hoverSound != null)
            hoverSound.pitch = 0.8f;
        if (hoverSound != null)
            hoverSound.Play();
        if (hoverSound != null)
            hoverSound.pitch = 1f;
    }
}