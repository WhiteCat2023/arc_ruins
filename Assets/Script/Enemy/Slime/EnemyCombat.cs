using UnityEngine;

[RequireComponent(typeof(HealthManager))]
public class EnemyCombat : EntityCombat
{
    private bool isPlayerDetected;
    private Collider2D hitTarget;

    protected override void Update()
    {
        if (GetComponent<HealthManager>().isDead) return;

        HandleCombatCollision();
        HandleAttack();
    }

    protected override void HandleAttack()
    {
        if (isPlayerDetected && cooldownTimer <= 0f)
        {
            entityAnimation.SetAttackTrigger();
            cooldownTimer = cooldownTime;
        }
        else
        {
            cooldownTimer -= Time.deltaTime;
        }
    }

    public void DamageEnemy()
    {
        //hitTarget = Physics2D.OverlapCircle(attackOrigin.position, attackRadius, whatIsTarget);
        if (hitTarget != null && hitTarget.CompareTag("Player"))
        {
            HealthManager playerHealth = hitTarget.GetComponent<HealthManager>();
            if(!playerHealth.isDead)
            {
                playerHealth.TakeDamage(Random.Range(5, 10));
            }
        }
    }
    private void HandleCombatCollision()
    {
        hitTarget = Physics2D.OverlapCircle(attackOrigin.position, attackRadius, whatIsTarget);
        isPlayerDetected = hitTarget != null 
            && hitTarget.CompareTag("Player")
            && !hitTarget.GetComponent<HealthManager>().isDead;
    }

}
