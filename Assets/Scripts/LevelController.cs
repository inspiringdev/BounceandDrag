using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

/// <summary>
/// Manages individual level gameplay, completion detection, and UI
/// Add this script to each level scene
/// </summary>
public class LevelController : MonoBehaviour
{
    [SerializeField] private int levelNumber = 1;
    [SerializeField] private Transform finishLine; // Assign the FinishLine object here

    // UI Elements
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private GameObject levelCompletePanel;

    private bool isLevelComplete = false;
    private Rigidbody ballRigidbody;

    private void Start()
    {
        // Find the ball (Ball object in your scene)
        GameObject ballObject = GameObject.Find("Ball");
        if (ballObject != null)
        {
            ballRigidbody = ballObject.GetComponent<Rigidbody>();
        }

        // Update level text
        if (levelText != null)
            levelText.text = $"Level {levelNumber}";

        // Setup UI buttons
        if (retryButton != null)
            retryButton.onClick.AddListener(OnRetryClicked);

        if (nextButton != null)
            nextButton.onClick.AddListener(OnNextClicked);

        // Hide completion panel initially
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        Debug.Log($"Level {levelNumber} Started");
    }

    private void OnTriggerEnter(Collider collision)
    {
        // Check if the ball reached the finish line
        if (collision.CompareTag("Ball") && !isLevelComplete)
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        isLevelComplete = true;
        Debug.Log($"Level {levelNumber} Completed!");
        
        // 1. STOP ALL ANIMATIONS to prevent the null reference error
        DOTween.KillAll(); 

        // Show completion panel
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);

        // Stop the ball
        if (ballRigidbody != null)
        {
            ballRigidbody.linearVelocity = Vector3.zero;
            ballRigidbody.angularVelocity = Vector3.zero;
            ballRigidbody.isKinematic = true;
        }

        // Notify the scene manager
        GameSceneManager.Instance.LevelCompleted();
    }

    private void OnRetryClicked()
    {
        Debug.Log($"Retrying Level {levelNumber}");
        GameSceneManager.Instance.RetryLevel();
    }

    private void OnNextClicked()
    {
        Debug.Log($"Moving to next level from Level {levelNumber}");
        GameSceneManager.Instance.LevelCompleted();
    }

    private void OnDestroy()
    {
        // Cleanup button listeners
        if (retryButton != null)
            retryButton.onClick.RemoveListener(OnRetryClicked);

        if (nextButton != null)
            nextButton.onClick.RemoveListener(OnNextClicked);
    }
}
