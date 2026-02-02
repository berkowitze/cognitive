using UnityEngine;
using Assets.Scripts.Circuits;
using System.Collections.Generic;
using System.Linq;

public class CircuitEmitter : Hittable
{
    public CircuitReceiver[] circuitReceivers;
    private List<CircuitReceiver> circuitReceiversToToggle;

    private bool isActive = false;

    private bool isToggling = false;

    void Awake()
    {
        foreach (CircuitReceiver receiver in circuitReceivers)
        {
            receiver.OnAnimationFinished.AddListener(OnAnimationFinished);
        }
    }

    void OnAnimationFinished(CircuitReceiver receiver)
    {
        circuitReceiversToToggle.Remove(receiver);
        if (circuitReceiversToToggle.Count == 0)
        {
            isToggling = false;
        }
        else
        {
            circuitReceiversToToggle[0].Toggle();
        }
    }

    public override bool Hit(Vector3 hitLocation, float? impactVelocity)
    {
        if (isToggling) return false;
        isToggling = true;
        isActive = !isActive;
        circuitReceiversToToggle = new List<CircuitReceiver>(circuitReceivers);
        // if (!isActive)
        // {
        //     circuitReceiversToToggle.Reverse();
        // }

        circuitReceiversToToggle[0].Toggle();
        return false;
    }
}