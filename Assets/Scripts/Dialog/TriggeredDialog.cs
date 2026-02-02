using UnityEngine;

enum TriggeredDialogType
{
    OnPlayerEnter,
    OnPlayerExit,
    OnPickedUpItem,
    OnPutDownItem,
    OnBroken,
}

[RequireComponent(typeof(Dialog))]
public class TriggeredDialog : MonoBehaviour
{
    [SerializeField] private TriggeredDialogType triggeredDialogType = TriggeredDialogType.OnPlayerEnter;

    private bool hasTriggered = false;

    public void OnTriggerEnter(Collider other)
    {
        if (triggeredDialogType != TriggeredDialogType.OnPlayerEnter) return;
        if (!other.gameObject.CompareTag("Player")) return;
        TryTriggerDialog();
    }

    public void OnTriggerExit(Collider other)
    {
        if (triggeredDialogType != TriggeredDialogType.OnPlayerExit) return;
        if (!other.gameObject.CompareTag("Player")) return;
        TryTriggerDialog();
    }

    public void OnPickedUpItem(Pickup pickup)
    {
        if (triggeredDialogType != TriggeredDialogType.OnPickedUpItem) return;
        TryTriggerDialog();
    }

    public void OnPutDownItem(Pickup pickup)
    {
        if (triggeredDialogType != TriggeredDialogType.OnPutDownItem) return;
        TryTriggerDialog();
    }

    private void TryTriggerDialog()
    {
        if (hasTriggered) return;
        if (!GetComponent<Dialog>().enabled) return;

        hasTriggered = true;
        GetComponent<Dialog>().QueueDialog();
    }

    public void Broken(Breakable brokenItem)
    {
        if (triggeredDialogType != TriggeredDialogType.OnBroken) return;
        TryTriggerDialog();
    }
}
