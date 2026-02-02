using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum InventoryItem
{
    PIPE,
    DASH_PACK,
}

[RequireComponent(typeof(PlayerInputController))]
public class PlayerInventoryController : MonoBehaviour
{
    [SerializeField] private Pipe pipe;
    private bool hasPipe = false;

    private bool hasDashPack = false;

    public UnityEvent<InventoryItem> OnItemAdded;

    public void AddItem(InventoryItem itemType)
    {
        switch (itemType)
        {
            case InventoryItem.PIPE:
                {
                    UnequippedPipe unequippedPipe = FindFirstObjectByType<UnequippedPipe>();
                    CollectPipe(unequippedPipe);
                    break;
                }
            case InventoryItem.DASH_PACK:
                {
                    CollectDashPack();
                    break;
                }
        }
    }

    public bool HasItem(InventoryItem itemType)
    {
        switch (itemType)
        {
            case InventoryItem.PIPE:
                return hasPipe;
            case InventoryItem.DASH_PACK:
                return hasDashPack;
        }
        return false;
    }

    public Pipe GetPipe()
    {
        return pipe;
    }

    private void CollectPipe(UnequippedPipe unequippedPipe)
    {
        if (hasPipe) return;
        hasPipe = true;

        if (unequippedPipe != null)
        {
            pipe.PickUp(unequippedPipe);
        }
        else
        {
            pipe.ImmediatelyGivePipe();
        }


        OnItemAdded?.Invoke(InventoryItem.PIPE);
    }

    private void CollectDashPack()
    {
        if (hasDashPack) return;
        hasDashPack = true;
        OnItemAdded?.Invoke(InventoryItem.DASH_PACK);
    }

    public void TakeAction()
    {
        if (hasPipe)
        {
            pipe.Action();
        }
    }
}
