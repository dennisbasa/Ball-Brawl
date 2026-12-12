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
    
    [Header("Platform Settings")]
    [SerializeField] private float dropHeight = 20f;
    [SerializeField] private float  descendSpeed = 10f;
    [SerializeField] private float cycleDelay = 3.0f;
    
    [Header("Platform Drop Settings")]
    [SerializeField] private int minimumPlatform = 3;
    [SerializeField] private int maxPlatform = 8;
    
    
    [Header("Platform Shake Settings")]
    [SerializeField] private float shakeDuration = 1.5f;
    [SerializeField] private float shakeMagnitude = 0.5f;

    [SerializeField] private float matchTimer = 180f;
    [SerializeField] private float elapsedTime = 0;
    [SerializeField] private float permanentFallStartTime  = 160f;
    
    public List<GameObject> platforms = new();
    public List<Platform> activePlatforms = new();
    private Platform platformHandler;
    
    
    private void Awake()
    {
        if (platformGenerator == null)
        {
            platformGenerator = GetComponent<HexGridGenerator>();
        }
    }

    public void InitiatePlatformCycle()
    {
        StartCoroutine(PlatformCycle());
    }

    public void StopPlatformCycle()
    {
        
    }
    
    private IEnumerator MovePlatforms(Vector3[] tiles)
    {
        bool isMoving = true;
        SetPlatformState(Platform.PlatformState.Moving);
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
                        descendSpeed * Time.deltaTime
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
        float shakeElapsedTime = 1f;
        SetPlatformState(Platform.PlatformState.Shaking);
        while (shakeElapsedTime < shakeDuration)
        {
            for (int i = 0; i < tiles.Length; i++)
            {
                var shakeOffset = UnityEngine.Random.insideUnitSphere * shakeMagnitude;
                platforms[i].transform.position = tiles[i] + shakeOffset;
            }
            
            shakeElapsedTime += Time.deltaTime;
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
        while (true)
        {
            var random = UnityEngine.Random.Range(minimumPlatform, maxPlatform);
            platforms = platformGenerator.SelectTiles(random);
            
            if(platforms is null || platforms.Count == 0) 
                yield break;
            
            CachePlatforms();
            
            Vector3[] originalPos = GetPlatformPositions();

            yield return ShakePlatforms(originalPos);

            Vector3[] dropPos = GetDropPos(originalPos);
            yield return MovePlatforms(dropPos);
            SetPlatformState(Platform.PlatformState.Fallen);
            SetActivePlatforms(false);

            if (elapsedTime >= permanentFallStartTime )
                continue;
            
            yield return new WaitForSeconds(cycleDelay);
            SetActivePlatforms(true);
            yield return MovePlatforms(originalPos);
            SetPlatformState(Platform.PlatformState.Idle);

        }
    }
    
    private void MatchTimer()
    {
        if (elapsedTime < matchTimer)
        {
            elapsedTime += Time.deltaTime;
        }
    }
    private void CachePlatforms()
    {
        activePlatforms.Clear();
        foreach (var tile in platforms)
            if (tile.TryGetComponent<Platform>(out var p))
                activePlatforms.Add(p);
    }
    private void SetActivePlatforms(bool state)
    {
        foreach (var platform in platforms)
        {
            platform.SetActive(state);
        }
    }

    private void SetPlatformState(Platform.PlatformState newState)
    {
        foreach (var platform in activePlatforms)
            platform.OnPlatformChangeState(newState);
    }
    
    
}
