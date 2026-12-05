using System.Runtime.CompilerServices;
using UnityEditor.Callbacks;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{

    [SerializeField] private float knockbackForce = 10f;
    [SerializeField] private Rigidbody rb;
    private PowerUpHandler powerUpHandler;
    private void Awake()
    {
        powerUpHandler = GetComponent<PowerUpHandler>();
        rb = GetComponent<Rigidbody>();
    }

    private float GetKnockbackForce()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0;
        
        float knockbackMultiplier =  velocity.magnitude / Mathf.Sqrt(velocity.magnitude);
        float force = knockbackForce *  knockbackMultiplier;
        if(powerUpHandler?.ActivePowerUp is SuperKnockbackPowerup)
        {
           force = powerUpHandler.ActivePowerUp.ModifyMultiplier(knockbackForce);
        }
        return force;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.TryGetComponent<IKnockable>(out var knockable))
        {
            Vector3 dir = (collision.transform.position - transform.position).normalized;
            knockable.ApplyKnockback(dir, GetKnockbackForce());
            Debug.Log($"You Knock {collision.gameObject.name}");
        }
    }
}   
