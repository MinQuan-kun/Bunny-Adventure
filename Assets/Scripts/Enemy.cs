using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public Transform[] points;
    int index;
    SpriteRenderer visual;
    Rigidbody2D body;

    void Awake()
    {
        visual = GetComponent<SpriteRenderer>();
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void FixedUpdate()
    {
        if (points.Length == 0) return;
        Vector2 target = points[index].position;
        Vector2 next = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
        visual.flipX = next.x > body.position.x;
        body.MovePosition(next);
        if (next == target) index = (index + 1) % points.Length;
    }
}
