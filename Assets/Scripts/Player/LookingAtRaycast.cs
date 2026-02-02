using UnityEngine;
#nullable enable

[ExecuteInEditMode]
public class LookingAtRaycast : MonoBehaviour
{
    [SerializeField] private float raycastDistance = 50f;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private bool logHits = false;

    private GameObject? hitObject = null;
    private RaycastHit? hitInfo = null;
#if UNITY_EDITOR
    [Header("Debug Info")]
    [SerializeField] private bool hittingSomething = false;
    [SerializeField] private string hitObjectName = "";
    [SerializeField] private float hitDistance = float.MinValue;
    [SerializeField] private float gizmoHitRadius = 0.3f;
#endif

    void Update()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, raycastDistance, layerMask))
        {
            GameObject newHitObject = hit.collider.gameObject;
            if (newHitObject != hitObject)
            {
                CallStoppedLooking(hitObject);
                CallStartedLooking(hit);
                hitObject = newHitObject;
            }
            else
            {
                CallUpdateLookInfo(hit);
            }
            hitInfo = hit;
        }
        else
        {
            CallStoppedLooking(hitObject);
            hitObject = null;
            hitInfo = null;
        }
#if UNITY_EDITOR
        UpdateDebugInfo();
#endif
    }

#if UNITY_EDITOR
    private void UpdateDebugInfo()
    {
        hittingSomething = hitInfo != null;
        hitObjectName = hitObject == null ? "N/A" : hitObject.name;
        hitDistance = hitInfo == null ? float.MinValue : hitInfo.Value.distance;
    }
#endif

    private void CallUpdateLookInfo(RaycastHit hit)
    {
        if (hit.collider.TryGetComponent(out Lookable lookable))
        {
            lookable.UpdateLookInfo(hit);
        }
    }

    private void CallStartedLooking(RaycastHit hit)
    {
        if (hit.collider.TryGetComponent(out Lookable lookable))
        {
            lookable.StartedLooking(hit);
        }
        if (logHits)
        {
            Debug.Log($"Started looking at {hit.collider.gameObject.name}");
        }
    }

    private void CallStoppedLooking(GameObject? hitObject)
    {
        if (hitObject != null)
        {
            if (hitObject.TryGetComponent(out Lookable lookable))
            {
                lookable.StoppedLooking();
            }
        }
    }

    public GameObject? GetHitObject()
    {
        return hitObject;
    }

    public RaycastHit? GetHitInfo()
    {
        return hitInfo;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Vector3 start = transform.position;
        Vector3 end = start + transform.forward * raycastDistance;

        if (hitInfo != null)
        {
            // Draw line to hit object and red circle
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(start, hitInfo.Value.point);

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(hitInfo.Value.point, gizmoHitRadius);
        }
        else
        {
            // Draw line and arrow when no hit
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(start, end);

            // Draw arrow head
            Vector3 right = Quaternion.LookRotation(transform.forward) * Quaternion.Euler(0, 180 + 20, 0) * Vector3.right;
            Vector3 left = Quaternion.LookRotation(transform.forward) * Quaternion.Euler(0, 180 - 20, 0) * Vector3.right;

            Gizmos.DrawRay(end, right * (raycastDistance * 0.1f));
            Gizmos.DrawRay(end, left * (raycastDistance * 0.1f));
        }
    }
#endif
}
