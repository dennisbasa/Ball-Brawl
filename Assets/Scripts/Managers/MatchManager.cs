using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MatchManager : MonoBehaviour
{
    public enum MatchState
    {
        Lobby,
        Countdown,
        Playing,
        MatchOver
    }

    public static MatchManager Instance { get; private set; }
    public MatchState CurrentMatchState { get; private set; }
    
    [Header("References")]
    [SerializeField] private PlatformManager platformManager;
    [SerializeField] private PlayerJoiner playerJoiner;
    public PlayerInput[] RegisteredPlayers => playerJoiner != null ? 
        playerJoiner.RegisteredPlayers : 
        Array.Empty<PlayerInput>();
    public event Action<MatchState> OnMatchStateChanged;
    public InputAction onStartPress;
    private void Awake()
    {
        if (playerJoiner is null)
        {
            playerJoiner = FindAnyObjectByType<PlayerJoiner>();
        }

        if (Instance != this && Instance is not null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        platformManager = FindAnyObjectByType<PlatformManager>();
    }

    private void OnEnable()
    {
        if (onStartPress == null) return;
        onStartPress.performed += StartCountdown;
        onStartPress?.Enable();
    }

    private void OnDisable()
    {
        onStartPress?.Disable();
    }

    private void Start()
    {
        ChangeState(MatchState.Lobby);
    }
    private void ChangeState(MatchState newState)
    {
        CurrentMatchState = newState;
        OnMatchStateChanged?.Invoke(CurrentMatchState);
        
        switch (newState)
        {
            case MatchState.Lobby:
                InputReader.CanMove = false;
                break;
            case MatchState.Countdown:
                break;
            case MatchState.Playing:
                InputReader.CanMove = true;
                platformManager.InitiatePlatformCycle();
                break;
            case MatchState.MatchOver:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(newState), newState, null);
        }
        
    }

    private bool SufficientPlayers()
    {
        var players = 0;
        foreach (var player in RegisteredPlayers)
        {
            if (player is not null)
            {
                players++;
            }
        }
        return players >= 2;
    }
    
    private void StartGame()
    {
        if (CurrentMatchState != MatchState.Countdown) return;
        ChangeState(MatchState.Playing);
    }

    private void StartCountdown(InputAction.CallbackContext context)
    {
        if (CurrentMatchState != MatchState.Lobby) return;
        if (!SufficientPlayers()) return;
        StartCoroutine(OnCountdown());
    }
    private IEnumerator OnCountdown()
    {
        ChangeState(MatchState.Countdown);
        yield return new WaitForSeconds(10.0f);
        StartGame();
    }
}
