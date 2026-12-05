using UnityEngine;
using System.Collections;

public class PowerUpHandler : MonoBehaviour
{
    public PowerupModifier ActivePowerUp { get; private set; }
    private Coroutine powerUpCoroutine;

 
    public void AddPowerUp(PowerupModifier powerUp)
    {
    
        if(ActivePowerUp != null)
        {
            ActivePowerUp = null;
            powerUpCoroutine = null;
            ActivePowerUp = powerUp;
        }else
            ActivePowerUp = powerUp;

        if (powerUpCoroutine != null)
        {
            StopCoroutine(powerUpCoroutine);
        }

        powerUpCoroutine = StartCoroutine(
            RemoveAfterDuration(powerUp)
        );
    }

    private IEnumerator RemoveAfterDuration(PowerupModifier powerUp)
    {
        yield return new WaitForSeconds(powerUp.Duration);

        if (ActivePowerUp == powerUp)
        {
            ActivePowerUp = null;
        }
        powerUpCoroutine = null;
    }
    
    public void EndPowerup()
    {
        if(ActivePowerUp != null)
        {
            ActivePowerUp = null;
            powerUpCoroutine = null;
        }
    }
}
