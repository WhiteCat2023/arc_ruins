using UnityEngine;

public class EnemyAnimationEvent : EntityAnimationEvents
{
    protected EnemyCombat enemyCombat;
    protected override void Awake()
    {
        base.Awake();
        enemyCombat = GetComponentInParent<EnemyCombat>();
    }

    public override void DamageEnemy() => enemyCombat.DamageEnemy();

    public override void HandleShooting() => enemyCombat.HandleShooting();
}
