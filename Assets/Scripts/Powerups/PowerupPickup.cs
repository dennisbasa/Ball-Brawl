using UnityEngine;

public class PowerupPickup : MonoBehaviour
{

    [SerializeField] private PowerupModifier powerUp;
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.TryGetComponent<PowerupInventory>(out var handler))
        {
            if (handler.StorePowerup(powerUp))
            {
                Destroy(gameObject);
            }
        }
    }
}
