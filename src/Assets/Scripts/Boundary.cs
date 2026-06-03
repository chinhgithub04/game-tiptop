using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boundary : MonoBehaviour
{
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            other.gameObject.SetActive(false);
            ObstacleGenerator.Obstacles.Enqueue(other.gameObject);
        }
        else if (other.CompareTag("Collectible"))
        {
            other.gameObject.SetActive(false);
            if (other.GetComponent<Collectible>() != null)
            {
                ObstacleGenerator.Fireflies.Enqueue(other.gameObject);
            }
            else if (other.GetComponent<ShieldPowerUp>() != null)
            {
                ObstacleGenerator.Shields.Enqueue(other.gameObject);
            }
            else
            {
                Destroy(other.gameObject);
            }
        }
        else if (other.CompareTag("Player"))
        {
            GameController gc = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameController>();
            if (gc != null)
            {
                gc.GameOver();
            }
        }
        else
        {
            Destroy(other.gameObject);
        }
    }
}
