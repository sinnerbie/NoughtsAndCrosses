using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class BoardTile : MonoBehaviour
{
    SpriteRenderer sprite;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    public void UpdateColor(Color newColor)
    {
        if (newColor == Color.white)
            sprite.color = new Color32(0, 0, 0, 0);
        else
            sprite.color = newColor;
    }

    public void SendPosition()
    {
        FindAnyObjectByType<PlayerInteractionHandler>().SelectTile(transform.position);
    }
}
