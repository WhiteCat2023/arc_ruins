using UnityEngine;

public class EntityAnimationEvents : MonoBehaviour
{
    protected Entity entity;
    protected EntityCombat entityCombat;

    protected virtual void Awake()
    {
        entity = GetComponentInParent<Entity>();
        entityCombat = GetComponentInParent<EntityCombat>();
    }

    public virtual void DamageEnemy() => entityCombat.DamageEnemies();
    public void EnableMovementAndJump()
    {
        Debug.Log("Enabling movement and jump");
        entity.EnableMovementAndJump(true);
    }
    public void DisableMovementAndJump()
    {
        Debug.Log("Disabling movement and jump");
        entity.EnableMovementAndJump(false);
    }

    public virtual void HandleShooting() => Debug.Log("Shooting");
}
