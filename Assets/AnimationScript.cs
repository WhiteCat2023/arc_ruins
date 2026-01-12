using UnityEngine;

public class AnimationScript : MonoBehaviour
{
    private PlayerMovement player;

    private void Awake()
    {
        player = GetComponentInParent<PlayerMovement>();
    }

    public void DamageEnemies() => player.DamageEnemies();

    private void EnableMovementAndJump() => player.EnableMovementAndJump(true);

    private void DisableMovementAndJump() => player.EnableMovementAndJump(false);
}
