using System.Collections;
using UnityEngine;

public class HealthManager : MonoBehaviour
{

    private SpriteRenderer sr;

    [Header("Healthbar Details")]
    public int maxHealth = 100;
    public int currentHealth;
    public Healthbar healthbar;
    public bool isDead = false;

    [Header("Feedback Details")]
    [SerializeField] private Material damageMaterial;
    [SerializeField] private float damageFeedbackDuration = 0.2f;
    private Coroutine damageFeedbackCoroutine;

    private void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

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
            SoundManager.Instance.PlaySound3D("Dead", transform.position);
            isDead = true;
            currentHealth = 0;
            if (damageFeedbackCoroutine != null)
                StopCoroutine(damageFeedbackCoroutine);

            if (CompareTag("Player") && RespawnController.Instance != null)
                RespawnController.Instance.RespawnPlayer(gameObject);
        }
    }

    private IEnumerator DamageFeedbackCo()
    {
        Material originalMat = sr.material;

        sr.material = damageMaterial;

        yield return new WaitForSeconds(damageFeedbackDuration);

        sr.material = originalMat;
    }

    public void TakeDamage(int damage)
    {
        //Debug.Log("Taking damage: " + damage);
        currentHealth -= damage;
        PlayDamageFeedback();
        healthbar.SetCurrentHealth(currentHealth);
    }

    private void PlayDamageFeedback()
    {
        if (damageFeedbackCoroutine != null)
            StopCoroutine(damageFeedbackCoroutine);

        StartCoroutine(DamageFeedbackCo());
    }

    public void ResetHealth()
    {
        Debug.Log("Resetting health");
        currentHealth = maxHealth;
        healthbar.SetMaxHealth(maxHealth);
        isDead = false;
    }
}
