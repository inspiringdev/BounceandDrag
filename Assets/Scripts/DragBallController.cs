using UnityEngine;
using UnityEngine.InputSystem;

public class DragBallController : MonoBehaviour
{
    [Header("Physics Settings")]
    [SerializeField] private float bounceForce = 6f;
    [SerializeField] private float smashSpeed = -8f; 
    [SerializeField] private float autoRotateSpeed = 45f; 
    
    [Header("Sounds")]
    [SerializeField] private AudioClip bounceSound;
    [SerializeField] private AudioClip smashSound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioClip winSound;
    
    [Header("References")]
    [SerializeField] private Transform helixCylinder;
    [SerializeField] private DragGameManager gameManager;
    
    private Rigidbody rb;
    private AudioSource audioSource;
    private Vector3 startPosition;
    private bool isGameActive = true;
    private bool isSmashing = false;
    private float nextSmashTime = 0f;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Grab the AudioSource component
        audioSource = GetComponent<AudioSource>();
        if(audioSource == null) 
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        startPosition = transform.position;
        rb.useGravity = false;
        rb.isKinematic = true;
        Invoke("EnablePhysics", 0.5f); 
    }
    
    void EnablePhysics()
    {
        rb.isKinematic = false;
        rb.useGravity = true;
    }

    void Update()
    {
        if (!isGameActive) return;

        helixCylinder.Rotate(0, autoRotateSpeed * Time.deltaTime, 0);

        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            isSmashing = true;
            // The ball will now smoothly and continuously drill downward!
            rb.linearVelocity = new Vector3(0, smashSpeed, 0); 
        }
        else
        {
            isSmashing = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isGameActive) return;

        if (collision.gameObject.CompareTag("Finish"))
        {
            isGameActive = false;             
            rb.linearVelocity = Vector3.zero; 
            rb.isKinematic = true;    
            
            // Play Win Sound
            if(winSound != null) audioSource.PlayOneShot(winSound);
            
            gameManager.ShowLevelComplete(); // FIXED parameter mismatch
            return;                           
        }
        
        if (collision.gameObject.CompareTag("Platform"))
        {
            rb.WakeUp();
            Platform clickedPlatform = collision.gameObject.GetComponentInParent<Platform>();
            
            if (clickedPlatform != null)
            {
                if (clickedPlatform.IsHazard && isSmashing)
                {
                    GameOver();
                }
                else if (!clickedPlatform.IsHazard) 
                {
                    if (isSmashing)
                    {
                        SmashRing(clickedPlatform.transform.position.y);
                    }
                    else
                    {
                        // Play Bounce Sound
                        if(bounceSound != null) audioSource.PlayOneShot(bounceSound);
                        
                        rb.linearVelocity = Vector3.zero; 
                        rb.AddForce(Vector3.up * bounceForce, ForceMode.Impulse);
                    }
                }
            }
        }
    }

    private void SmashRing(float hitHeight)
    {
        int destroyedCount = 0;
        foreach (Transform piece in helixCylinder)
        {
            if (piece.GetComponent<Platform>() != null && Mathf.Abs(piece.position.y - hitHeight) < 0.1f && piece.gameObject.activeSelf)
            {
                piece.gameObject.SetActive(false);
                destroyedCount++;
            }
        }
        
        // Play Smash Sound
        if(smashSound != null && destroyedCount > 0) audioSource.PlayOneShot(smashSound);
        
        // FIXED Double Counting: Only add the blocks destroyed THIS smash
        gameManager.AddScore(destroyedCount); 
        
    }
    
    void GameOver()
    {
        isGameActive = false;
        rb.linearVelocity = Vector3.zero;
        
        // Play Game Over Sound
        if(gameOverSound != null) audioSource.PlayOneShot(gameOverSound);
        
        gameManager.ShowGameOver();
    }
    
    public void ResetBall()
    {
        transform.position = startPosition;
        rb.linearVelocity = Vector3.zero;
        isGameActive = true;
        rb.isKinematic = false;
    }

    public void MoveToTop()
    {
        float highestY = -9999f;
        foreach (Transform piece in helixCylinder)
        {
            if (piece.gameObject.activeSelf && piece.position.y > highestY)
            {
                highestY = piece.position.y;
            }
        }
        Vector3 newPos = transform.position;
        newPos.y = highestY + 1.5f; 
        transform.position = newPos;
        startPosition = newPos; 
    }
    
    public void SetDifficultySpeed(int currentLevel)
    {
        // Automatically adjusts the rotation speed based on your difficulty tiers
        if (currentLevel <= 20)
        {
            autoRotateSpeed = 50f;
        }
        else if (currentLevel <= 40)
        {
            autoRotateSpeed = 100f;
        }
        else // Levels 41-50
        {
            autoRotateSpeed = 150f;
        }
    }
}