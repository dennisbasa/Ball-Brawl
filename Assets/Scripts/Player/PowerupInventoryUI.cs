using System;
using UnityEngine;
using UnityEngine.UI;

public class PowerupInventoryUI : MonoBehaviour
{
    [SerializeField] private PowerupInventory powerupInventory;
    [SerializeField] private Image[] images = new Image[2];

    private void Awake()
    {
        foreach(var image in images)
        {
            image.enabled = false;
        }

        gameObject.SetActive(false);
    }

    public void Initialize(PowerupInventory inventory)
    {
        powerupInventory = inventory;
        powerupInventory.OnPowerupPickup += RefreshUI;
        gameObject.SetActive(true);
    }
    private void OnDisable()
    {
        if (powerupInventory is not null)
            powerupInventory.OnPowerupPickup -= RefreshUI;
    }

    private void RefreshUI()
    {
        for (int i = 0; i < images.Length; i++)
        {
            var powerup = powerupInventory.powerupModifiers[i];
            if (powerup is not null)
            {
                images[i].sprite = powerup.Sprite;
                images[i].enabled = true;
            }
            else
            {
                images[i].sprite = null;
                images[i].enabled = false;
            }
        }
    }
}
