using System;
using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private PowerUpHandler handler;
    [SerializeField] private float acceleration = 5f;
    private float MaxSpeed => acceleration * 1.3f;
    [SerializeField] private float dashForce = 50f;
    private const float DecelerationRate = 10f;
    
    [SerializeField] private float jumpForce = 20f;
    private bool isGrounded; 

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        handler = GetComponent <PowerUpHandler>();
    }
    public void Move(Vector2 inputReader)
    {
        Vector3 direction = new Vector3(inputReader.x, 0f, inputReader.y).normalized;

        rb.AddForce(direction * GetMovementSpeed(), ForceMode.Acceleration);

        Vector3 horizontalVelocity = new Vector3(
            rb.linearVelocity.x,
            0f,
            rb.linearVelocity.z
        );

        if (horizontalVelocity.magnitude > MaxSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * MaxSpeed;

            rb.linearVelocity = new Vector3(
                horizontalVelocity.x,
                rb.linearVelocity.y,
                horizontalVelocity.z
            );
        }
        
    }

    private float GetMovementSpeed()
    {
        float currentSpeed = acceleration;
        
        if (handler.ActivePowerUp is not SpeedBoostPowerup speedBoostPowerup) return currentSpeed;
        
        currentSpeed = speedBoostPowerup.ModifyMultiplier(acceleration);
        return currentSpeed;

    }

    public void InitJump(InputReader inputReader)
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    public void Decelerate()
    {
        Vector3 targetVel = new(0, rb.linearVelocity.y, 0);

        rb.linearVelocity = Vector3.MoveTowards(
            rb.linearVelocity, 
            targetVel, 
            DecelerationRate * Time.fixedDeltaTime);
        
    }
    
    public void OnDash(float duration, Vector2 inputReader)
    {
        Vector3 direction = new Vector3(
            inputReader.x,
            0f,
            inputReader.y
        ).normalized;

        Vector3 velocity = direction * dashForce;

        rb.AddForce(velocity, ForceMode.VelocityChange);
        
        StartCoroutine(ResetVelocity(duration));
    }

    private IEnumerator ResetVelocity(float timer)
    {
        yield return new WaitForSeconds(timer);
        rb.linearVelocity = Vector3.zero;
    }
    
}
