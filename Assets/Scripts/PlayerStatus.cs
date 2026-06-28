using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStatus : MonoBehaviour
{

    public GameObject RestartMenu;
    public GameObject FinishMenu;
    private Rigidbody _rb;

    [SerializeField] private AudioSource _Trapsource;
    [SerializeField] private AudioClip  _Trapclip;

    [SerializeField] private AudioSource _Winsource;
    [SerializeField] private AudioClip  _Winclip;


    private void Start() {
        _rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision other) {
        if(other.gameObject.CompareTag("Trap")){
            _rb.isKinematic = true;
            _Trapsource.PlayOneShot(_Trapclip);
            RestartMenu.SetActive(true);

        }
        else if(other.gameObject.CompareTag("FinishLine")){
            _Winsource.PlayOneShot(_Winclip);
            FinishMenu.SetActive(true);
            _rb.isKinematic = true;
            
            // Call LevelCompleted from GameSceneManager
            // This will automatically load the next level or return to dashboard
            StartCoroutine(CompleteLevelWithDelay(4f));
        }
    }

    public void RestartLevel(){
        // Use GameSceneManager if available, otherwise fallback to SceneManager
        if (GameSceneManager.Instance != null)
        {
            GameSceneManager.Instance.RetryLevel();
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void NextLevel(){
        // Use GameSceneManager for better control
        if (GameSceneManager.Instance != null)
        {
            GameSceneManager.Instance.LevelCompleted();
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void GoToDashboard(){
        // New method to return to dashboard from any level
        if (GameSceneManager.Instance != null)
        {
            GameSceneManager.Instance.LoadDashboard();
        }
        else
        {
            SceneManager.LoadScene("Dashboard");
        }
    }

    public void Exit(){
        Application.Quit();
    }

    // Helper coroutine to add delay before transitioning
    private IEnumerator CompleteLevelWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (GameSceneManager.Instance != null)
        {
            GameSceneManager.Instance.LevelCompleted();
        }
    }
}