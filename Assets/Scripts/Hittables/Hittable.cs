using UnityEngine;

[RequireComponent(typeof(Collider))]
public abstract class Hittable : MonoBehaviour
{
    /// <summary>
    /// Returns if the hit destryoed the object
    /// </summary>
    public abstract bool Hit(Vector3 hitLocation, float? impactVelocity = null);
}