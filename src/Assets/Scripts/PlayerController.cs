using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float Force;
    public GameObject ShieldVisual;

    private Rigidbody2D rb;
    private GameController gc;
    private SpriteRenderer playerSpriteRenderer;
    private AudioSource audioSource;
    private AudioClip flapSound;
    private AudioClip coinSound;
    private AudioClip shieldSound;
    private float lastFlapSoundTime = 0f;

    private bool hasShield = false;
    private float invulnerabilityTimer = 0f;
    private float blinkTimer = 0f;
    private bool blinkState = true;

    public bool IsInvulnerable
    {
        get { return invulnerabilityTimer > 0f; }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gc = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameController>();

        // Cache the player's main visual sprite renderer robustly
        Transform circleTransform = transform.Find("Circle");
        if (circleTransform != null)
        {
            playerSpriteRenderer = circleTransform.GetComponent<SpriteRenderer>();
        }
        else
        {
            playerSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        // Initialize AudioSource dynamically
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        audioSource.loop = false;

        // Load sounds from Resources
        flapSound = Resources.Load<AudioClip>("swoosh-sound-effects");
        coinSound = Resources.Load<AudioClip>("coin");
        shieldSound = Resources.Load<AudioClip>("shield");
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Flap();
        }

        // Handle invulnerability recovery timer
        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;

            // Handle player blinking feedback
            blinkTimer += Time.deltaTime;
            if (blinkTimer >= 0.15f)
            {
                blinkTimer = 0f;
                blinkState = !blinkState;
                if (playerSpriteRenderer != null)
                {
                    playerSpriteRenderer.enabled = blinkState;
                }
            }

            if (invulnerabilityTimer <= 0f)
            {
                // Ensure player is fully visible when invulnerability ends
                if (playerSpriteRenderer != null)
                {
                    playerSpriteRenderer.enabled = true;
                }

                // Check if player ended invulnerability still inside an obstacle
                if (CheckObstacleOverlap())
                {
                    Debug.Log("[TIPTOP DEBUG] Player invulnerability ended while still overlapping with an obstacle! Game Over!");
                    gc.GameOver();
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            HandleObstacleCollision();
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            HandleObstacleCollision();
        }
    }

    private void HandleObstacleCollision()
    {
        if (IsInvulnerable)
        {
            Debug.Log("[TIPTOP DEBUG] Player hit obstacle but is INVULNERABLE.");
            return;
        }

        if (hasShield)
        {
            Debug.Log("[TIPTOP DEBUG] Player hit obstacle with SHIELD active! Shield absorbed collision.");
            DeactivateShield();
            
            // Trigger 1.5 seconds of invulnerability recovery window
            invulnerabilityTimer = 1.5f;
        }
        else
        {
            Debug.Log("[TIPTOP DEBUG] Player hit obstacle with no shield. Game Over!");
            gc.GameOver();
        }
    }

    public void Flap()
    {
        if (GameController.IsGameOver) return;
        rb.AddForce(Vector2.up * Force);

        // Prevent excessive overlapping if player taps extremely fast (e.g. less than 0.1s gap)
        if (Time.time - lastFlapSoundTime >= 0.1f)
        {
            PlaySoundEffect(flapSound);
            lastFlapSoundTime = Time.time;
        }
    }

    public void ActivateShield()
    {
        hasShield = true;
        if (ShieldVisual != null)
        {
            ShieldVisual.SetActive(true);
        }
        Debug.Log("[TIPTOP DEBUG] Shield activated.");
        PlaySoundEffect(shieldSound);
    }

    public void DeactivateShield()
    {
        hasShield = false;
        if (ShieldVisual != null)
        {
            ShieldVisual.SetActive(false);
        }
    }

    public void PlayCoinSound()
    {
        PlaySoundEffect(coinSound);
    }

    private void PlaySoundEffect(AudioClip clip)
    {
        if (PlayerPrefs.GetInt(MainController.Prefs_Sounds_Key, MainController.Prefs_Sounds_DefaultValue) == 1)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
    }

    private bool CheckObstacleOverlap()
    {
        // Check if player is overlapping with any obstacle
        // Using player collider radius of 0.25f
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, 0.25f);
        foreach (var col in hitColliders)
        {
            if (col.CompareTag("Obstacle"))
            {
                return true;
            }
        }
        return false;
    }
}
