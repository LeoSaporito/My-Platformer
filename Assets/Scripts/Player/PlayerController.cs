using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public PlayerMovement playerMovement;
    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        playerMovement.directionalInput = context.ReadValue<Vector2>();
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            playerMovement.OnJumpPressed();
        }
        if (context.canceled)
        {
            playerMovement.OnJumpReleased();
        }
    }
}
