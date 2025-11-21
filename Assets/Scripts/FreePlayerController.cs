using UnityEngine;

public class FreePlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 10f;

    [Header("Joystick")]
    public Joystick movementJoystick;  // Only input source

    public PolygonCollider2D boundary;

    private Rigidbody2D rb;
    private Animator anim;
    private int direction = 1; // For flipping sprite
    private bool alive = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;     // No gravity
        rb.freezeRotation = true; // Prevent rotation from physics
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (!alive) return;

        Move();
    }

    void Move()
    {
        Vector2 moveInput = new Vector2(movementJoystick.Direction.x, movementJoystick.Direction.y);

        if (moveInput.magnitude < 0.1f)
        {
            anim.SetBool("isRun", false);
            return;
        }

        // Flip character horizontally
        if (Mathf.Abs(moveInput.x) > 0.1f)
        {
            direction = moveInput.x < 0 ? -1 : 1;
            transform.localScale = new Vector3(direction, 1, 1);
        }

        anim.SetBool("isRun", true);

        // Move with boundary check
        Vector2 targetPos = rb.position + moveInput.normalized * moveSpeed * Time.deltaTime;
        //PolygonCollider2D boundary = GameObject.Find("Boundary").GetComponent<PolygonCollider2D>();
        Vector2 closest = boundary.ClosestPoint(targetPos);
        rb.MovePosition(closest);
    }

}
