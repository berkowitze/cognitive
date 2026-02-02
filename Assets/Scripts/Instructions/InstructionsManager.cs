using System.Collections.Generic;
using UnityEngine;

public enum InstructionType
{
    INTERACT,
    CROUCH,
    MOVE,
    UNJAM,
    PICKUP,
    JUMP,
    INSERT_BATTERY,
}

[System.Serializable]
struct Instruction
{
    public InstructionType type;
    public string text;

    public Instruction(InstructionType type, string text)
    {
        this.type = type;
        this.text = text;
    }
}

[RequireComponent(typeof(FadeableText), typeof(InputText))]
public class InstructionsManager : MonoBehaviour
{
    [SerializeField] private Instruction[] instructions;
    private readonly Dictionary<InstructionType, string> instructionTexts = new();

    private FadeableText instructionText;
    private InputText inputText;

    private InstructionType? currentInstruction;
    private float timeSinceLastInstruction;
    private float? currentInstructionDuration;

    void Awake()
    {
        instructionText = GetComponent<FadeableText>();
        inputText = GetComponent<InputText>();
        foreach (Instruction instruction in instructions)
        {
            instructionTexts[instruction.type] = instruction.text;
        }
    }

    /// <summary>
    /// Show an instruction for a given type and duration. If no duration is provided, the instruction will be shown for 60 seconds.
    /// </summary>
    public void ShowInstruction(InstructionType newInstruction, float? duration)
    {
        currentInstructionDuration = duration ?? 60f;

        if (currentInstruction == newInstruction)
        {
            timeSinceLastInstruction = 0f;
            instructionText.FadeIn();
            return;
        }

        if (currentInstruction.HasValue)
        {
            instructionText.FadeOut();
            currentInstruction = newInstruction;
            Invoke(nameof(UpdateInstructionText), instructionText.fadeDuration);
        }
        else
        {
            currentInstruction = newInstruction;
            UpdateInstructionText();
        }
    }

    void UpdateInstructionText()
    {
        if (!currentInstruction.HasValue) return;
        inputText.SetInputText(instructionTexts[currentInstruction.Value]);
        instructionText.FadeIn();
    }


    public void HideInstruction(InstructionType type)
    {
        if (currentInstruction == type)
        {
            instructionText.FadeOut();
            currentInstruction = null;
        }
    }

    void Update()
    {
        if (currentInstruction.HasValue)
        {
            timeSinceLastInstruction += Time.deltaTime;
            if (timeSinceLastInstruction >= (currentInstructionDuration + instructionText.fadeDuration))
            {
                instructionText.FadeOut();
                currentInstruction = null;
            }
        }
    }
}