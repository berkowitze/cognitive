public class UnequippedPipe : Interactable
{
    public override void OnBecamePrimaryInteractable()
    {
        GameManager.Instance.GetInstructionsManager().ShowInstruction(InstructionType.PICKUP, null);
    }

    public override void OnNoLongerPrimaryInteractable()
    {
        GameManager.Instance.GetInstructionsManager().HideInstruction(InstructionType.PICKUP);
    }

    public override void Interact()
    {
        GameManager.Instance.GetPlayerInventoryController().AddItem(InventoryItem.PIPE);
        Destroy(gameObject);
        DisableInteractable();
    }
}
