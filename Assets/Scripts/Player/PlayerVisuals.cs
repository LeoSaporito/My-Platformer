using UnityEngine;

public class PlayerVisuals : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public PlayerState playerState;

    private readonly int idleStateHash = Animator.StringToHash("Idle");
    private readonly int walkingStateHash = Animator.StringToHash("Walking");
    private readonly int jumpingStateHash = Animator.StringToHash("Jumping");
    private readonly int fallingStateHash = Animator.StringToHash("Falling");

    private void OnEnable()
    {
        playerState.onStateChanged += UpdateAnimatorState;
    }
    private void UpdateAnimatorState()
    {
        switch(playerState.CurrentState)
        {
            case PlayerState.CharacterState.idle:
                animator.Play(idleStateHash);
                break;
            case PlayerState.CharacterState.walking:
                animator.Play(walkingStateHash);
                break;
            case PlayerState.CharacterState.jumping:
                animator.Play(jumpingStateHash);
                break;
            case PlayerState.CharacterState.falling:
                animator.Play(fallingStateHash);
                break;
        }
    }
    public void FlipDirection(int direction)
    {
        if(direction > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if(direction < 0)
        {
            spriteRenderer.flipX = true;
        }
    }
    private void OnDisable()
    {
        playerState.onStateChanged -= UpdateAnimatorState;
    }
}
