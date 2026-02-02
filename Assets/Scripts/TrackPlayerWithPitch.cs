using UnityEngine;

public class TrackPlayerWithPitch : MonoBehaviour
{
    [SerializeField] private float lookSpeed = 90f; // degrees per second
    [SerializeField] private TrackPlayerWithYaw yawTracker;

    void Update()
    {
        Vector3 playerPos = GameManager.Instance.GetPlayerMovementController().GetHeadPosition();
        Vector3 toPlayer = playerPos - transform.position;

        // Flatten to get horizontal distance
        float distXZ = toPlayer.xz().magnitude;

        // Compute pitch angle (negative because Unity's +X is down)
        float targetPitch = -Mathf.Atan2(toPlayer.y, distXZ) * Mathf.Rad2Deg;

        // Build a rotation that applies pitch only
        Quaternion targetRot = Quaternion.Euler(targetPitch, transform.eulerAngles.y, transform.eulerAngles.z);

        // Smoothly rotate toward target pitch
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRot,
            lookSpeed * Time.deltaTime
        );
    }
}
