using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [SerializeField] private HexGridGenerator platformGenerator;
    [SerializeField] private float respawnDelay = 3f;
    [SerializeField] private float respawnHeight = 2f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(LocateSafeLocation(other.gameObject));
        }
    }

    
    private IEnumerator LocateSafeLocation(GameObject player)
    {
        yield return new WaitForSeconds(respawnDelay);

        List<Transform> safePlatforms = new();

        foreach (var tile in platformGenerator.AvailableTiles)
        {
            if (tile is null || !tile.activeInHierarchy)
                continue;

            if (tile.TryGetComponent<Platform>(out var platform))
            {
                if (platform.IsSafe)
                {
                    safePlatforms.Add(tile.transform);
                }
            }
        }

        if (safePlatforms.Count == 0)
            yield break;

        int index = Random.Range(0, safePlatforms.Count);

        Transform respawnLocation = safePlatforms[index];
        
        player.transform.position =
            respawnLocation.position + Vector3.up * respawnHeight;
        
    }

}