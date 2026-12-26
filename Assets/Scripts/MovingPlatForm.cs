using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[DefaultExecutionOrder(-50)]
public class MovingPlatForm : MonoBehaviour
{
    public float speed = 2.5f;
    public Vector2 destination;
    public float VelocityX { get; private set; }
    Rigidbody2D body;
    Vector2 start;
    bool returning;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        start = body.position;
    }

    void FixedUpdate()
    {
        Vector2 target = returning ? start : destination;
        Vector2 next = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
        VelocityX = (next.x - body.position.x) / Time.fixedDeltaTime;
        body.MovePosition(next);
        if (next == target) returning = !returning;
    }
}
