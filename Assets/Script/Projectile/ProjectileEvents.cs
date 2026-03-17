using UnityEngine;

public class ProjectileEvents : MonoBehaviour
{
    protected Projectile projectile;
    protected EnemyCombat enemyCombat;

    private void Awake()
    {
        projectile = GetComponentInParent<Projectile>();
    }

    public void HandleProjectileDestroy() => projectile.DestroyProjectile();
}
