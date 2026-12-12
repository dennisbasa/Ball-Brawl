using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    public Vector2 MoveInput {get; private set;}
    public event Action OnJumpPress;
    public event Action<int> OnPowerupUse;
    public static bool CanMove = true;
    

    public void OnMove(InputValue inputValue)
    {
        if (!CanMove) return;
        MoveInput = inputValue.Get<Vector2>();
    }

    public void OnJump(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            OnJumpPress?.Invoke();
        }
    }

    public void OnUsePowerup1(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            OnPowerupUse?.Invoke(0);
        }
    }

    public void OnUsePowerup2(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            OnPowerupUse?.Invoke(1);
        }
    }
}
