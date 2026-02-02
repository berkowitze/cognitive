using UnityEngine;
using Assets.Scripts.Circuits;

[RequireComponent(typeof(PlayerInputController), typeof(PlayerInventoryController))]
public class PlayerActionController : MonoBehaviour
{
    private PlayerInputController playerInputController;

    private void Awake()
    {
        playerInputController = GetComponent<PlayerInputController>();
    }

    private void OnEnable()
    {
        playerInputController.OnActionPressed += OnActionPressed;
        playerInputController.OnActionUnpressed += OnActionUnpressed;
    }

    private void OnDisable()
    {
        playerInputController.OnActionPressed -= OnActionPressed;
        playerInputController.OnActionUnpressed -= OnActionUnpressed;
    }

    void OnActionPressed()
    {
        PlayerInventoryController playerInventoryController = GetComponent<PlayerInventoryController>();
        playerInventoryController.TakeAction();
        // // obviously terrible logic
        // CircuitEmitter[] circuitEmitters = FindObjectsByType<CircuitEmitter>(FindObjectsSortMode.None);
        // foreach (CircuitEmitter circuitEmitter in circuitEmitters)
        // {
        //     circuitEmitter.Toggle();
        // }
    }

    void OnActionUnpressed()
    {
    }
}
