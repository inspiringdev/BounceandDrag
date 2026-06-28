using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Handles Dashboard/Main Menu UI and navigation
/// </summary>
public class DashboardUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button dragModeButton;
    [SerializeField] private Button bounceModeButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    private void OnEnable()
    {
        // Subscribe to button clicks
        if (playButton != null)
            playButton.onClick.AddListener(OnPlayClicked);

        if (dragModeButton != null)
            dragModeButton.onClick.AddListener(OnDragModeClicked);

        if (bounceModeButton != null)
            bounceModeButton.onClick.AddListener(OnBounceModeClicked);

        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitClicked);
    }

    private void OnDisable()
    {
        // Unsubscribe from button clicks
        if (playButton != null)
            playButton.onClick.RemoveListener(OnPlayClicked);

        if (dragModeButton != null)
            dragModeButton.onClick.RemoveListener(OnDragModeClicked);

        if (bounceModeButton != null)
            bounceModeButton.onClick.RemoveListener(OnBounceModeClicked);

        if (quitButton != null)
            quitButton.onClick.RemoveListener(OnQuitClicked);
    }

    private void Start()
    {
        // Update UI text
        if (titleText != null)
            titleText.text = "Helix Jump";

        if (descriptionText != null)
            descriptionText.text = "Choose your game mode!\nBounce Mode or Drag Mode";
    }

    /// <summary>
    /// Play button - defaults to Level 1
    /// </summary>
    private void OnPlayClicked()
    {
        Debug.Log("Play button clicked - Starting Level 1");
        GameSceneManager.Instance.StartGame();
    }

    /// <summary>
    /// Drag Mode button - starts Drag Mode at Level 1
    /// </summary>
    private void OnDragModeClicked()
    {
        Debug.Log("Drag Mode button clicked - Loading DragMode");
        GameSceneManager.Instance.LoadDragMode();
    }

    /// <summary>
    /// Bounce Mode button - starts Bounce Mode at Level 1
    /// </summary>
    private void OnBounceModeClicked()
    {
        Debug.Log("Bounce Mode button clicked - Loading BounceMode");
        GameSceneManager.Instance.LoadBounceMode();
    }

    /// <summary>
    /// Quit button - exits game
    /// </summary>
    private void OnQuitClicked()
    {
        Debug.Log("Quit button clicked");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}