using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Rigidbody))]
public class Pickup : Interactable
{
    public bool isEssentialItem = false;

    private Transform originalParent;
    private Vector3 originalPosition;
    private Quaternion originalRotation;

    [Header("Pickup Animation")]
    [SerializeField] private Vector3 targetPosition = new(0.0f, 0.0f, 1.0f);
    [SerializeField] private Vector3 targetRotationAngles = Vector3.zero;
    private Quaternion targetRotation;

    // [field: NonSerialized] public bool IsPickedUp { get; private set; } = false;
    private float pickupAnimationTime = 0.0f;
    [SerializeField] private float pickupAnimationDuration = 0.5f;

    // prevent the prompt from being shown too quickly after dropping
    [SerializeField] private float promptLockoutTime = 0.3f;
    private float promptLockoutTimer = 0.0f;
    private bool isPromptLocked = false;

    // meshes to add to the Equipped layer when picking up so that they are rendered in the overlay camera
    private readonly List<Transform> pickupObjects = new();
    private int[] originalLayers;

    [Header("Item Rotation")]
    // this should be the parent of the meshes that should be rotated, but not the pickup object itself
    [SerializeField] private GameObject meshParent;
    [SerializeField] private Vector3 itemRotationAxis = Vector3.up;
    [SerializeField] private float itemRotationSpeed = .1f;
    [SerializeField] private float itemRotationAcceleration = 5f;
    private Quaternion itemRotation;

    private Rigidbody rb;

    private bool hasBroken = false;

    [Header("Audio")]
    [SerializeField] private AudioSource itemLandedSafelyAudioSource;

    private int numSafelyLoundedSoundsRemaining = 0;

    protected override void Awake()
    {
        base.Awake();
        originalParent = transform.parent;
        rb = GetComponent<Rigidbody>();
        targetRotation = targetRotationAngles.magnitude > 0 ? Quaternion.Euler(targetRotationAngles) : Quaternion.identity;
        GetComponentsInChildren(pickupObjects);
        originalLayers = new int[pickupObjects.Count];
        for (int i = 0; i < pickupObjects.Count; i++)
        {
            originalLayers[i] = pickupObjects[i].gameObject.layer;
        }

        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
    }

    void Update()
    {
        if (isInteracting)
        {
            pickupAnimationTime = Mathf.Min(pickupAnimationTime + Time.deltaTime, pickupAnimationDuration);
            transform.SetLocalPositionAndRotation(
                Vector3.Lerp(transform.localPosition, targetPosition, pickupAnimationTime / pickupAnimationDuration),
                Quaternion.Lerp(transform.localRotation, targetRotation, pickupAnimationTime / pickupAnimationDuration)
            );
            if (meshParent != null && itemRotation != null)
            {
                meshParent.transform.localRotation = Quaternion.Lerp(meshParent.transform.localRotation, itemRotation, Time.deltaTime * itemRotationAcceleration);
            }
        }
        if (isPromptLocked)
        {
            promptLockoutTimer += Time.deltaTime;
            if (promptLockoutTimer >= promptLockoutTime) isPromptLocked = false;
        }
    }

    public override void OnBecamePrimaryInteractable()
    {
        if (isInteracting) return;
        Invoke(nameof(ShowPrompt), Mathf.Max(0.0f, promptLockoutTime - promptLockoutTimer));
    }

    private void ShowPrompt()
    {
        if (IsPrimaryInteractable() && !isInteracting)
        {
            GameManager.Instance.GetInstructionsManager().ShowInstruction(InstructionType.PICKUP, null);
        }
    }

    public override void OnNoLongerPrimaryInteractable()
    {
        // don't lock out the prompt just when the player stops looking at it/being near it
        promptLockoutTimer = promptLockoutTime;
        GameManager.Instance.GetInstructionsManager().HideInstruction(InstructionType.PICKUP);
    }

    public override void Interact()
    {
        if (isInteracting)
        {
            isInteracting = false;
            StartCoroutine(Drop());
        }
        else
        {
            PickUp();
            isInteracting = true;
        }
    }

    private void PickUp()
    {
        numSafelyLoundedSoundsRemaining = 0;
        GameManager.Instance.SetPickedUpItem(this);
        foreach (Transform o in pickupObjects)
        {
            o.gameObject.layer = LayerMask.NameToLayer("Equipped");
        }
        Camera camera = GameManager.Instance.GetOverlayCamera();
        rb.isKinematic = true;
        originalParent = transform.parent;
        transform.SetParent(camera.transform, worldPositionStays: true);
        isInteracting = true;
        pickupAnimationTime = 0.0f;
        GameManager.Instance.GetInstructionsManager().HideInstruction(InstructionType.PICKUP);
        GameManager.Instance.GetRotatePrompt().FadeIn();
        SendMessage("OnPickedUpItem", this, SendMessageOptions.DontRequireReceiver);
    }

