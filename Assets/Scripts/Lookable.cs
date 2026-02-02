using UnityEngine;

public abstract class Lookable : MonoBehaviour
{
    /// <summary>
    /// Called onced when the player starts looking at the object.
    /// </summary>
    public abstract void StartedLooking(RaycastHit hitInfo);
    /// <summary>
    /// Called once when the player stops looking at the object.
    /// </summary>
    public abstract void StoppedLooking();
    /// <summary>
    /// Called every frame while the player is looking at the object. Not called the
    /// first frame the player starts looking at the object.
    /// </summary>
    public virtual void UpdateLookInfo(RaycastHit hitInfo)
    {
    }
}
