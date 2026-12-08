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
    [SerializeField] private PlayerJoiner playerJoiner;
    private PlayerInput[] registeredPlayers = new PlayerInput[4];

    private void Awake()
    {
        if (playerJoiner is null)
        {
            playerJoiner = FindAnyObjectByType<PlayerJoiner>();
        }

        registeredPlayers = playerJoiner.RegisteredPlayers;
    }
}
