using UnityEngine;

public class Key : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Player player) || !player.Run.exit) return;
        player.Run.exit.OpenDoor();
        player.Run.Refresh();
        player.Run.Hint("Door open!");
        player.Run.Pickup(transform.position);
        gameObject.SetActive(false);
    }
}
