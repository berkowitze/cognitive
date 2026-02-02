using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(AudioSource))]
public class Breakable : Hittable
{
    [SerializeField] private GameObject piecesGroup;
    [FormerlySerializedAs("unbrokenGlass")]
    [SerializeField] private GameObject unbrokenMesh;

    [SerializeField] private float breakVelocityThreshold = 3f;
    // if blank, will use whatever is set in the AudioSource component
    [SerializeField] private AudioClip[] breakSounds;
    [SerializeField] private float onHitExplosiveMultiplier = 1f;
    float originalPitch;

    private AudioSource audioSource;
    private bool isBroken = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        piecesGroup.SetActive(false);
        unbrokenMesh.SetActive(true);
        audioSource = GetComponent<AudioSource>();
        originalPitch = audioSource.pitch;
        if (TryGetComponent(out Rigidbody rb))
        {
            rb.maxDepenetrationVelocity = 0f;
        }
    }

    void Update()
    {
        // if the piecesGroup has no children, delete this game object (after all pieces have been deleted)
        if (piecesGroup.activeSelf && piecesGroup.transform.childCount == 0)
        {
            Destroy(gameObject);
        }
    }

    public override bool Hit(Vector3 hitLocation, float? impactVelocity)
    {
        if (impactVelocity != null && impactVelocity < breakVelocityThreshold)
        {
            return false;
        }
        if (piecesGroup.activeSelf) return false; // already broken
        isBroken = true;
        piecesGroup.SetActive(true);
        unbrokenMesh.SetActive(false);
        foreach (Collider collider in GetComponents<Collider>())
        {
            if (collider.isTrigger) continue;
            collider.enabled = false;
        }
        if (TryGetComponent(out Rigidbody rb))
        {
            // if the breakable is also a rigidbody (cough boxes cough), that rigidbody
            // being a parent of the broken pieces could cause issues like box pieces
            // flickering, so disable that rigidbody when broken.
            rb.isKinematic = true;
        }
        foreach (BreakablePiece piece in piecesGroup.GetComponentsInChildren<BreakablePiece>())
        {
            piece.Break(hitLocation, impactVelocity * onHitExplosiveMultiplier);
        }

        float volumeScale = Random.Range(audioSource.volume - 0.2f, audioSource.volume + 0.2f);
        float pitch = Random.Range(originalPitch - 0.2f, originalPitch + 0.2f);
        audioSource.pitch = pitch;
        AudioClip breakSound = breakSounds.Length > 0 ? breakSounds[Random.Range(0, breakSounds.Length)] : audioSource.clip;
        audioSource.PlayOneShot(breakSound, volumeScale: volumeScale);
        SendMessage("Broken", this, options: SendMessageOptions.DontRequireReceiver);
        return true;
    }

    public bool GetIsBroken()
    {
        return isBroken;
    }
}
