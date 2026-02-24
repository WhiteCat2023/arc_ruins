using UnityEngine;

public class SlimeMovement : Entity
{

    protected override void Update()
    {

        HandleCollision();
        HandleMovement();
        HandleFlip();
    }
    protected override void HandleMovement()
    {
        if (canMove)
            rb.linearVelocity = new Vector2(facingDirection * moveSpeed, rb.linearVelocity.y);
    }
}
