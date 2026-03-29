using UnityEngine;

[RequireComponent(typeof(EntityAnimation))]
[RequireComponent(typeof(HealthManager))]
public class EntityCombat : MonoBehaviour
{
    [SerializeField] protected EntityAnimation entityAnimation;

    [SerializeField] protected Transform attackOrigin;
    [SerializeField] protected float attackRadius = 1f;
    [SerializeField] protected LayerMask whatIsTarget;

    [SerializeField] protected float cooldownTime = .5f;
    protected float cooldownTimer = 0f;
    [SerializeField] protected Collider2D[] hitTargets;

    protected HealthManager healthManager;

    private void Awake()
    {
        if (entityAnimation == null)
            entityAnimation = GetComponent<EntityAnimation>();
        healthManager = GetComponent<HealthManager>();
    }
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
                SoundManager.Instance.PlaySound3D("KnifeSlash3D", transform.position);
                entityAnimation.SetAttackTrigger();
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
        //Debug.Log("Attacking...");
        hitTargets = Physics2D.OverlapCircleAll(attackOrigin.position, attackRadius, whatIsTarget);
        foreach (Collider2D target in hitTargets)
        {
            if (target.CompareTag("Enemy"))
            {
                //Debug.Log("Enemy hit: " + target.name);
                SoundManager.Instance.PlaySound3D("GamerSlash3D", target.transform.position);
                target.GetComponent<HealthManager>().TakeDamage(Random.Range(5, 10));

            }
        }
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(attackOrigin.position, attackRadius);
    }
}
