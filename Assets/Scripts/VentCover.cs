using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(Pickup))]
public class VentCover : MonoBehaviour
{
    private bool hasFallen = false;

    private void Start()
    {
        GetComponent<Pickup>().enabled = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasFallen)
        {
            hasFallen = true;
            GetComponent<Rigidbody>().isKinematic = false;
            GetComponent<AudioSource>().Play();
            GetComponent<Pickup>().enabled = true;
        }
    }
}
