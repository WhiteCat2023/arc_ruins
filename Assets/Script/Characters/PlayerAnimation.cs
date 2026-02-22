using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [Header("Player Animation Details")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Animator animator;

    private void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        HandleAnim();
    }

    private void HandleAnim()
    {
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
