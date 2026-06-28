using UnityEngine;

public class UIClickSound : MonoBehaviour
{
    [SerializeField] private AudioClip clickSound;

    public void PlayClick()
    {
        if (clickSound != null)
        {
            // Creates a temporary invisible speaker to play the sound
            GameObject soundObj = new GameObject("TempClickSound");
            AudioSource source = soundObj.AddComponent<AudioSource>();
            
            source.spatialBlend = 0f; // Forces 2D sound so it is loud and clear
            source.PlayOneShot(clickSound);
            
            // Keeps the sound alive while the scene reloads, then deletes it when finished!
            DontDestroyOnLoad(soundObj);
            Destroy(soundObj, clickSound.length);
        }
    }
}