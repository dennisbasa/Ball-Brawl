using UnityEngine;

public class Platform : MonoBehaviour
{
    public enum PlatformState
    {
        Idle,
        Shaking,
        Moving,
        Fallen
    }

    public PlatformState CurrentPlatformState { get; private set; } = PlatformState.Idle;
    public bool IsSafe => CurrentPlatformState == PlatformState.Idle;
    
    public void OnPlatformChangeState(PlatformState newState)
    {
        CurrentPlatformState = newState;
    }
    
}