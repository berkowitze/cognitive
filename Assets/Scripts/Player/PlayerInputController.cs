using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

[RequireComponent(typeof(PlayerInput))]
public class PlayerInputController : MonoBehaviour
{
    public Vector2 MovementInput { get; private set; }
    public Vector2 MouseLookInput { get; private set; }

    [ReadOnly(true)] public bool ignoreMovementInputs = false;

    public event Action OnActionPressed;
    public event Action OnActionUnpressed;
    public event Action OnJumpPressed;
    public event Action OnDashPressed;
    public event Action OnCrouchPressed;
    public event Action OnCrouchUnpressed;
    public event Action OnInteractPressed;
    public event Action OnRotatePressed;
    public event Action OnRotateUnpressed;

    void Start()
    {
        GetComponent<PlayerInput>().currentActionMap.Enable();
        // disable UI map
        GetComponent<PlayerInput>().actions.FindActionMap("UI").Disable();
    }

    void OnEnable()
    {
        InputActionMap actionMap = GetComponent<PlayerInput>().currentActionMap;
        actionMap.FindAction("Crouch").performed += CrouchPressed;
        actionMap.FindAction("Crouch").canceled += CrouchUnpressed;
        actionMap.FindAction("Action").performed += ActionPressed;
        actionMap.FindAction("Action").canceled += ActionUnpressed;
        actionMap.FindAction("Rotate").performed += RotatePressed;
        actionMap.FindAction("Rotate").canceled += RotateUnpressed;
        MovementInput = new Vector2(0, 0);
        MouseLookInput = new Vector2(0, 0);
    }

    void OnMove(InputValue inputValue)
    {
        if (ignoreMovementInputs) return;
        MovementInput = inputValue.Get<Vector2>();
    }

    void OnLook(InputValue inputValue)
    {
        if (ignoreMovementInputs) return;
        MouseLookInput = inputValue.Get<Vector2>();
    }

    void OnJump(InputValue inputValue)
    {
        if (ignoreMovementInputs) return;
        if (inputValue.isPressed)
        {
            OnJumpPressed?.Invoke();
        }
    }

    void OnDash(InputValue inputValue)
    {
        if (ignoreMovementInputs) return;
        if (inputValue.isPressed)
        {
            OnDashPressed?.Invoke();
        }
    }

    void OnPause(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {

            GameManager.Instance.TogglePauseMenu();
        }
    }

    void OnUnpause(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            GameManager.Instance.TogglePauseMenu();
        }
    }

    void OnCancel(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            GameManager.Instance.TogglePauseMenu();
        }
    }

    void CrouchPressed(CallbackContext ctx)
    {
        if (ignoreMovementInputs) return;
        OnCrouchPressed?.Invoke();
    }

    void CrouchUnpressed(CallbackContext ctx)
    {
        // if ignoreMovementInputs is true, we should still uncrouch the player otherwise
        // they will never uncrouch... there's better ways to handle this though
        // TODO: fix this
        OnCrouchUnpressed?.Invoke();
    }

    void RotatePressed(CallbackContext ctx)
    {
        if (ignoreMovementInputs) return;
        OnRotatePressed?.Invoke();
    }

    void RotateUnpressed(CallbackContext ctx)
    {
        if (ignoreMovementInputs) return;
        OnRotateUnpressed?.Invoke();
    }

    public void IgnoreMovementInputs()
    {
        // clear out existing movement and mouse input
        MovementInput = new Vector2(0, 0);
        MouseLookInput = new Vector2(0, 0);
        ignoreMovementInputs = true;
    }

    public void AllowMovementInputs()
    {
        ignoreMovementInputs = false;
    }

    void ActionPressed(CallbackContext ctx)
    {
        if (ignoreMovementInputs) return;
        OnActionPressed?.Invoke();
    }

    void ActionUnpressed(CallbackContext ctx)
    {
        if (ignoreMovementInputs) return;
        OnActionUnpressed?.Invoke();
    }

    void OnInteract(InputValue inputValue)
    {
        if (ignoreMovementInputs) return;
        if (inputValue.isPressed)
        {
            OnInteractPressed?.Invoke();
        }
    }
#if UNITY_EDITOR
    void OnSkipLine(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            GameManager.Instance.SkipDialogLine();
        }
    }

    void OnSkipTimeline(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            GameManager.Instance.SkipTimeline();
        }
    }

    void OnGivePipe(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            PlayerInventoryController inventoryController = GameManager.Instance.GetPlayerInventoryController();
            inventoryController.AddItem(InventoryItem.PIPE);
            inventoryController.AddItem(InventoryItem.DASH_PACK);
        }
    }

    void OnNextForceMoveLocation(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            GameManager.Instance.GetPlayerMovementController().NextForceMoveLocation();
        }
    }
#endif
}
