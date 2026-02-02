using UnityEngine;

#nullable enable

public class Battery : Pickup
{
    [SerializeField] private ForceMove insertBatteryForceMove = null!;
    private BatterySlot? slot;

    protected override void OnTriggerEnter(Collider other)
    {
        if (isInteracting && other.TryGetComponent(out BatterySlot slot))
        {
            GameManager.Instance.GetInstructionsManager().ShowInstruction(InstructionType.INSERT_BATTERY, null);
            this.slot = slot;
        }
        base.OnTriggerEnter(other);
    }

    public override void Interact()
    {
        if (slot != null)
        {
            Insert(slot);
            NoLongerInHand();
            return;
        }
        base.Interact();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<BatterySlot>(out BatterySlot slot))
        {
            NoLongerInHand();
        }
    }

    private void NoLongerInHand()
    {
        GameManager.Instance.GetInstructionsManager().HideInstruction(InstructionType.INSERT_BATTERY);
        slot = null;
    }

    private void Insert(BatterySlot slot)
    {
        isInteracting = false;

        transform.SetParent(slot.transform, worldPositionStays: true);
        GameManager.Instance.SetPickedUpItem(null);
        GameManager.Instance.GetRotatePrompt().FadeOut();

        ResetPickupLayers();
        insertBatteryForceMove.RequestForceMove(
            transform,
            slot.batteryTarget.position,
            slot.batteryTarget.rotation,
            slot.FinishedInsertingBattery,
            0.4f);

        SendMessage("OnPutDownItem", this, SendMessageOptions.DontRequireReceiver);
    }
}
