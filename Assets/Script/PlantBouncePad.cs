using UnityEngine;

public class PlantBouncePad : MonoBehaviour
{
    [SerializeField] private float bounce = 20f;
    private Animator anim;
    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * bounce, ForceMode2D.Impulse);
            anim.SetTrigger("bounce");
        }
    }
}
