using UnityEngine;

public class TrackPlayerWithYaw : MonoBehaviour
{
    [SerializeField] private float lookSpeed = 1f;

    public float GetXZAngleToPlayer()
    {
        Vector3 playerPosition = GameManager.Instance.GetPlayerMovementController().GetHeadPosition();
        Vector3 currentPosition = transform.position;
        Vector3 lookDir = playerPosition - currentPosition;
        lookDir.y = 0f;
        return Vector2.SignedAngle(transform.forward.xz(), lookDir.xz());
    }

    void Update()
    {
        Vector3 playerPosition = GameManager.Instance.GetPlayerMovementController().GetHeadPosition();
        Vector3 currentPosition = transform.position;
        Vector3 lookDir = playerPosition - currentPosition;
        lookDir.y = 0f;
        lookDir.Normalize();
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(lookDir), lookSpeed * Time.deltaTime);
    }
}