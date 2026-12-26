using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(CourseRun))]
public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6.6f;
    public float jumpForce = 12.8f;
    public int extraJumpValue = 1;
    public LayerMask groundLayer;
    [SerializeField] float acceleration = 65f;
    [SerializeField] float airAcceleration = 42f;
    [SerializeField] float coyoteTime = .11f;
    [SerializeField] float bufferTime = .13f;
    [SerializeField] float fallKillY = -4f;

    [Header("Health")]
    public GameObject loseUI;
    public int heart = 3;
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;
    public AudioClip jumpClip;
    public AudioClip hurtClip;
    [SerializeField] float invincibilityDuration = 1.4f;

    public CourseRun Run { get; private set; }
    public bool Grounded { get; private set; }
    Rigidbody2D body;
    BoxCollider2D hitbox;
    Animator animator;
    SpriteRenderer visual;
    AudioSource audioSource;
    MobileControlsUI mobile;
    Vector2 respawn;
    float axis, grace, queued, immune, recoil;
    int airJumps;
    bool held, canCut, bonusJump;
    string pose;
    readonly ContactPoint2D[] contacts = new ContactPoint2D[8];

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<BoxCollider2D>();
        visual = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        Run = GetComponent<CourseRun>();
        respawn = body.position;
        airJumps = extraJumpValue;
        UpdateHearts();
    }

    void Start() => mobile = MobileControlsUI.EnsureInstance();

    void Update()
    {
        if (Time.timeScale == 0f) return;

        bool tap = mobile && mobile.ConsumeJumpPressed();
        axis = Mathf.Clamp(Input.GetAxisRaw("Horizontal") + (mobile ? mobile.HorizontalInput : 0), -1, 1);
        held = Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)
            || (mobile && mobile.JumpHeld);
        if (tap || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            queued = bufferTime;

        if (axis != 0) visual.flipX = axis < 0;
        visual.color = immune > 0 && Mathf.Repeat(immune, .16f) < .08f
            ? new Color(1f, .6f, .55f, .55f) : Color.white;

        string next = Grounded ? (axis == 0 ? "Player_Idle" : "Player_Run")
            : (body.linearVelocityY > 0 ? "Player_Jump" : "Player_Fall");
        if (next != pose)
        {
            animator.Play(next);
            pose = next;
        }
    }

    // Only upward contacts support a jump. A wall or the underside of a ledge never refills it.
    bool TryFloor(out float carry)
    {
        carry = 0;
        if (body.linearVelocityY > .1f) return false;
        int count = hitbox.GetContacts(contacts);
        for (int i = 0; i < count; i++)
        {
            var c = contacts[i];
            if (c.normal.y < .7f || (groundLayer.value & (1 << c.collider.gameObject.layer)) == 0) continue;
            if (c.collider.TryGetComponent(out MovingPlatForm platform)) carry = platform.VelocityX;
            return true;
        }
        return false;
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        immune -= dt;
        recoil -= dt;
        if (body.position.y < fallKillY)
        {
            Hurt(true);
            return;
        }

        Grounded = TryFloor(out float carry);
        if (Grounded)
        {
            grace = coyoteTime;
            airJumps = extraJumpValue;
            canCut = false;
        }
        else grace -= dt;

        Vector2 v = body.linearVelocity;
        float rate = Grounded ? (axis == 0 ? acceleration * 1.5f : acceleration) : airAcceleration;
        if (recoil <= 0)
            v.x = Mathf.MoveTowards(v.x, axis * moveSpeed + carry, rate * dt);

        // Reserve a late press for landing even if a second jump is still available.
        bool landing = queued > 0 && !Grounded && v.y < 0 && Physics2D.BoxCast(
            (Vector2)hitbox.bounds.center, new Vector2(hitbox.size.x - .05f, .1f), 0,
            Vector2.down, hitbox.size.y * .5f + .32f, groundLayer);
        if (queued > 0 && recoil <= 0 && (grace > 0 || (!landing && (airJumps > 0 || bonusJump))))
        {
            bool air = grace <= 0;
            if (air)
            {
                if (airJumps > 0) airJumps--;
                else bonusJump = false;
                Run.Spark(body.position + Vector2.down * .45f, Color.white);
            }
            v.y = jumpForce * (air ? .93f : 1f);
            queued = grace = 0;
            Grounded = false;
            canCut = true;
            PlaySFX(jumpClip, .55f);
        }
        queued -= dt;
        if (canCut && !held)
        {
            if (v.y > 0) v.y *= .48f;
            canCut = false;
        }
        body.gravityScale = v.y < 0 ? 4.25f : 3f;
        v.y = Mathf.Max(v.y, -18f);
        body.linearVelocity = v;
    }

    void Launch(float speed)
    {
        body.linearVelocityY = speed;
        grace = queued = 0;
        canCut = Grounded = false;
        airJumps = extraJumpValue;
        PlaySFX(jumpClip, .55f);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (Time.timeScale == 0) return;
        bool top = collision.GetContact(0).normal.y > .55f;
        if (collision.gameObject.CompareTag("BouncePad") && body.linearVelocityY <= 0)
            Launch(jumpForce * 1.5f);
        else if (collision.gameObject.CompareTag("Damage"))
        {
            if (top && collision.gameObject.TryGetComponent(out Enemy enemy))
            {
                enemy.gameObject.SetActive(false);
                Run.Spark(enemy.transform.position, Color.yellow);
                Launch(jumpForce * .8f);
            }
            else Hurt(false);
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.activeSelf && collision.gameObject.CompareTag("Damage")) Hurt(false);
    }

    void Hurt(bool fell)
    {
        if (heart <= 0 || Run.Finished || (!fell && immune > 0)) return;
        PlaySFX(hurtClip, .45f);
        heart--;
        UpdateHearts();
        if (heart == 0)
        {
            loseUI.SetActive(true);
            Time.timeScale = 0;
            return;
        }

        immune = invincibilityDuration;
        canCut = Grounded = false;
        queued = grace = 0;
        if (fell)
        {
            body.position = respawn;
            body.linearVelocity = Vector2.zero;
            airJumps = extraJumpValue;
            Run.cameraRig.Snap();
        }
        else
        {
            recoil = .14f;
            body.linearVelocity = new Vector2(visual.flipX ? 4 : -4, 8);
        }
    }

    public void SaveAt(Vector2 position) => respawn = position;

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].sprite = i < heart ? fullHeart : emptyHeart;
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (audioSource && clip) audioSource.PlayOneShot(clip, volume);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (Time.timeScale == 0) return;
        if (other.CompareTag("BouncePad"))
        {
            if (body.linearVelocityY <= 0 && body.position.y >= other.bounds.center.y)
                Launch(jumpForce * 1.5f);
            return;
        }
        if (other.CompareTag("Poision"))
        {
            bonusJump = true;
            Run.Hint("Extra air jump!");
        }
        else if (other.CompareTag("Heart") && heart < hearts.Length)
        {
            heart++;
            UpdateHearts();
            Run.Hint("+1 heart");
        }
        else return;
        Run.Pickup(other.transform.position);
        other.gameObject.SetActive(false);
    }
}
