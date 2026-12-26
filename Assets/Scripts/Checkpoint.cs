using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Sprite activeSprite;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Player player)) return;
        GetComponent<Collider2D>().enabled = false;
        GetComponent<SpriteRenderer>().sprite = activeSprite;
        player.SaveAt((Vector2)transform.position + Vector2.down * .4f);
        player.Run.Pickup(transform.position);
        player.Run.Hint("Checkpoint!");
    }
}
