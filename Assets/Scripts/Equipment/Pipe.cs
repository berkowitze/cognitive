using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Pipe : Actionable
{
    private readonly int MAX_HITS_PER_SWING = 40;
    [SerializeField] private float swingCooldown;
    private float cooldownTime = 0.0f;
    private Animator animator;

    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private bool isPickupAnimationPlaying = false;

    [Header("Pickup Animation")]
    [SerializeField] private float pickupLerpSpeed = 3f;
    /// <summary>
    /// The distance at which the pickup animation will stop lerping and transition into the idle animation.
    /// </summary>
    [SerializeField] private float pickupDistanceThreshold = 0.1f;

    [Header("Pipe Swing")]
    [SerializeField] private float hitRadius = 1f;
    [SerializeField] private float swingDistance = 1.5f;
    [SerializeField] private LayerMask pipeHitLayers;

    // [SerializeField] private Vector3 hitPosition;
    [SerializeField] private Transform pipeHeadLocation;

    [Header("Audio")]
    [SerializeField] private AudioSource pipeHitAudioSource;
    [SerializeField] private AudioSource pipeSwingAudioSource;


    float originalSwingPitch;

    void Awake()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
        animator = GetComponent<Animator>();
        originalSwingPitch = pipeSwingAudioSource.pitch;
    }

    void Update()
    {
        if (cooldownTime > 0f)
        {
            cooldownTime -= Time.deltaTime;
        }

        if (isPickupAnimationPlaying)
        {
            if (transform.localPosition.magnitude < pickupDistanceThreshold)
            {
                animator.enabled = true;
                isPickupAnimationPlaying = false;
                // transform.SetLocalPositionAndRotation(originalPosition, originalRotation);
            }
            else
            {
                transform.SetLocalPositionAndRotation(
                Vector3.Lerp(transform.localPosition, Vector3.zero, pickupLerpSpeed * Time.deltaTime),
                Quaternion.Lerp(transform.localRotation, originalRotation, pickupLerpSpeed * Time.deltaTime)
            );
            }
        }
    }

    public void PickUp(UnequippedPipe unequippedPipe)
    {
        gameObject.SetActive(true);
        animator.enabled = false;
        isPickupAnimationPlaying = true;

        transform.SetPositionAndRotation(unequippedPipe.transform.position, unequippedPipe.transform.rotation);
    }

    public void ImmediatelyGivePipe()
    {
        gameObject.SetActive(true);
        animator.enabled = true;
    }

    public override void Action()
    {
        if (cooldownTime <= 0f)
        {
            animator.SetTrigger("Swing");
            cooldownTime = swingCooldown;
        }
    }

    public void TriggerSwingAudio()
    {
        float pitch = UnityEngine.Random.Range(originalSwingPitch - 0.2f, originalSwingPitch + 0.2f);
        pipeSwingAudioSource.pitch = pitch;
        pipeSwingAudioSource.PlayOneShot(pipeSwingAudioSource.clip, volumeScale: UnityEngine.Random.Range(0.7f, 1f));
    }

    // called from animation event
    public void TriggerSwingHits()
    {
        Camera cam = GameManager.Instance.GetPlayerMovementController().GetCamera();
        Collider[] hitColliders = new Collider[MAX_HITS_PER_SWING];

        int numHits = Physics.OverlapCapsuleNonAlloc(
            point0: cam.transform.position,
            point1: cam.transform.position + cam.transform.forward * swingDistance,
            radius: hitRadius,
            results: hitColliders,
            layerMask: pipeHitLayers,
            queryTriggerInteraction: QueryTriggerInteraction.Collide);
        if (numHits == MAX_HITS_PER_SWING)
        {
            // if this is getting triggered a lot, either increase the limit or use OverlapCapsule instead of
            // OverlapCapsuleNonAlloc.
            Debug.LogWarning($"Warning: Over {MAX_HITS_PER_SWING} objects were hit by pipe; only the first MAX_HITS_PER_SWING had Hit called.");
        }

        bool hasDestroyedSomething = false;
        List<Collider> filteredColliders = hitColliders
            .Where((_, i) => i < numHits)
            .Where(collider => collider.GetComponent<Hittable>() != null || collider.GetComponent<Wall>() != null)
            .ToList();

        List<Collider> blockingColliders = filteredColliders.Where(collider => collider.GetComponent<Wall>() != null).ToList();
        List<Hittable> hittables = filteredColliders
            .Where(collider => collider.GetComponent<Wall>() == null && collider.GetComponent<Hittable>() != null)
            .Where(collider => !IsColliderObscuredByAnything(collider, blockingColliders))
            .Select(collider => collider.GetComponent<Hittable>()).ToList();

        foreach (Hittable hittable in hittables)
        {
            // don't let the pipe hit objects the player has picked up
            if (hittable.TryGetComponent(out Pickup pickup) && pickup.IsInteracting() && pickup.IsInteracting())
            {
                continue;
            }
            hasDestroyedSomething |= hittable.Hit(pipeHeadLocation.position, 5f);
        }
        if (!hasDestroyedSomething && numHits > 0)
        {
            // note: disabling since it doesnt really sound good
            // pipeHitAudioSource.PlayOneShot(pipeHitAudioSource.clip, volumeScale: Random.Range(0.7f, 1f));
        }
    }

    private bool IsColliderObscuredByAnything(Collider collider, List<Collider> blockingColliders)
    {
        // Debug.Log($"Checking if {collider.gameObject.name} is obscured by any of [{string.Join(", ", blockingColliders.Select(c => c.gameObject.name))}]");
        foreach (Collider blockingCollider in blockingColliders)
        {
            Vector3? wallNormal = blockingCollider.GetComponent<Wall>().WorldNormal();
            if (wallNormal == null) continue;
            Vector3 playerPoint = GameManager.Instance.GetPlayerMovementController().GetHeadPosition();
            Vector3 wallPoint = blockingCollider.transform.position;
            bool playerOnSameSideOfWall = Vector3.Dot((playerPoint - wallPoint).normalized, wallNormal.Value) >= 0;
            if (!playerOnSameSideOfWall) continue;

            Vector3 objectPoint = collider.transform.position;

            bool obscured = Vector3.Dot((objectPoint - wallPoint).normalized, wallNormal.Value) <= 0;
            // Debug.Log($"collider {collider.gameObject.name} {(obscured ? "is" : "isn't")} obscured by {blockingCollider.gameObject.name}. Normal={wallNormal}; obj to wall: {objectPoint - wallPoint}");
            if (obscured) return true;
        }
        return false;
    }
#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Camera cam = Camera.main;
        GizmoUtil.DrawWireCapsule(
            cam.transform.position,
            cam.transform.position + cam.transform.forward * swingDistance,
            hitRadius,
            Color.lightGreen
        );

    }
#endif
    public void DisableAnimations()
    {
        animator.enabled = false;
    }

    public void EnableAnimations()
    {
        animator.enabled = true;
    }

    public void ResetToOriginalPosition()
    {
        transform.SetLocalPositionAndRotation(originalPosition, originalRotation);
    }

    public void PlayUnjamAnimation()
    {
        animator.SetTrigger("Unjam Door");
        Transform[] pickupObjects = GetComponentsInChildren<Transform>();
        foreach (Transform pickupObject in pickupObjects)
        {
            pickupObject.gameObject.layer = LayerMask.NameToLayer("Default");
        }
    }

    public void FinishUnjamAnimation()
    {
        Transform[] pickupObjects = GetComponentsInChildren<Transform>();
        foreach (Transform pickupObject in pickupObjects)
        {
            pickupObject.gameObject.layer = LayerMask.NameToLayer("Pipe");
        }
    }
}
