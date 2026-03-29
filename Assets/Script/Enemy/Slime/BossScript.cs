using UnityEngine;
using System.Collections;

public class Bosss : Enemy
{
    [Header("Boss Combat")]
    [SerializeField] private float attackCooldown = 2f;
    private float attackCooldownTimer = 0f;

    [Header("Attack Types")]
    [SerializeField] private float meleeDamage = 30f;
    [SerializeField] private float meleeRange = 3f;

    private Transform player;
    private bool canAttack = true;
    private Animator animator;

    protected override void Update()
    {
        base.Update();

        if (healthManager != null && healthManager.isDead)
            return;

        DetectPlayer();
        HandleBossAttack();
    }

    override protected void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    private void DetectPlayer()
    {
        if (player == null)
        {
            Collider2D playerCollider = Physics2D.OverlapCircle(transform.position, detectionRange, playerLayer);
            if (playerCollider != null)
                player = playerCollider.transform;
        }
    }

    private void HandleBossAttack()
    {
        if (player == null || !canAttack)
        {
            attackCooldownTimer -= Time.deltaTime;
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            FaceTarget(player.position);

            if (attackCooldownTimer <= 0f)
            {
                StartCoroutine(KnifeAttack());
                attackCooldownTimer = attackCooldown;
            }
        }

        attackCooldownTimer -= Time.deltaTime;
    }

    private IEnumerator KnifeAttack()
    {
        canAttack = false;

        SoundManager.Instance.PlaySound3D("KnifeSlash3D", transform.position);

        // Randomly select between three attack animations
        int attackType = Random.Range(0, 3);
        string attackAnimation = attackType switch
        {
            0 => "attack1",
            1 => "attack2",
            _ => "special"
        };

        if (animator != null)
            animator.Play(attackAnimation);

        yield return new WaitForSeconds(0.3f);

        Collider2D hitTarget = Physics2D.OverlapCircle(transform.position + Vector3.right * facingDirection * 2f, meleeRange, playerLayer);
        if (hitTarget != null)
        {
            HealthManager playerHealth = hitTarget.GetComponent<HealthManager>();
            if (playerHealth != null)
                playerHealth.TakeDamage((int)meleeDamage);
        }

        canAttack = true;
    }

    private void FaceTarget(Vector3 targetPosition)
    {
        if (targetPosition.x > transform.position.x && !isFacingRight)
        {
            Flip();
        }
        else if (targetPosition.x < transform.position.x && isFacingRight)
        {
            Flip();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
