using UnityEngine;

public class ShieldPowerUp : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("[TIPTOP DEBUG] ShieldPowerUp OnTriggerEnter2D with: " + other.name + " (tag: " + other.tag + ")");
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.ActivateShield();
            }
            gameObject.SetActive(false);
            ObstacleGenerator.Shields.Enqueue(gameObject);
            Debug.Log("[TIPTOP DEBUG] Shield collected by Player!");
        }
    }
}
