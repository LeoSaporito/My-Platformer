using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    //References
    #region
    [Header("References")]
    private PhysicsObject physicsObject;    
    private PlayerVisuals playerVisuals;
    #endregion
    
    //Data
    #region
    [Header("Data")]
    public float horizontalVelocity;
    #endregion

    //Movement Settings
    #region
    [Header("Movement Settings")]
    public Vector2 directionalInput;
    #endregion

    //Acceleration & Deceleration
    #region
    [Header("Acceleration & Deceleration")]
    [SerializeField] private float maxSpeed;
    private float acceleration;
    public float accelerationTime;
    private float deceleration;
    public float decelerationTime;
    #endregion

    //Jump Settings
    #region
    [Header("Jump Settings")]
    [SerializeField] private int maxJumps = 2;
    
    public float firstJumpHeight;
    public float firstJumpTime;

    public float secondJumpHeight;

    [SerializeField] private float jumpCutMultiplier;

    private int jumpsRemaining;
    private float firstJumpVelocity;
    private float secondJumpVelocity;
    
    private bool canCutJump;    
    #endregion
    private void Awake()
    {
        //get the reference to the PhysicsObject component
        physicsObject = GetComponent<PhysicsObject>();
        playerVisuals = GetComponentInChildren<PlayerVisuals>();
    }
    private void Start()
    {
        //calculate acceeleration and deceleration based on max speed and time to reach max speed
        acceleration = maxSpeed / Mathf.Max(accelerationTime, 0.01f);
        deceleration = maxSpeed / Mathf.Max(decelerationTime, 0.01f);

        //calculate the jump velocity based on jump height and time to reach apex
        firstJumpVelocity = physicsObject.GetJumpVelocity(firstJumpHeight);
        secondJumpVelocity = physicsObject.GetJumpVelocity(secondJumpHeight);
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

        if (physicsObject.IsGrounded)
        {
            jumpsRemaining = maxJumps;
        } 

        MovementUpdate(playerInput);
    }
    private void MovementUpdate(Vector2 playerInput)
    {
        if (playerInput.x != 0f)
        {
            horizontalVelocity += playerInput.x * Time.deltaTime * acceleration;
            horizontalVelocity = Mathf.Clamp(horizontalVelocity, -maxSpeed, maxSpeed);
        }
        else
        {
            horizontalVelocity = Mathf.MoveTowards(horizontalVelocity, 0f, deceleration * Time.deltaTime);
        }

        physicsObject.Movement(horizontalVelocity);
    }
    public void OnJumpPressed()
    {
        if(jumpsRemaining <= 0) { return; }

        if (jumpsRemaining == maxJumps)
        {
            float jumpVelocity = physicsObject.GetJumpVelocity(firstJumpHeight);

            physicsObject.Jump(jumpVelocity);

            canCutJump = true;
        }
        else
        {
            float jumpVelocity = physicsObject.GetJumpVelocity(secondJumpHeight);

            physicsObject.Jump(jumpVelocity);

            canCutJump = false;
        }

        jumpsRemaining--;
    }
    public void OnJumpReleased()
    {
        if (canCutJump)
        {
            physicsObject.CutJump(jumpCutMultiplier);
            canCutJump = false;
        }
    }
}
