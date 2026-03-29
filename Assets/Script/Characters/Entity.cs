using System.Collections;
using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EntityAnimation))]
[RequireComponent(typeof(HealthManager))]
public class Entity : MonoBehaviour
{
    public Rigidbody2D rb;
    private EntityAnimation playerAnimation;
    private Rigidbody2D platform;
    protected HealthManager healthManager;


    [Header("Player Details")]
    [SerializeField] protected float moveSpeed = 8f;
    [SerializeField] private float jumpingForce = 16f;
    public bool canMove = true;
    public bool canJump = true;
    protected int facingDirection = 1;
    private float xInput;
    protected bool isFacingRight = true;
    [SerializeField] private bool spriteReversed = false;



    [Header("Collision Details")]

    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private float groundCheckDistance;
    public bool isGrounded;

    private float dashForce = 25f;
    private float dashDuration = 0.3f;
    private float dashCooldown = 1f;
    private TrailRenderer dashTrail;
    private float dashCooldownTimer;
    private bool isDashing;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerAnimation = GetComponent<EntityAnimation>();
        healthManager = GetComponent<HealthManager>();

        if (spriteReversed)
        {
            isFacingRight = false;
            facingDirection = -1;
        }
    }

    protected virtual void Update()
    {

        if (healthManager != null && healthManager.isDead)
        {

            rb.linearVelocity = Vector2.zero;
            return;
        }
        HandleInput();
        HandleMovement();
        HandleCollision();
        HandleFlip();
        UpdateDashCooldown();
    }

    public void EnableMovementAndJump(bool result)
    {
        canMove = result;
        canJump = result;
    }

    protected virtual void HandleMovement()
    {
        if (canMove)
        {
            if (platform)
                rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y) + platform.linearVelocity * Vector2.right;
            else
                rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    private void HandleInput()
    {
        if (!canMove) return;


        if (DialogueManager.Instance.isDialogueActive)
        {
            xInput = 0;
            return;
        }

        xInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            Jump();
        if (Input.GetKeyDown(KeyCode.LeftShift) && dashCooldownTimer <= 0 && !isDashing)
            StartCoroutine(Dash());
    }

    protected virtual void HandleFlip()
    {

        if (rb.linearVelocity.x > 0 && !isFacingRight)
            Flip();
        else if (rb.linearVelocity.x < 0 && isFacingRight)
            Flip();

    }

    private void Jump()
    {
        if (isGrounded && canJump)
        {
            SoundManager.Instance.PlaySound3D("Jump", transform.position);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingForce);
        }
            
    }

    protected virtual void Flip()
    {
        transform.Rotate(0f, 180f, 0f);
        isFacingRight = !isFacingRight;
        facingDirection *= -1;
    }

    protected virtual void HandleCollision()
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
