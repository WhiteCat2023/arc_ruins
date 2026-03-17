using Newtonsoft.Json.Converters;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 4.5f;
    [SerializeField] private Animator anim;

    //For homing projectile details
    private Transform target;
    private Rigidbody2D rb;
    [SerializeField] float rotateSpeed = 200f;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        // Move the projectile in the direction it's facing
        //transform.position += speed * Time.deltaTime * transform.right;

        //Homing projectile
        if (target == null)
            transform.position += speed * Time.deltaTime * transform.right;
     
        var dir = (target.position - transform.position).normalized;
        float rotateAmount = Vector3.Cross(dir, transform.right).z;

        rb.angularVelocity = -rotateAmount * rotateSpeed;
        rb.linearVelocity = transform.right * speed;
        
       
    }

    public void SetTarget(Transform target)
    {
        this.target = target;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy")) return;
        // Check if the collided object has the "Player" tag
        if (collision.CompareTag("Player"))
        {
      
            HealthManager playerHealth = collision.GetComponent<HealthManager>();
            if (!playerHealth.isDead)
            {
                playerHealth.TakeDamage(Random.Range(5, 10));
            }
        }
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        //
        anim.SetTrigger("explode");

    }

    public void DestroyProjectile()
    {
        Destroy(gameObject);
    }
}
