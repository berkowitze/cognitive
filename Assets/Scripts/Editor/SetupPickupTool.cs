using UnityEngine;
using UnityEditor;
using Sisus.ComponentNames;

public static class SetupPickupTool
{
    [MenuItem("Tools/Make Object Pickup-able", true)]
    private static bool ValidateSetupPickup()
    {
        return Selection.activeObject is GameObject;
    }

    [MenuItem("Tools/Make Object Pickup-able")]
    private static void MakeObjectPickupable()
    {
        GameObject selected = Selection.activeObject as GameObject;
        if (selected == null)
        {
            Debug.LogError("Please select a game object in the scene.");
            return;
        }

        SphereCollider playerTrigger = selected.AddComponent<SphereCollider>();
        playerTrigger.isTrigger = true;
        playerTrigger.SetName("Look Trigger");

        SphereCollider collider = selected.AddComponent<SphereCollider>();
        collider.isTrigger = false;
        collider.excludeLayers = LayerMask.GetMask("Player");
        collider.SetName("Collider");

        if (selected.GetComponent<Rigidbody>() == null)
        {
            Rigidbody rb = selected.AddComponent<Rigidbody>();
            rb.isKinematic = true;
        }

        Pickup pickup = selected.AddComponent<Pickup>();
        pickup.lookCollider = playerTrigger;


        Debug.Log($"✅ {selected.name} now has Pickup component. Modify colliders, rigidbody, and Pickup variables as needed.");
    }
}
