using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    private PlayerAnimation playerAnimation;
    private void Awake()
    {
        playerAnimation = GetComponent<PlayerAnimation>();
    }
    // Update is called once per frame
    void Update()
    {
        HandleAttack();
    }

    public void HandleAttack()
    {
       if (Input.GetKeyDown(KeyCode.U))
        {
           playerAnimation.SetAttackTrigger();
        }
    }
}
