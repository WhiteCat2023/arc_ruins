using UnityEngine;

public class AnimationScript : MonoBehaviour
{
    private PlayerMovement player;
    private PlayerCombat playerCombat;

    private void Awake()
    {
        player = GetComponentInParent<PlayerMovement>();
        playerCombat = GetComponentInParent<PlayerCombat>();
    }

    private void EnableMovementAndJump() => player.EnableMovementAndJump(true);

    private void DisableMovementAndJump() => player.EnableMovementAndJump(false);
}
