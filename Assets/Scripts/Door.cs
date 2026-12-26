using UnityEngine;

public class Door : MonoBehaviour
{
    public Sprite openDoorSprite;
    public bool isOpen { get; private set; }

    public void OpenDoor()
    {
        isOpen = true;
        GetComponent<SpriteRenderer>().sprite = openDoorSprite;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Player player)) return;
        if (isOpen) player.Run.Finish();
        else player.Run.Hint("<  Find the golden key");
    }
}
