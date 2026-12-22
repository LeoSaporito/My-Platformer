using UnityEngine;

public class PhysicsObject : MonoBehaviour
{
    [Header("References")]
    public Rigidbody2D rb;

    [Header("Data")]
    public Vector2 velocity;

    [Header("Gravity Settings")]
    public float gravity;
    public float apexHeight;
    public float apexTime;
    public float terminalVelocity;

    [Header("Ground Check")]
    public bool IsGrounded { get; private set; }
    public Vector3 groundCheckOffset;
    public Vector3 groundCheckSize;
    public LayerMask groundCheckLayer;
    private void Start()
    {
        //get the reference to the rigidbody component
        rb = GetComponent<Rigidbody2D>();
        //set the gravity of the rigidbody to 0 so that we can manually apply gravity
        rb.gravityScale = 0f;

        //calculate the gravity based on apex height and time to reach apex
        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
        //calculate the terminal velocity based on gravity and time to reach apex
        terminalVelocity = gravity * apexTime;
    }    
    public void SimulateUpdate()
    {
        GroundCheck();
    }
    public void SimulatePhysics()
    {
        Gravity();

        //apply the velocity to the rigidbody
        rb.linearVelocity = velocity;
    }
    public bool Jump(float jumpForce)
    {
        velocity.y = jumpForce;
        IsGrounded = false;

        return true;
    }
    public void CutJump(float multiplier)
    {
        if (velocity.y > 0f)
        {
            velocity.y *= multiplier;
        }
    }
    public float GetJumpVelocity(float height)
    {
        return Mathf.Sqrt(2f * Mathf.Abs(gravity) * height);
    }
    public void Movement(float velocityX)
    {
        velocity.x = velocityX;
    }
    public void Gravity()
    {
        //apply gravity to the velocity if the object is not grounded
        if (!IsGrounded)
        {
            velocity.y += gravity * Time.fixedDeltaTime;
            velocity.y = Mathf.Clamp(velocity.y, terminalVelocity, velocity.y);
        }
        else
        {
            velocity.y = 0;
        }
    }
    public void GroundCheck()
    {
        //if the object is moving upwards, it is not grounded
        if (velocity.y > 0)
        {
            IsGrounded = false;
            return;
        }
        //check if the object is grounded
        IsGrounded = Physics2D.OverlapBox(transform.position + groundCheckOffset, groundCheckSize, 0, groundCheckLayer);
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + groundCheckOffset, groundCheckSize);
    }
}
