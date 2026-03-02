using UnityEngine;

public class Enemy : Entity
{
    [Header("Patrol Settings")]
    [SerializeField] private float patrolDistance = 5f;
    [SerializeField] private float idleTime = 1f;
    private Vector2 startPosition;
    private float idleTimer;
    private bool isIdle;

    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private float chaseSpeed = 5f;
    [SerializeField] private LayerMask playerLayer;
    private Transform playerTarget;
    private bool isChasing;
    private bool isReturning;

    [Header("Death Settings")]
    [SerializeField] private float destroyDelay = 1.5f;
    private bool isDestroying;


    private void Start()
    {
        startPosition = transform.position;
    }

    protected override void Update()
    {

        if (healthManager != null && healthManager.isDead)
        {
            rb.linearVelocity = Vector2.zero;
            if (!isDestroying)
            {
                isDestroying = true;
                Destroy(gameObject, destroyDelay);
            }
            return;
        }

        HandleCollision();
        DetectPlayer();
        HandleMovement();
        HandleFlip();
    }

    private void DetectPlayer()
    {
        Collider2D player = Physics2D.OverlapCircle(transform.position, detectionRange, playerLayer);

        if (player != null)
        {
            HealthManager playerHealth = player.GetComponent<HealthManager>();
            if (playerHealth != null && !playerHealth.isDead)
            {
                playerTarget = player.transform;
                isChasing = true;
                isReturning = false;
                isIdle = false;
                return;
            }
        }

        // Player lost — start returning if outside patrol area
        if (isChasing)
        {
            isChasing = false;
            isReturning = true;
        }

        playerTarget = null;
    }

    private void ReturnToPatrol()
    {
        float distanceToStart = Mathf.Abs(transform.position.x - startPosition.x);

        // Close enough — resume patrol
        if (distanceToStart < 0.5f)
        {
            isReturning = false;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        // Walk back toward start position
        float direction = Mathf.Sign(startPosition.x - transform.position.x);
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    protected override void HandleMovement()
    {
        if (!canMove)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        if (isChasing && playerTarget != null)
            ChasePlayer();
        else if (isReturning)
            ReturnToPatrol();
        else
            Patrol();
    }

    private void ChasePlayer()
    {
        float direction = Mathf.Sign(playerTarget.position.x - transform.position.x);
        rb.linearVelocity = new Vector2(direction * chaseSpeed, rb.linearVelocity.y);
    }

    private void Patrol()
    {
        Debug.Log(gameObject.name + " patrolling | moveSpeed: " + moveSpeed + " | canMove: " + canMove + " | facingDir: " + facingDirection);

        if (isIdle)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            idleTimer -= Time.deltaTime;

            if (idleTimer <= 0f)
            {
                isIdle = false;
                facingDirection *= -1;
            }
            return;
        }

        rb.linearVelocity = new Vector2(facingDirection * moveSpeed, rb.linearVelocity.y);

        // Turn around when reaching patrol distance
        float distFromStart = transform.position.x - startPosition.x;
        if (Mathf.Abs(distFromStart) >= patrolDistance && Mathf.Sign(distFromStart) == Mathf.Sign(facingDirection))
        {
            isIdle = true;
            idleTimer = idleTime;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    public void OnDrawGizmos()
    {
        // Detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Patrol range
        Gizmos.color = Color.green;
        Vector2 pos = Application.isPlaying ? startPosition : (Vector2)transform.position;
        Gizmos.DrawLine(pos + Vector2.left * patrolDistance, pos + Vector2.right * patrolDistance);
    }
}
