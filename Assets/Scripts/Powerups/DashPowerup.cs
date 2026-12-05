using UnityEngine;
[CreateAssetMenu(fileName = "PowerupModifier", menuName = "Scriptable Objects/PowerupModifier/Dash")]
public class DashPowerup : PowerupModifier
{
    public override void ApplyModifier(GameObject target)
    {
        if(target.TryGetComponent<PowerUpHandler>(out var handler) && target.TryGetComponent<PlayerController>(out var player))
        {
            handler.AddPowerUp(this);
            player.InitiateDash(Duration);
        }
    }
}
