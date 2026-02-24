using UnityEngine;

public class EntityCombat : MonoBehaviour
{
    [SerializeField] protected EntityAnimation playerAnimation;

    [SerializeField] protected Transform attackOrigin;
    [SerializeField] protected float attackRadius = 1f;
    [SerializeField] protected LayerMask whatIsTarget;

    protected float cooldownTime = .5f;
    private float cooldownTimer = 0f;
    [SerializeField] protected Collider2D[] hitTargets;


    protected virtual void Update()
    {
        HandleAttack();
    }

    protected virtual void HandleAttack()
    {
        if (cooldownTimer <= 0f)
        {
            if (Input.GetKeyDown(KeyCode.U))
            {
                Debug.Log("Attacking");
                DamageEnemies();
                playerAnimation.SetAttackTrigger();
                cooldownTimer = cooldownTime;
            }
        }
        else
        {
                cooldownTimer -= Time.deltaTime;  
        }
    }

    public void DamageEnemies()
    {
        hitTargets = Physics2D.OverlapCircleAll(attackOrigin.position, attackRadius, whatIsTarget);
        foreach (Collider2D target in hitTargets)
        {
            if (target.CompareTag("Enemy"))
            {
                target.GetComponent<HealthManager>().TakeDamage(Random.Range(5, 10));
            }
        }
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(attackOrigin.position, attackRadius);
    }
}
