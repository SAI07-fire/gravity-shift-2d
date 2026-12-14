
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float jumpForce = 12f;

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool inverted = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                inverted ? -jumpForce : jumpForce
            );

            isGrounded = false;
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            inverted = !inverted;
            rb.gravityScale *= -1;

            transform.localScale = new Vector3(
                0.7f,
                inverted ? -0.7f : 0.7f,
                1f
            );

            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        float move = Input.GetAxisRaw("Horizontal");

        rb.linearVelocity = new Vector2(
            move * moveSpeed,
            rb.linearVelocity.y
        );
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Ground_main" ||
            collision.gameObject.name == "Ceiling_main")
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Ground_main" ||
            collision.gameObject.name == "Ceiling_main")
        {
            isGrounded = false;
        }
    }
}
