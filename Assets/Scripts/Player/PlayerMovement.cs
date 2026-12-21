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

    [Header("Jump Settings")]
    public float jumpVelocity;
    public float apexHeight;
    public float apexTime;
    public bool isJumping;
    private void Start()
    {
        //get the reference to the rigidbody component
        rb = GetComponent<Rigidbody2D>();

        //calculate acceeleration and deceleration based on max speed and time to reach max speed
        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;

        //calculate the jump based on the apex height and time to reach apex
        jumpVelocity = (2 * apexHeight) / apexTime;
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
        Jump();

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

    public void Jump()
    {
        if (isJumping)
        {
            velocity.y = jumpVelocity;

            isJumping = false;
        }
    }
}
