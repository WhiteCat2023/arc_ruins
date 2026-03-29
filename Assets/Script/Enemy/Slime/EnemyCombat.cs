using UnityEngine;

[RequireComponent(typeof(HealthManager))]
public class EnemyCombat : EntityCombat
{
    private bool isPlayerDetected;
    private Collider2D hitTarget;

    [Header("Ranged Settings")]
    public Projectile projectilePrefab;
    public Transform launchOffset;

    public bool IsOnCooldown => cooldownTimer > 0f;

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
            SoundManager.Instance.PlaySound3D("KnifeSlash3D", transform.position);
            entityAnimation.SetAttackTrigger();

            cooldownTimer = cooldownTime;
        }
        else
        {
            cooldownTimer -= Time.deltaTime;
        }
    }

    public void HandleShooting()
    {

        //Instantiate(projectilePrefab, launchOffset.position, transform.rotation);
        //For homing projectile
        Projectile projectile = Instantiate(projectilePrefab, launchOffset.position, transform.rotation);
        projectile.SetTarget(hitTarget.transform);

        //
        DamageEnemies();
    }

    public void DamageEnemy()
    {
        if (hitTarget != null && hitTarget.CompareTag("Player"))
        {
            SoundManager.Instance.PlaySound3D("GamerSlash3D", hitTarget.transform.position);
            HealthManager playerHealth = hitTarget.GetComponent<HealthManager>();
            if (!playerHealth.isDead)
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