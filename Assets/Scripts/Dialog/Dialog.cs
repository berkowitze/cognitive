#nullable enable
using UnityEngine;
using UnityEngine.Timeline;

public class Dialog : MonoBehaviour
{
    private SignalReceiver? signalReceiver = null;
    public bool interruptable = true;
    public DialogLine[] lines = null!;

    private bool isEnabled = true;

    void Awake()
    {
        // Not all dialogs have a signal receiver
        TryGetComponent<SignalReceiver>(out signalReceiver);
    }

    public void Enable()
    {
        isEnabled = true;
    }
    public void Disable()
    {
        isEnabled = false;
    }

    public void QueueDialog()
    {
        if (!isEnabled) return;
        GameManager.Instance.QueueDialog(lines, signalReceiver, interruptable);
    }
}
