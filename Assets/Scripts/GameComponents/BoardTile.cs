using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class BoardTile : MonoBehaviour
{
    SpriteRenderer sprite;
    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        EventTrigger trigger = GetComponent<EventTrigger>();
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerClick;
        entry.callback.AddListener((data) => { SendPosition((PointerEventData)data); });
    }

    public void UpdateColor(Color newColor)
    {
        if (newColor == Color.white)
            sprite.color = new Color32(0, 0, 0, 0);
        else
            sprite.color = newColor;
    }

    public void SendPosition(PointerEventData data)
    {
        FindAnyObjectByType<PlayerInteractionHandler>().SelectTile(transform.position);
    }
}
