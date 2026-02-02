#nullable enable

using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Timeline;


public enum DialogSpeaker
{
    Assistant,
    Player,
    SkipLine,
}

[System.Serializable]
public struct DialogLine
{
    public DialogSpeaker speaker;
    public string text;
    public AudioClip? audioClip;
    public float duration;
    public SignalAsset finishedSignal;
    public bool skipIfSomethingIsPlaying;
}

public struct DialogLineAndReceiver
{
    public DialogLine line;
    public SignalReceiver? signalReceiver;
    public bool interruptable;
}

public class DialogPlayer : MonoBehaviour
{
    public TextMeshProUGUI dialogText = null!;

    private readonly List<DialogLineAndReceiver> linesToPlay = new();
    private DialogLineAndReceiver? currentLine;

    /// <summary>
    /// Time after audio clip ends to wait before playing the next line
    /// </summary>
    [SerializeField] private float trailingTime = 0.3f;
    [SerializeField] private AudioSource audioSource = null!;
    [SerializeField] private float timeToNextLine;
    [SerializeField] private int numLinesToPlay;
    [SerializeField][ReadOnly(true)] private bool isPaused = false;


    public void HideDialog()
    {
        gameObject.SetActive(false);
    }

    public void ShowDialog()
    {
        gameObject.SetActive(true);
    }

    public void Resume()
    {
        ShowDialog();
        isPaused = false;
    }

    public void Pause()
    {
        HideDialog();
        isPaused = true;
    }

    public void Reset()
    {
        HideDialog();
        linesToPlay.Clear();
        numLinesToPlay = linesToPlay.Count;
        dialogText.text = "";
    }

    public void Update()
    {
        if (isPaused) return;
        if (timeToNextLine > 0)
        {
            timeToNextLine -= Time.deltaTime;
            return;
        }
        if (currentLine?.line.finishedSignal != null && currentLine?.signalReceiver != null)
        {
            currentLine.Value.signalReceiver.GetReaction(currentLine.Value.line.finishedSignal)?.Invoke();
        }
        if (linesToPlay.Count > 0)
        {
            currentLine = linesToPlay[0];
            linesToPlay.RemoveAt(0);
            numLinesToPlay = linesToPlay.Count;
            timeToNextLine = currentLine.Value.line.audioClip != null
                ? currentLine.Value.line.audioClip.length + trailingTime
                : currentLine.Value.line.duration + trailingTime;
            dialogText.text = currentLine.Value.line.speaker == DialogSpeaker.SkipLine ? "" : currentLine.Value.line.text;
            if (currentLine.Value.line.audioClip != null)
            {
                audioSource.clip = currentLine.Value.line.audioClip;
                audioSource.Play();
            }
            ShowDialog();
        }
        else
        {
            currentLine = null;
            HideDialog();
        }
    }

    public void QueueLines(DialogLine[] lines, SignalReceiver? signalReceiver, bool interruptable)
    {
#if UNITY_EDITOR
        if (lines.Length == 0)
        {
            // throw error
            throw new System.Exception("Added 0 lines to play, this may cause bugs");
        }
#endif
        if (!currentLine.HasValue)
        {
            // If adding lines and there isn't one playing now, set the time to 0 so the first line plays immediately
            // The condition is important because otherwise, the current line will immediately be skipped
            timeToNextLine = 0;
        }
        else
        {
            lines = lines.Where(line => !line.skipIfSomethingIsPlaying).ToArray();
        }
        linesToPlay.RemoveAll(line => line.interruptable);
        linesToPlay.AddRange(lines.Select((line) => new DialogLineAndReceiver
        {
            line = line,
            signalReceiver = signalReceiver,
            interruptable = interruptable
        }));
        numLinesToPlay = linesToPlay.Count;
        ShowDialog();
    }

    public void SkipLine()
    {
#if UNITY_EDITOR
        if (currentLine.HasValue)
        {
            timeToNextLine = 0;
        }
#endif
    }
}
