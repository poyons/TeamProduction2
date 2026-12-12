using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Vector3 velocity;
    public PlayerInput input;
    [SerializeField] private float HorizontalSpeed = 5.0f;
    public int jumpPower = 5;
    [SerializeField] private float maxFallSpeed = 6f;
    [SerializeField] private float snap = 1.7f;

    public Vector2 playerPosition;
    [SerializeField] BackGroundGenerate backGroundGenerate;

    private Rigidbody2D rb;
    private bool isJump = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.gravityScale = snap * snap;
        rb.linearDamping = 0f;
    }

    void Update()
    {
        playerPosition = transform.position;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            isJump = true;
        }
    }

    void FixedUpdate()
    {
        float verticalSpeed = rb.linearVelocity.y;

        if (isJump)
        {
            verticalSpeed = jumpPower * snap;
            isJump = false;
        }

        if (verticalSpeed < -maxFallSpeed * snap)
        {
            verticalSpeed = -maxFallSpeed * snap;
        }

        rb.linearVelocity = new Vector2(HorizontalSpeed, verticalSpeed);
        velocity = rb.linearVelocity;
    }
}