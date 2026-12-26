using UnityEngine;

public class Carrot : MonoBehaviour
{
    public AudioClip collectClip;
    public float flySpeed = 2f;
    public float flyHeight = .12f;
    Vector3 origin;

    void Start() => origin = transform.position;

    void Update()
    {
        transform.position = origin + Vector3.up * (Mathf.Sin(Time.time * flySpeed + origin.x) * flyHeight);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameObject.activeSelf || Time.timeScale == 0 || !other.TryGetComponent(out Player player)) return;
        gameObject.SetActive(false);
        player.Run.Collect(transform.position);
    }
}
