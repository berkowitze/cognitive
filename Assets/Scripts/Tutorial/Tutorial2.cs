// todo(refactor):
// game manager should expose "ShowInstructionPrompt(InstructionPromptType type, float? duration)"
// and HideInstructionPrompt(InstructionPromptType type) methods, as well as a serialized
// (InstructionPromptType, string) array of instruction prompts
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Tutorial2 : MonoBehaviour
{
    [SerializeField] private Dialog moveInstructionsDialog;
    [SerializeField] private Dialog noMovementDialog1;
    [SerializeField] private Dialog noMovementDialog2;
    [SerializeField] private Dialog playerMovedDialog;
    [SerializeField] private AudioClip[] airhornClips;
    private bool playerMoved = false;

    public void StartCutscene()
    {
        AllowMovementInputs();
        ShowMovementPrompt();
        moveInstructionsDialog.QueueDialog();
    }

    private void AllowMovementInputs()
    {
        GameManager.Instance.GetPlayerInputController().AllowMovementInputs();
    }

    private void ShowMovementPrompt()
    {
        GameManager.Instance.GetInstructionsManager().ShowInstruction(InstructionType.MOVE, null);
    }

    public void HideMovementPrompt()
    {
        GameManager.Instance.GetInstructionsManager().HideInstruction(InstructionType.MOVE);
    }

    public void PlayerMoved()
    {
        if (playerMoved) return;
        playerMoved = true;
        playerMovedDialog.QueueDialog();
    }

    public void NoTutorialMovement1()
    {
        if (!playerMoved)
        {
            noMovementDialog1.QueueDialog();
        }
    }

    public void NoTutorialMovement2()
    {
        if (!playerMoved)
        {
            noMovementDialog2.QueueDialog();
        }
    }

    public void PlayAirhorn()
    {
        GetComponent<AudioSource>().PlayOneShot(airhornClips[Random.Range(0, airhornClips.Length)]);
    }
}
