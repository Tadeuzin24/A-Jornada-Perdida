
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f;
    public float leftLimit = 2f;
    public float rightLimit = 5f;

    private bool movingRight = true;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float direction = movingRight ? 1f : -1f;

        rb.MovePosition(
            rb.position + Vector2.right * direction * speed * Time.fixedDeltaTime
        );

        if (rb.position.x >= rightLimit)
            movingRight = false;

        if (rb.position.x <= leftLimit)
            movingRight = true;
    }
}
