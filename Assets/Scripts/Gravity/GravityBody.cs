using UnityEngine;

public class GravityBody : MonoBehaviour
{
    [Header("References")]
    private Rigidbody2D rb;
    [Header("Gravity Settings")]
    public float gravity;
    public float apexHeight;
    public float apexTime;
    public float yVelocity;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
    }

    private void FixedUpdate()
    {
        yVelocity += gravity * Time.fixedDeltaTime;

        rb.linearVelocityY = yVelocity;
    }
}
