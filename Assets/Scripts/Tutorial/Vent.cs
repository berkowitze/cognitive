using UnityEngine;

public class Vent : Lookable
{
    [SerializeField] private Dialog lookedAtDialog1;
    [SerializeField] private float lookTimeForDialog1;
    private bool hasTriggeredDialog1 = false;

    [SerializeField] private Dialog lookedAtDialog2;
    [SerializeField] private float lookTimeForDialog2;
    private bool hasTriggeredDialog2 = false;

    private float lookTime = 0.0f;
    private bool isLooking = false;

    void Update()
    {
        if (isLooking)
        {
            lookTime += Time.deltaTime;
        }

        if (lookTime >= lookTimeForDialog1 && !hasTriggeredDialog1)
        {
            lookedAtDialog1.QueueDialog();
            hasTriggeredDialog1 = true;
        }

        if (lookTime >= lookTimeForDialog2 && !hasTriggeredDialog2)
        {
            lookedAtDialog2.QueueDialog();
            hasTriggeredDialog2 = true;
        }
    }

    public override void StartedLooking(RaycastHit hitInfo)
    {
        isLooking = true;
    }

    public override void StoppedLooking()
    {
        isLooking = false;
        lookTime = 0.0f;
    }
}