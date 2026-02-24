using UnityEngine;

[RequireComponent(typeof(SlimeMovement))]
[RequireComponent(typeof(HealthManager))]
public class SlimeAnimation : EntityAnimation
{

    protected override void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<SlimeMovement>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
        if (healthManager == null)
            healthManager = GetComponent<HealthManager>();
    }
    protected override void Update()
    {
       HandleAnim();
    }

    protected override void HandleAnim()
    {
        base.HandleAnim();
    }
}
