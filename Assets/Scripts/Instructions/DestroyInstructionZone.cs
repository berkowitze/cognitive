using UnityEngine;

public class DestroyInstructionZone : MonoBehaviour
{
    [SerializeField] private InstructionZone instructionZoneToDestroy;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && instructionZoneToDestroy != null)
        {
            instructionZoneToDestroy.HideAndDestroy();
        }
    }
}
