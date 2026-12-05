using UnityEngine;
[CreateAssetMenu(fileName = "PowerupModifier", menuName = "Scriptable Objects/PowerupModifier/SpeedBoost")]

public class SpeedBoostPowerup : PowerupModifier
{
    [SerializeField] private float multiplier = 2f;
    public float Multiplier => multiplier;
    public override void ApplyModifier(GameObject target)
    {
        if(target.TryGetComponent<PowerUpHandler>(out var handler))
        {
            handler.AddPowerUp(this);
        } 
    }
    public override float ModifyMultiplier(float value)
    {
        return value * Multiplier;
    }
}
