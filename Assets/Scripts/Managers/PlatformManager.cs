using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;


public class PlatformManager : MonoBehaviour
{
    
    [Header("References")]
    [SerializeField] private HexGridGenerator platformGenerator;
    public List<GameObject> platforms = new();
    
    
    [Header("Platform Settings")]
    [SerializeField] private float dropHeight = 20f;
    [SerializeField] private float  descendDuration = 10f;
    
    
    [Header("Platform Shake Settings")]
    [SerializeField] private float shakeDuration = 1.5f;
    [SerializeField] private float shakeMagnitude = 0.5f;
    private Coroutine routine;
    bool hasStarted = false;
    [SerializeField] private float matchTimer = 180f;
    [SerializeField] private float elapsedTime = 0;
    private void Awake()
    {
        if (platformGenerator == null)
        {
            platformGenerator = GetComponent<HexGridGenerator>();
        }
    }

    private void Start()
    {
        StartCoroutine(PlatformCycle());
    }

    private void Update()
    {
        StartCoroutine(MatchTimer());
    }

    private IEnumerator MovePlatforms(Vector3[] tiles)
    {
        bool isMoving = true;
        while (isMoving)
        {
            isMoving = false;
            for (int i = 0; i < tiles.Length; i++)
            {
                Transform tile = platforms[i].transform;
                tile.position =
                    Vector3.MoveTowards(
                        platforms[i].transform.position,
                        tiles[i],
                        descendDuration * Time.deltaTime
                    );

                if (platforms[i].transform.position != tiles[i])
                {
                    isMoving = true;
                }
            }
            yield return null;
        }
    }

    private IEnumerator ShakePlatforms(Vector3[] tiles)
    {
        float elapsedTime = 1f;
        while (elapsedTime < shakeDuration)
        {
            for (int i = 0; i < tiles.Length; i++)
            {
                var shakeOffset = UnityEngine.Random.insideUnitSphere * shakeMagnitude;
                platforms[i].transform.position = tiles[i] + shakeOffset;
            }
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        for (int i = 0; i < tiles.Length; i++)
        {
            platforms[i].transform.position = tiles[i];
        }
    }
    
    private Vector3[] GetPlatformPositions()
    {
        Vector3[] positions = new Vector3[platforms.Count];

        for (int i = 0; i < platforms.Count; i++)
        {
            positions[i] = platforms[i].transform.position;
        }

        return positions;
    }

    private Vector3[] GetDropPos(Vector3[] originalTilePos)
    {
        var dropPos = new Vector3[originalTilePos.Length];

        for (int i = 0; i < originalTilePos.Length; i++)
        {
            dropPos[i] = originalTilePos[i] + Vector3.down * dropHeight;
        }
        return dropPos;
    }

    private IEnumerator PlatformCycle()
    {
        var random = UnityEngine.Random.Range(3, 8);
        platforms = platformGenerator.SelectTiles(random);
        
        Vector3[] orignalPos = GetPlatformPositions();

        yield return ShakePlatforms(orignalPos);

        Vector3[] dropPos = GetDropPos(orignalPos);
        yield return MovePlatforms(dropPos);

        if (elapsedTime <= 10f)
        {
            yield return new WaitForSeconds(3.0f);
            yield return MovePlatforms(orignalPos);
            yield return new WaitForSeconds(3.0f);
            yield return StartCoroutine(PlatformCycle());
        }
        else
        {
            for (int i = 0; i < elapsedTime; i++)
            {
                yield return new WaitForSeconds(3.0f);
                yield return StartCoroutine(PlatformCycle());
            }
        }
        
    }
    
    //TO DO LIST
    // Create Cycle that depends on matchstate
    private IEnumerator MatchTimer()
    {
        if (elapsedTime < matchTimer)
        {
            elapsedTime += Time.deltaTime;
        }

        yield return null;
    }
}
