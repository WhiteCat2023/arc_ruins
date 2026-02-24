using UnityEngine;

public class EntityAnimationEvents : MonoBehaviour
{
    private Entity entity;
    private EntityCombat playerCombat;

    protected virtual void Awake()
    {
        entity = GetComponentInParent<Entity>();
        playerCombat = GetComponentInParent<EntityCombat>();
    }

    public void DamageEnemy() => playerCombat.DamageEnemies();
    public void EnableMovementAndJump() => entity.EnableMovementAndJump(true);

    public void DisableMovementAndJump() => entity.EnableMovementAndJump(false);
}
