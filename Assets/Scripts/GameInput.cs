using UnityEngine;
using System;

using UnityEngine;

public class GameInput : MonoBehaviour
{
    // singleton
    public static GameInput Instance { get; private set; }

    private PlayerInputAction playerInputAction;

    public event EventHandler OnPlayerAttack;

    private void Awake()
    {
        Instance = this;

        playerInputAction = new PlayerInputAction();
        playerInputAction.Enable();

        playerInputAction.Combat.Attack.started += PlayerAttack_started;
    }

    private void PlayerAttack_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {

        OnPlayerAttack?.Invoke(this,EventArgs.Empty);
    }

    private void OnDestroy()
    {
        if (playerInputAction != null)
        {
            playerInputAction.Player.Disable(); // отключение ввода
            playerInputAction.Dispose();       // освобождение ресурсов
        }
    }

    public Vector2 GetMovementVector()
    {
        Vector2 inputVector = playerInputAction.Player.Move.ReadValue<Vector2>();
        return inputVector;
    }
}