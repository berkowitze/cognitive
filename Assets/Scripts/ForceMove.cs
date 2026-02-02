using System;
using UnityEngine;

#nullable enable

public class ForceMove : MonoBehaviour
{
    [SerializeField] private Transform objectToMove = null!;

    public bool isForceMoving = false;
    private Vector3 forceMoveOriginalPosition;
    private Quaternion forceMoveOriginalRotation;

    private Vector3 forceMoveTarget;
    private Quaternion forceMoveRotation;
    private float forceMoveDuration = 0.5f;
    private Action? forceMoveCompleteCallback;
    private float forceMoveTimer = 0f;

    private bool applyRotation = false;
    private bool applyPosition = false;

    void Update()
    {
        if (isForceMoving)
        {

            forceMoveTimer += Time.deltaTime;
            float t = Mathf.Clamp01(forceMoveTimer / forceMoveDuration);
            // cubic easing
            t = 3 * t * t - 2 * t * t * t;
            if (applyPosition)
            {
                objectToMove.transform.position = Vector3.Lerp(forceMoveOriginalPosition, forceMoveTarget, t);
            }
            if (applyRotation)
            {
                objectToMove.transform.rotation = Quaternion.Slerp(forceMoveOriginalRotation, forceMoveRotation, t);
            }
            if (forceMoveTimer >= forceMoveDuration)
            {
                isForceMoving = false;
                forceMoveCompleteCallback?.Invoke();
                applyPosition = false;
                applyRotation = false;
            }
        }
    }

    public void RequestForceMove(Vector3 position, Quaternion rotation, Action? onMovedToTarget, float duration = 0.5f)
    {
        if (isForceMoving)
        {
            Debug.LogError($"ForceMove already in progress: {objectToMove.name}");
            return;
        }
        forceMoveRotation = rotation;
        forceMoveOriginalRotation = objectToMove.rotation;
        isForceMoving = true;
        forceMoveTarget = position;
        forceMoveTimer = 0f;
        forceMoveCompleteCallback = onMovedToTarget;
        forceMoveOriginalPosition = objectToMove.position;
        applyPosition = true;
        applyRotation = true;
        forceMoveDuration = duration;
    }

    public void RequestForceMove(Vector3 position, Action? onMovedToTarget, float duration = 0.5f)
    {
        if (isForceMoving) return;
        isForceMoving = true;
        forceMoveTarget = position;
        forceMoveTimer = 0f;
        forceMoveCompleteCallback = onMovedToTarget;
        forceMoveOriginalPosition = objectToMove.position;
        applyPosition = true;
        applyRotation = false;
        forceMoveDuration = duration;
    }

    public void RequestForceMove(Quaternion rotation, Action? onMovedToTarget, float duration = 0.5f)
    {
        if (isForceMoving) return;
        isForceMoving = true;
        forceMoveRotation = rotation;
        forceMoveTimer = 0f;
        forceMoveCompleteCallback = onMovedToTarget;
        forceMoveOriginalRotation = objectToMove.rotation;
        applyRotation = true;
        applyPosition = false;
        forceMoveDuration = duration;
    }

    public void RequestForceMove(Transform objectToMove, Vector3 position, Quaternion rotation, Action? onMovedToTarget, float duration = 0.5f)
    {
        this.objectToMove = objectToMove;
        RequestForceMove(position, rotation, onMovedToTarget, duration);
    }
}
