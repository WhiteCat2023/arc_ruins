using UnityEngine;

[RequireComponent(typeof(Entity))]
[RequireComponent(typeof(HealthManager))]
public class EntityAnimation : MonoBehaviour
{
    [Header("Entity Animation Details")]
    protected Entity playerMovement;
    protected Animator animator;
    protected HealthManager healthManager;

    protected virtual void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<Entity>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
        if (healthManager == null)
            healthManager = GetComponent<HealthManager>();
    }

    protected virtual void Update()
    {
        HandleAnim();
    }

    protected virtual void HandleAnim()
    {
        if (healthManager.isDead)
        { 
            animator.SetBool("isDead", healthManager.isDead);
            return;
        }
        animator.SetFloat("xVelocity", playerMovement.rb.linearVelocity.x);
        animator.SetFloat("yVelocity", playerMovement.rb.linearVelocity.y);
        animator.SetBool("isGrounded", playerMovement.isGrounded);

       
    }

    public void SetAttackTrigger()
    {
        animator.SetTrigger("isAttacking");
    }

    public void SetDashTrigger()
    {
        animator.SetTrigger("isDashing");
    }


}
