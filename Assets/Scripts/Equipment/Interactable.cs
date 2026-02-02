using UnityEngine;

// Interactable objects should be in the Hittable or Lookable layer, and should have a collider
// used to indicate if the player is looking at the interactable.
public abstract class Interactable : Lookable
{
    public Collider lookCollider;
    /// <summary>
    /// When the player is looking at the interactable, they must be within this distance
    /// to interact with it. Without this, the player would be able to interact with objects
    /// very far away, or would not be able to interact with objects while inside their
    /// collider.
    /// </summary>
    [SerializeField] protected float maxPlayerDistanceToInteract = 1f;
    protected bool isInteracting = false;

    protected virtual void Awake()
    {

    }

    public abstract void Interact();

    protected virtual bool CanInteract()
    {
        return true;
    }

    /// <summary>
    /// Stop being interactable (for example, the player is too far away to interact with it)
    /// </summary>
    protected virtual void RemoveInteractable()
    {
        GameManager.GetInteractionController().ClearInteractable(this);
    }

    /// <summary>
    /// Stop being interactable *and* disable the collider so that future raycasts will not hit it
    /// </summary>
    protected void DisableInteractable()
    {
        RemoveInteractable();
        lookCollider.enabled = false;
    }

    /// <summary>
    /// Called when the interactable becomes the primary interactable (it will be interacted with when the player presses the interact button)
    /// </summary>
    public virtual void OnBecamePrimaryInteractable()
    {
    }

    /// <summary>
    /// Called when the interactable is no longer the primary interactable (it will no longer be interacted with when the player presses the interact button)
    /// </summary>
    public virtual void OnNoLongerPrimaryInteractable()
    {
    }

    protected virtual bool IsPrimaryInteractable()
    {
        return GameManager.GetInteractionController().IsPrimaryInteractable(this);
    }

    public bool IsInteracting()
    {
        return isInteracting;
    }

    public override void StartedLooking(RaycastHit hitInfo)
    {
        // disregard looking at interactables if the player is already interacting with one
        if (GameManager.GetInteractionController().PlayerIsInteracting()) return;
        // disregard looking at interactables if they can't be interacted with
        if (!CanInteract()) return;
        // disregard looking at interactables if the player is too far away to interact with them
        if (hitInfo.distance > maxPlayerDistanceToInteract) return;

        GameManager.GetInteractionController().SetPrimaryInteractable(this);
    }

    public override void StoppedLooking()
    {
        if (GameManager.GetInteractionController().PlayerIsInteracting()) return;

        if (GameManager.GetInteractionController().IsPrimaryInteractable(this))
        {
            RemoveInteractable();
        }
    }

    public override void UpdateLookInfo(RaycastHit hitInfo)
    {
        if (GameManager.GetInteractionController().PlayerIsInteracting()) return;
        if (!CanInteract()) return;
        if (hitInfo.distance > maxPlayerDistanceToInteract)
        {
            RemoveInteractable();
        }
        else
        {
            GameManager.Instance.GetPlayerInteractionController().SetPrimaryInteractable(this);
        }
    }
}
