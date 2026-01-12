using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{

    private Rigidbody2D rb;
    private Animator anim;

    public Collider2D[] enemyColliders;
    [Header("Player Details")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpingForce = 16f;
    private bool canMove = true;
    private bool canJump = true;
    private float xInput;
    private bool isFacingRight = true;

    [Header("Attack Details")]
    [SerializeField] private float attackRadius;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private LayerMask whatIsEnemy;

    [Header("Collision Details")]
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private float groundCheckDistance;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();

    }

    void Update()
    {
        HandleAnim();
        HandleInput();
        HandleMovement();
        HandleCollision();
        HandleFlip();
    }

    public void DamageEnemies()
    {
        enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatIsEnemy);
    }

    public void EnableMovementAndJump(bool result)
    {
        canMove = result;
        canJump = result;
    }

    private void HandleAnim()
    {
        anim.SetFloat("xVelocity", rb.linearVelocity.x);
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
        anim.SetBool("isGrounded", isGrounded);
    }

    private void HandleMovement()
    {
        if(canMove)
            rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);
    }

    private void HandleInput()
    {
        xInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            Jump();

        if (Input.GetKeyDown(KeyCode.U) && isGrounded)
            AttempToAttack();

    }

    private void HandleFlip()
    {
        if (rb.linearVelocity.x > 0 && isFacingRight == false)
            Flip();
        else if (rb.linearVelocity.x < 0 && isFacingRight == true)
            Flip();
    }

    private void AttempToAttack()
    {
        if(isGrounded)
        {
            anim.SetTrigger("attemptAttack");
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
            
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
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheckDistance));
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }


}
