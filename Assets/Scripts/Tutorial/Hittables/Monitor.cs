using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Monitor : Hittable
{
    [SerializeField] private AudioSource monitorBrokenAudioSource;

    public override bool Hit(Vector3 hitLocation, float? impactVelocity = null)
    {
        GetComponent<Rigidbody>().isKinematic = false;
        GetComponent<Rigidbody>().AddForceAtPosition(
            hitLocation.normalized * (impactVelocity == null ? 0f : 2f),
            hitLocation,
            mode: ForceMode.Impulse);
        if (impactVelocity == 5f)
        {
            // impactVelocity = null for pipe hits
            monitorBrokenAudioSource.Play();
        }
        return false;
    }
}
