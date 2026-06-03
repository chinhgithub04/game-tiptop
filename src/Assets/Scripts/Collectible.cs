using UnityEngine;

public class Collectible : MonoBehaviour
{
    private GameController gc;

    void Awake()
    {
        GameObject gameControllerObject = GameObject.FindGameObjectWithTag("GameController");
        if (gameControllerObject != null)
        {
            gc = gameControllerObject.GetComponent<GameController>();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("[TIPTOP DEBUG] Collectible OnTriggerEnter2D with: " + other.name + " (tag: " + other.tag + ")");
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.PlayCoinSound();
            }

            if (gc != null)
            {
                gc.AddBonusScore(5);
            }
            gameObject.SetActive(false);
            ObstacleGenerator.Fireflies.Enqueue(gameObject);
            Debug.Log("[TIPTOP DEBUG] Collectible collected by Player!");
        }
    }
}
