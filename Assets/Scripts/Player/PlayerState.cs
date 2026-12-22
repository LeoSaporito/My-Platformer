using System;
using UnityEngine;

public class PlayerState : MonoBehaviour
{
    public enum CharacterState
    {
        idle,
        walking,
        jumping,
        falling,
    }

    [Header("References")]
    private PhysicsObject physicsObject;

    [Header("Data")]
    public CharacterState state;
    public Action onStateChanged;
    public CharacterState CurrentState { get; private set; } = CharacterState.idle;
    
    void Start()
    {
        physicsObject = GetComponent<PhysicsObject>();        
    }
    private void Update()
    {
        if (!physicsObject.isGrounded)
        {
            if (physicsObject.velocity.y > 0 && CurrentState != CharacterState.jumping)
            {
                ChangeState(CharacterState.jumping);
            }
            else if (physicsObject.velocity.y < 0 && CurrentState != CharacterState.falling)
            {
                ChangeState(CharacterState.falling);
            }
        }
        else
        {
            if (physicsObject.velocity.x != 0 && CurrentState != CharacterState.walking)
            {
                ChangeState(CharacterState.walking);
            }
            else if (physicsObject.velocity.x == 0 && CurrentState != CharacterState.idle)
            {
                ChangeState(CharacterState.idle);
            }
        }
    }
    private void ChangeState(CharacterState state)
    {
        CurrentState = state;
        onStateChanged?.Invoke();
    }
}
