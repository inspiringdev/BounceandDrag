using UnityEngine;
using TMPro;

public class CountPoint : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _PointsText;
    
    // Total points saved from previously completed levels
    public static int BankedPoints = 0; 
    
    // Points earned in the current scene attempt
    private int _currentLevelPoints = 0; 

    [SerializeField] private AudioSource _Ringsource;
    [SerializeField] private AudioClip _Ringclip;

    private void Start() 
    {
        // Reset temporary points on every scene load/restart
        _currentLevelPoints = 0;
        UpdateUI();
    }

    private void OnTriggerEnter(Collider other) 
    {
        if(other.gameObject.CompareTag("Invisible"))
        {
            _currentLevelPoints += 5;
            _Ringsource.PlayOneShot(_Ringclip);
            UpdateUI();
        }
    }

    private void UpdateUI() 
    {
        // UI always displays the sum of finished levels + current progress
        _PointsText.text = (BankedPoints + _currentLevelPoints).ToString();
    }

    // Call this method ONLY when the level is successfully finished
    public void SavePoints()
    {
        BankedPoints += _currentLevelPoints;
    }
}