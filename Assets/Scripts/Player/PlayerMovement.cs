using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    private Rigidbody2D rb;

    [Header("Movement Settings")]
    public Vector2 directionalInput;
    public Vector2 velocity;

    [Header("Acceleration & Deceleration")]
    public float maxSpeed;
    public float acceleration;
    public float accelerationTime;
    public float deceleration;
    public float decelerationTime;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;
    }
    private void Update()
    {
        Vector2 playerInput = new Vector2();
        if (directionalInput.x > 0f)
        {
            playerInput.x += 1f;
        }
        if (directionalInput.x < 0f)
        {
            playerInput.x += -1f;
        }

        MovementUpdate(playerInput);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = velocity;
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        if (playerInput.x != 0f)
        {
            velocity.x += playerInput.x * Time.deltaTime * acceleration;
            velocity.x = Mathf.Clamp(velocity.x, -maxSpeed, maxSpeed);
        }
        else
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, deceleration * Time.deltaTime);
        }
    }
}
