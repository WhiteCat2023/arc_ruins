using UnityEngine;
using System.Collections;
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    private PlayerAnimation playerAnimation;
    private Rigidbody2D platform;

    [Header("Player Details")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpingForce = 16f;
    public bool canMove = true;
    public bool canJump = true;
    private float xInput;
    private bool isFacingRight = true;

    [Header("Collision Details")]

    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private float groundCheckDistance;
    public bool isGrounded;

    [Header("Dash Details")]
    [SerializeField] private float dashForce = 25f;
    [SerializeField] private float dashDuration = 0.3f;
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private TrailRenderer dashTrail;
    private float dashCooldownTimer;
    private bool isDashing;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerAnimation = GetComponent<PlayerAnimation>();
    }

    void Update()
    { 
        HandleInput();
        //HandleMovement();
        HandleCollision();
        HandleFlip();
        UpdateDashCooldown();
    }

    private void FixedUpdate()
    {
        if (canMove)
        {
            if (platform)
                rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y) + platform.linearVelocity * Vector2.right;
            else
                rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);
        }
    }

    public void EnableMovementAndJump(bool result)
    {
        canMove = result;
        canJump = result;
    }

    //private void HandleMovement()
    //{
    //    if(canMove)
    //        rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);
    //}

    private void HandleInput()
    {
        xInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            Jump();
        if (Input.GetKeyDown(KeyCode.LeftShift) && dashCooldownTimer <= 0 && !isDashing)
            StartCoroutine(Dash());
    }

    private void HandleFlip()
    {
        if (rb.linearVelocity.x > 0 && isFacingRight == false)
            Flip();
        else if (rb.linearVelocity.x < 0 && isFacingRight == true)
            Flip();
    }

    private void Jump()
    {
        if (isGrounded && canJump)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingForce);
    }

    private void Flip()
    {
        transform.Rotate(0f, 180f, 0f);
        isFacingRight = !isFacingRight;
    }

    private void HandleCollision()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround);

        //if (!isGrounded && platform != null)
        //    isGrounded = true;
    }

    private void UpdateDashCooldown()
    {
        if (dashCooldownTimer > 0)
            dashCooldownTimer -= Time.deltaTime;
    }

    private IEnumerator Dash()
    {
        isDashing = true;
        canMove = false;
        playerAnimation.SetDashTrigger();

        if (dashTrail != null)
            dashTrail.enabled = true;

        float dashDirection = isFacingRight ? 1f : -1f;
        float elapsedTime = 0f;

        while (elapsedTime < dashDuration)
        {
            rb.linearVelocity = new Vector2(dashDirection * dashForce, 0);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        if (dashTrail != null)
            dashTrail.enabled = false;

        isDashing = false;
        canMove = true;
        dashCooldownTimer = dashCooldown;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("MovingPlatform"))
        {
            collision.transform.parent = collision.transform;
            platform = collision.gameObject.GetComponent<Rigidbody2D>();
            //rb.gravityScale = 10;
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("MovingPlatform"))
        {
            collision.transform.parent = null;
            platform = null;
            //rb.gravityScale = 3;
        }
    }
}
