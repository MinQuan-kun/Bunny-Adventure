using UnityEngine;

public class CourseCamera : MonoBehaviour
{
    public Rigidbody2D target;
    public Transform sky, peaks, grove;
    public float goalX;
    Vector3 velocity;
    float lead, floorY;
    Player player;

    void Start() => Snap();

    Vector3 Destination()
    {
        Vector2 p = target.position;
        // Leave space in front of a running player. Keep nearby landings visible during a jump.
        float x = Mathf.Clamp(p.x + lead, 4, goalX - 2);
        if (player.Grounded) floorY = p.y;
        float y = Mathf.Max(1.9f, Mathf.Max(Mathf.Min(floorY, p.y) + 1.35f, p.y - .65f));
        return new Vector3(x, y, -10);
    }

    public void Snap()
    {
        player = target.GetComponent<Player>();
        floorY = target.position.y;
        lead = 2;
        velocity = Vector3.zero;
        transform.position = Destination();
        PositionLayers();
    }

    void LateUpdate()
    {
        if (Time.timeScale == 0) return;
        if (Mathf.Abs(target.linearVelocityX) > 3)
            lead = Mathf.MoveTowards(lead, Mathf.Sign(target.linearVelocityX) * 2.25f, Time.deltaTime * 8);
        transform.position = Vector3.SmoothDamp(transform.position, Destination(), ref velocity, .16f);
        PositionLayers();
    }

    void PositionLayers()
    {
        Vector2 center = transform.position;
        sky.position = center;
        peaks.position = center - new Vector2((center.x - goalX * .5f) * .16f, center.y * .07f);
        grove.position = center - new Vector2((center.x - goalX * .5f) * .37f, center.y * .14f);
    }
}
