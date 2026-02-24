using UnityEngine;

public class SlimeCombat : EntityCombat
{
    private bool isPlayerDetected;

    protected override void Update()
    {
        HandleCombatCollision();
        HandleAttack();
    }

    protected override void HandleAttack()
    {
        if(isPlayerDetected)
            playerAnimation.SetAttackTrigger();
    }
    private void HandleCombatCollision()
    {
        isPlayerDetected = Physics2D.OverlapCircle(attackOrigin.position, attackRadius, whatIsTarget);
    }

}
