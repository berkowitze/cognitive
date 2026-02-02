using UnityEngine;

[ExecuteInEditMode]
public class BathroomDoor : JammableDoor
{
    [SerializeField] private Dialog doorUnjammedDialog;
    // For debugging purposes, this bool allows the door to be jammed/unjammed in the editor
    [SerializeField] private bool isJammed = false;

    void OnValidate()
    {
#if UNITY_EDITOR
        if (animator == null) return;

        if (isJammed)
        {
            // Play the jam animation and skip to the end to show the jammed state
            animator.Play("Jammed Idle", 0, 1f); // Play jam animation at 100% (end)
            animator.Update(0); // Force animator to evaluate
            JamStarted();
        }
        else
        {
            // Reset to idle/closed state
            animator.Play("Closed Idle", 0, 0f);
            animator.Update(0);
        }
#endif
    }

    void Start()
    {
        if (GameManager.Instance == null) return;

        var inventoryController = GameManager.Instance.GetPlayerInventoryController();
        if (inventoryController != null)
        {
            inventoryController.OnItemAdded.AddListener(OnItemAdded);
        }

        if (isJammed)
        {
            JamStarted();
        }
    }

    void OnDisable()
    {
        if (GameManager.Instance == null) return;

        var inventoryController = GameManager.Instance.GetPlayerInventoryController();
        if (inventoryController != null)
        {
            inventoryController.OnItemAdded.RemoveListener(OnItemAdded);
        }
    }

    void OnItemAdded(InventoryItem item)
    {
        if (item == InventoryItem.PIPE)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GetPlayerInventoryController().OnItemAdded.RemoveListener(OnItemAdded);
            }
            JamStarted();
        }
    }

    protected override void UnjamStarted()
    {
        doorUnjammedDialog.QueueDialog();
        base.UnjamStarted();
    }
}
