using UnityEngine;

public class KnockbackReceiver : MonoBehaviour, IKnockable
{
    private Rigidbody rb;
    private PowerUpHandler handler;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        handler = GetComponent<PowerUpHandler>();
    }
    
    public void ApplyKnockback(Vector3 dir, float force)
    {
        if(rb == null) return;
        if(handler.ActivePowerUp is InvulnerabilityPowerup) return;
        rb.AddForce(dir * force, ForceMode.Impulse);
    }
}
