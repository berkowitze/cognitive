using UnityEngine;

public class InstructionZone : MonoBehaviour
{
    [SerializeField] private InstructionType instruction;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.GetInstructionsManager().ShowInstruction(instruction, null);
        }
    }

    void OnTriggerExit(Collider other)
    {
        GameManager.Instance.GetInstructionsManager().HideInstruction(instruction);
    }

    public void HideAndDestroy()
    {
        GameManager.Instance.GetInstructionsManager().HideInstruction(instruction);
        Destroy(gameObject);
    }
}
