using UnityEngine;

public interface IKnockable
{
    public abstract void ApplyKnockback(Vector3 direction, float force);
}
