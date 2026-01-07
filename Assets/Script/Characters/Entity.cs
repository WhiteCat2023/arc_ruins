using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Entity : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpDistance;
    [SerializeField] private float horizontal;
    [SerializeField] private float raycastdetection;
    [SerializeField] private LayerMask whatIsGround;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Jump();
    }
    protected virtual void Walk(float horizontal)
    {
        rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);
    }

    //Method for enemies walking
    //protected virtual void Walk()
    //{
    //    rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);
    //}

    protected virtual void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpDistance);
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.Raycast(transform.position, Vector3.down, raycastdetection, whatIsGround);
    }
}
