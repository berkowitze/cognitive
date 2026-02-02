using UnityEngine;

public class BatterySlot : MonoBehaviour
{
    public Transform batteryTarget;

    public void FinishedInsertingBattery()
    {
        SendMessage("BatteryInserted");
    }
}