    private IEnumerator Drop()
    {
        numSafelyLoundedSoundsRemaining = 3;
        SetTargetRotation(0f);

        // Transfer child rotation to parent before dropping, to align collider with mesh
        if (meshParent != null)
        {
            Quaternion childWorldRotation = meshParent.transform.rotation;
            // and reset the child rotation (like twist parent right, child left - things will look the same
            // but the collider will be aligned with the mesh)
            meshParent.transform.localRotation = Quaternion.identity;
            transform.rotation = childWorldRotation;
        }

        isInteracting = false;

        Camera camera = GameManager.Instance.GetOverlayCamera();
        transform.SetParent(originalParent, worldPositionStays: true);
        GameManager.Instance.SetPickedUpItem(null);
        GameManager.Instance.GetRotatePrompt().FadeOut();
        // This seems to be needed to get the new parent of the Pickup to take effect
        // so that rb.position assignment actually works in the clipping path
        yield return new WaitForSeconds(0.01f);

        RaycastHit? hitInfo = GameManager.Instance.GetPlayerMovementController().GetLookingAtRaycast().GetHitInfo();
        bool isClipping = hitInfo != null && hitInfo.Value.distance < 1.0f;

        // if the object is likely clipping through an object, teleport it to the camera position (+ a little forward),
        // so it doesn't fall into the void/onto the other side of a wall/object
        if (isClipping)
        {
            // Debug.Log($"{gameObject.name} was clipping into {hitInfo.Value..gameObject.name}");
            // NOTE: set position on the rigidbody instead of the transform; that's the "proper"
            // way to teleport a rigidbody according to the docs https://docs.unity3d.com/6000.2/Documentation/ScriptReference/Rigidbody.MovePosition.html
            rb.position = camera.transform.position + camera.transform.forward * 0.2f;
        }
        // swap layers back _AFTER_ the WaitForSecondcs; otherwise, the LookingAtRaycast will "see" the dropped object
        // and think it is always clipping
        ResetPickupLayers();

        isPromptLocked = true;
        promptLockoutTimer = 0.0f;

        rb.isKinematic = false;

        Vector2 xzSpeed = GameManager.Instance.GetPlayerMovementController().GetVelocity().xz();
        Vector3 cameraForwardFlat = camera.transform.forward;
        cameraForwardFlat.y = 0f;
        cameraForwardFlat.Normalize();

        Vector3 throwSpeed = isClipping ? 0.2f * cameraForwardFlat : new Vector3(xzSpeed.x, 0f, xzSpeed.y) + 2f * cameraForwardFlat;
        rb.linearVelocity = throwSpeed;
        // add some random rotation for fun
        rb.angularVelocity = new(Random.Range(-.5f, .5f), Random.Range(-.5f, .5f), Random.Range(-.5f, .5f));
        SendMessage("OnPutDownItem", this, SendMessageOptions.DontRequireReceiver);
    }

    protected void ResetPickupLayers()
    {
        for (int i = 0; i < pickupObjects.Count; i++)
        {
            pickupObjects[i].gameObject.layer = originalLayers[i];
        }
    }

    public void SetTargetRotation(float targetRotation)
    {
        itemRotation = Quaternion.AngleAxis(targetRotation * itemRotationSpeed, itemRotationAxis);
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Kill Plane"))
        {
            // return to original parent
            transform.SetParent(originalParent);
            rb.position = originalPosition;
            rb.rotation = originalRotation;
            meshParent.transform.localRotation = Quaternion.identity;
        }
    }

    public void Broken(Breakable brokenItem)
    {
        DisableInteractable();
        GameManager.Instance.BrokenItem(this);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check if we hit the ground/environment
        if (collision.gameObject.layer == LayerMask.NameToLayer("Environment") && !hasBroken)
        {
            float impactVelocity = collision.relativeVelocity.magnitude;
            if (TryGetComponent(out Hittable hittable))
            {
                bool destroyed = hittable.Hit(collision.GetContact(0).point, impactVelocity);
                if (destroyed)
                {
                    hasBroken = true;
                    itemLandedSafelyAudioSource.Stop();
                    return;
                }
            }

            PlayItemLandedSafelySound(impactVelocity);
        }
    }

    private void PlayItemLandedSafelySound(float impactVelocity)
    {
        if (itemLandedSafelyAudioSource != null && numSafelyLoundedSoundsRemaining > 0 && impactVelocity > 0.1f)
        {
            numSafelyLoundedSoundsRemaining--;
            float volumeScale = Mathf.Clamp(impactVelocity, 0.1f, 4f) * 0.25f;
            float pitchScale = Mathf.Clamp(impactVelocity, 0.1f, 4f) * 0.25f;
            itemLandedSafelyAudioSource.pitch = 1f + Random.Range(-0.2f, 0.2f) * pitchScale;
            itemLandedSafelyAudioSource.PlayOneShot(
                itemLandedSafelyAudioSource.clip,
                volumeScale: .25f + Random.Range(0f, 0.4f) * volumeScale);
        }
    }
}