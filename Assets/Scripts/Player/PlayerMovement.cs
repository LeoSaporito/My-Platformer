using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    //References
    #region
    [Header("References")]
    private Rigidbody2D rb;
    private PhysicsObject physicsObject;    
    private PlayerVisuals playerVisuals;
    #endregion
    
    //Data
    #region
    [Header("Data")]
    public Vector2 velocity;
    #endregion

    //Movement Settings
    #region
    [Header("Movement Settings")]
    public Vector2 directionalInput;
    #endregion

    //Acceleration & Deceleration
    #region
    [Header("Acceleration & Deceleration")]
    public float maxSpeed;
    private float acceleration;
    public float accelerationTime;
    private float deceleration;
    public float decelerationTime;
    #endregion

    //Jump Settings
    #region
    [Header("Jump Settings")]
    private float jumpVelocity;
    public float apexHeight;
    public float apexTime;
    [HideInInspector] 
    public bool isJumping;
    #endregion
    private void Start()
    {
        //get the reference to the rigidbody component
        rb = GetComponent<Rigidbody2D>();
        //get the reference to the PhysicsObject component
        physicsObject = GetComponent<PhysicsObject>();
        playerVisuals = GetComponentInChildren<PlayerVisuals>();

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
            playerVisuals.FlipDirection(1);
        }
        if (directionalInput.x < 0f)
        {
            playerInput.x += -1f;
            playerVisuals.FlipDirection(-1);
        }

        if (isJumping)
        {
            Jump();            
        }

        MovementUpdate(playerInput);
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

        physicsObject.Movement(velocity.x);
    }
    public void Jump()
    {          
        physicsObject.Jump(jumpVelocity);
        isJumping = false;        
    }
}
