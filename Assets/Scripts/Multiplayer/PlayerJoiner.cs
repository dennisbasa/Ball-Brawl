using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerJoiner : MonoBehaviour
{
    [SerializeField] private PlayerInputManager playerInputManager;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private PowerupInventoryUI[] inventoryUIPrefabs = new PowerupInventoryUI[4];
    [SerializeField] private PlayerInput[] playerInput = new PlayerInput[4];
    public PlayerInput[] RegisteredPlayers => playerInput;
    private bool keyboardJoined = false;
    private HashSet<Gamepad> gamepadJoined = new();
 

    private void Awake()
    {
        playerInputManager = GetComponent<PlayerInputManager>();
    }
    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (keyboardJoined) return;
            CreatePlayer("Keyboard", Keyboard.current);
            keyboardJoined = true;
        }
        
        foreach (var gamepad in Gamepad.all)
        {
            if (gamepad.buttonSouth.wasPressedThisFrame)
            {
                if (!gamepadJoined.Contains(gamepad))
                {
                    CreatePlayer("Gamepad", gamepad);
                    gamepadJoined.Add(gamepad);
                }
            }
        }
    }

    private void CreatePlayer(string controlSchemeName, InputDevice device)
    {
        if (!HasAvailableSlot()) return;
        var player = PlayerInput.Instantiate(
            playerPrefab,
            controlScheme: controlSchemeName,
            pairWithDevice: device
            );

        RegisterPlayer(player);
        var inventory = player.GetComponent<PowerupInventory>();
        inventoryUIPrefabs[player.playerIndex].Initialize(inventory);
        player.name = $"Player {player.playerIndex + 1}";
    }

    private bool HasAvailableSlot()
    {
        foreach (var player in playerInput)
        {
            if (player is null)
                return true;
        }
        return false;
    }

    private void RegisterPlayer(PlayerInput player)
    {
        for (var i = 0; i < playerInput.Length; i++)
        {
            if (playerInput[i] is not null) continue;
            playerInput[i] = player;
            break;
        }
    }
}
