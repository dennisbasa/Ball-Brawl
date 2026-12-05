using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public enum States
    {
        Idle,
        Moving,
        Dash,
        Dead,
    }
    public States currentState;
    private InputReader inputReader;
    private PlayerMovement movement;
    private PowerupInventory powerupInventory;
    private void Awake()
    {
        inputReader = GetComponent<InputReader>();
        movement = GetComponent<PlayerMovement>();
        powerupInventory = GetComponent<PowerupInventory>();
    }

    private void OnEnable()
    {
        inputReader.OnPowerupUse += UsePowerup;
        inputReader.OnJumpPress += Jump;
    }

    private void OnDisable()
    {
        inputReader.OnPowerupUse -= UsePowerup;
        inputReader.OnJumpPress -= Jump;
    }

    private void Update()
    {
        switch(currentState)
        {
            case States.Idle:
                if (inputReader.MoveInput != Vector2.zero)
                    currentState = States.Moving;
                break;
            
            case States.Moving:
                if (inputReader.MoveInput == Vector2.zero)
                    currentState = States.Idle;
                break;
            case States.Dead:
                break;
            default:
                break;
        }
    }
    private void FixedUpdate()
    {
        switch(currentState)
        {
            case States.Idle:
                movement.Decelerate();
                break;
            case States.Moving:
                movement.Move(inputReader.MoveInput);
                break;
            case States.Dead:
                break;
            default:
                break;
        }
    }

    public void InitiateDash(float duration)
    {
        movement.OnDash(duration, inputReader.MoveInput);
    }

    private void UsePowerup(int slot)
    {
        powerupInventory.UsePowerup(slot);
    }

    private void Jump()
    {
        movement.InitJump(inputReader);
    }
}
