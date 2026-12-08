
using System.Collections;
using System.Collections.Generic;
using Unity.InferenceEngine;
using UnityEngine;
using Random = UnityEngine.Random;

public class HexGridGenerator : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private GameObject hexPrefab;
    [SerializeField] private int radius = 10;
    [SerializeField] private float hexSize = 1f;

    [Header("Platform Animation")]
    [SerializeField] private float interval = 5f;
    [SerializeField] private float riseHeight = 20f;
    [SerializeField] private float riseDuration = 2f;
    private const string LayerName = "Platform";
    private readonly List<GameObject> miniPlatforms = new();

    private void Start()
    {
        GeneratePlatform();
    }

    private void GeneratePlatform()
    {
        for (int x = -radius; x <= radius; x++)
        {
            for (int z = -radius; z <= radius; z++)
            {
                float xPos = x * hexSize * 1.5f;
                float zPos = z * hexSize * Mathf.Sqrt(3f);

                if (x % 2 != 0)
                {
                    zPos += hexSize * Mathf.Sqrt(3f) / 2f;
                }

                Vector3 position = new Vector3(xPos, transform.position.y, zPos);

                if (Vector3.Distance(Vector3.zero, position) <= radius * hexSize * 1.5f)
                {
                    GameObject platform = Instantiate(
                        hexPrefab,
                        position,
                        hexPrefab.transform.rotation,
                        transform
                    );

                    miniPlatforms.Add(platform);
                    platform.gameObject.layer = LayerMask.NameToLayer(LayerName);
                }
            }
        }
    }

    //returns a certain number of tiles without duplication
    public List<GameObject> SelectTiles(int number)
    {   
        var selectedTiles = new List<GameObject>();
        
        while (selectedTiles.Count < number)
        {
            int index = Random.Range(0, miniPlatforms.Count);
            GameObject tiles = miniPlatforms[index];

            if (!selectedTiles.Contains(tiles) && tiles.transform.position.y > transform.position.y)
            {
                selectedTiles.Add(tiles);
            }
        }
        return selectedTiles;
    }
}
