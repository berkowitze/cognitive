#nullable enable

using UnityEngine;

[RequireComponent(typeof(PlayerInputController))]
public class PlayerInteractionController : MonoBehaviour
{
    private PlayerInputController playerInputController = null!;
    private Interactable? primaryInteractable = null;

    private void Awake()
    {
        playerInputController = GetComponent<PlayerInputController>();
    }

    private void OnEnable()
    {
        playerInputController.OnInteractPressed += Interact;
    }

    private void OnDisable()
    {
        playerInputController.OnInteractPressed -= Interact;
    }

    public void SetPrimaryInteractable(Interactable interactable)
    {
        if (primaryInteractable == interactable) return;
        if (primaryInteractable != null) primaryInteractable.OnNoLongerPrimaryInteractable();
        primaryInteractable = interactable;
        primaryInteractable.OnBecamePrimaryInteractable();
    }

    public void ClearInteractable(Interactable interactable)
    {
        if (primaryInteractable == interactable)
        {
            primaryInteractable.OnNoLongerPrimaryInteractable();
            primaryInteractable = null;
        }
    }

    public bool PlayerIsInteracting()
    {
        return primaryInteractable != null && primaryInteractable.IsInteracting();
    }

    public void Interact()
    {
        if (primaryInteractable == null) return;
        primaryInteractable.Interact();
    }

    public bool IsPrimaryInteractable(Interactable interactable)
    {
        return primaryInteractable == interactable && interactable != null;
    }
}
