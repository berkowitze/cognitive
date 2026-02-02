using UnityEngine;
using UnityEngine.Serialization;

public class Wall : MonoBehaviour
{
    [FormerlySerializedAs("Normal")]
    [SerializeField] Vector3 LocalNormal;

    void OnValidate()
    {
        LocalNormal.Normalize();
    }

    public Vector3 WorldNormal()
    {
        return transform.TransformDirection(LocalNormal);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.DrawRay(transform.position, WorldNormal());
    }
}
