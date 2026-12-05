using System;
using System.Collections.Generic;
using UnityEngine;

public class PowerupInventory : MonoBehaviour
{
    public PowerupModifier[] powerupModifiers = new PowerupModifier[MaxSlot];
    private const int MaxSlot = 2;
    private InputReader inputReader;
    public event Action OnPowerupPickup;
    public bool StorePowerup(PowerupModifier powerup)
    {
        for (int i = 0; i < powerupModifiers.Length; i++)
        {
            if (powerupModifiers[i] is not null) continue;
            powerupModifiers[i] = powerup;
            OnPowerupPickup?.Invoke();
            return true;
        }
        return false;
    }

    public void UsePowerup(int slot)
    {
        var powerup = powerupModifiers[slot];
        if(powerup is null) return;
        powerup.ApplyModifier(gameObject);
        powerupModifiers[slot] = null;
        OnPowerupPickup?.Invoke();
    }
    
}
