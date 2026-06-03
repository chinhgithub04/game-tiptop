using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleColor : MonoBehaviour
{
    public static Color BaseColor;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        if (transform.childCount > 0)
        {
            spriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
        }
    }

    void Update()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = BaseColor;
        }
    }
}
