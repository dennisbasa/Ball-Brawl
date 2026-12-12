using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class HexGridGenerator : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private GameObject hexPrefab;
    [SerializeField] private int radius = 10;
    [SerializeField] private float hexSize = 1f;
    
    private const string LayerName = "Platform";
    private readonly List<GameObject> miniPlatforms = new();
    [SerializeField] private int remainingTiles = 0;
    public List<GameObject> AvailableTiles { get; private set; } = new();

    private void Awake()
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
        AvailableTiles = miniPlatforms.FindAll(tile =>
            tile is not null &&
            tile.transform.position.y >= transform.position.y
        );
        
        remainingTiles = AvailableTiles.Count;
        if (number <= 0 || number > remainingTiles)
            return null;

        var selectedTiles = new List<GameObject>();

        while (selectedTiles.Count < number)
        {
            int index = Random.Range(0, AvailableTiles.Count);

            selectedTiles.Add(AvailableTiles[index]);
            AvailableTiles.RemoveAt(index);
        }
        remainingTiles = AvailableTiles.Count;
        return selectedTiles;
    }
}
