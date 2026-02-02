using UnityEngine;

public enum UnlockMethod
{
    ON_BATTERY_INSERTED,
}

public class UnlockDoor : MonoBehaviour
{
    [SerializeField] private Door doorToUnlock;
    [SerializeField] private UnlockMethod unlockMethod;

    void BatteryInserted()
    {
        if (unlockMethod == UnlockMethod.ON_BATTERY_INSERTED)
        {
            doorToUnlock.Unlock();
        }
    }
}
