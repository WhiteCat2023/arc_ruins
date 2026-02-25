using UnityEngine;

public class HealthManager : MonoBehaviour
{

    public int maxHealth = 100;
    public int currentHealth;

    public Healthbar healthbar;
    public bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        healthbar.SetMaxHealth(maxHealth);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.H) && currentHealth > 0)
            TakeDamage(10);

    }

    private void FixedUpdate()
    {
        if (currentHealth <= 0 && !isDead)
        {
            isDead = true;
            currentHealth = 0;

            if (CompareTag("Player") && RespawnController.Instance != null)
                RespawnController.Instance.RespawnPlayer(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        //Debug.Log("Taking damage: " + damage);
        currentHealth -= damage;
        healthbar.SetCurrentHealth(currentHealth);
    }

    public void ResetHealth()
    {
        Debug.Log("Resetting health");
        currentHealth = maxHealth;
        healthbar.SetMaxHealth(maxHealth);
        isDead = false;
    }
}
