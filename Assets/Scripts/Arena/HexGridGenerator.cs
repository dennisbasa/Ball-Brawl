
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
    private string layerName = "Platform";
    private readonly List<Transform> miniPlatforms = new();

    private void Start()
    {
        GeneratePlatform();
        for (int i = 0; i < 5; i++)
        {
            StartCoroutine(PlatformRoutine());
        }
        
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

                    miniPlatforms.Add(platform.transform);
                    platform.gameObject.layer = LayerMask.NameToLayer("Platform");
                }
            }
        }
    }

    private IEnumerator PlatformRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);

            int randomIndex = Random.Range(0, miniPlatforms.Count);

            Transform selectedPlatform = miniPlatforms[randomIndex];

            yield return StartCoroutine(RaisePlatform(selectedPlatform));
        }
    }

    private IEnumerator RaisePlatform(Transform platform)
    {
        Vector3 startPosition = platform.position;
        Vector3 targetPosition = startPosition + Vector3.down * riseHeight;

        float elapsedTime = 0f;

        while (elapsedTime < riseDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f,
                1f,
                elapsedTime / riseDuration
            );

            platform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            yield return null;
        }

        platform.position = targetPosition;
        StartCoroutine(RestorePlatform(platform));
    }

    private IEnumerator RestorePlatform(Transform platform)
    {
        yield return new WaitForSeconds(5f);
        platform.transform.position = new Vector3(
            platform.transform.position.x, 
            gameObject.transform.position.y, 
            platform.transform.position.z
            );
    }
}
