using UnityEngine;

[RequireComponent(typeof(Enemy))]
[RequireComponent(typeof(HealthManager))]
public class EnemyAnimation : EntityAnimation
{

    protected override void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<Enemy>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
        if (healthManager == null)
            healthManager = GetComponent<HealthManager>();
    }
    protected override void Update()
    {
       HandleAnim();
    }

    protected override void HandleAnim()
    {
        base.HandleAnim();
    }
}
