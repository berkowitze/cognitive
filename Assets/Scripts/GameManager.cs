#nullable enable

using System;
using System.Collections.Generic;
using Eflatun.SceneReference;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

public enum GameMode
{
    InGame,
    MainMenu,
    Pause,
}

[RequireComponent(typeof(InputDeviceDetector), typeof(AudioSource))]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance = null!;

    private AudioSource audioSource = null!;

    [SerializeField] private DialogPlayer dialogPlayer = null!;
    [SerializeField] GameObject pauseMenuPrefab = null!;
    private PauseMenu pauseMenu = null!;

    [SerializeField] SceneReference mainMenuScene = null!;

    [SerializeField] Animator fadingOverlay = null!; // this should only be used by other objects within the GameManager prefab
    [Header("Prompts")]
    [SerializeField] private FadeableText rotatePrompt = null!;
    [SerializeField] private InstructionsManager instructionsManager = null!;

    private InputDeviceDetector inputDeviceDetector = null!;
    private InputDeviceType previousInputDeviceType;
    public UnityEvent<InputDeviceType> OnInputDeviceTypeChanged = null!;

    private Pickup? pickedUpItem = null;

    public GameMode CurrentGameMode { get; private set; }

    public event Action<int>? OnNonEssentialItemPickup;
    public event Action<bool>? OnItemBroken;
    private readonly HashSet<string> pickedUpItems = new();
    private int numNonEssentialItemsPickedUp = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();

        pauseMenu = Instantiate(pauseMenuPrefab).GetComponent<PauseMenu>();
        pauseMenu.gameObject.SetActive(false);
        SceneManager.sceneLoaded += OnSceneLoaded;

        if (dialogPlayer != null)
        {
            dialogPlayer.HideDialog();
        }

        inputDeviceDetector = GetComponent<InputDeviceDetector>();
    }

    void Update()
    {
        InputDeviceType currentInputDeviceType = inputDeviceDetector.detectedDeviceType;
        if (currentInputDeviceType != previousInputDeviceType)
        {
            previousInputDeviceType = currentInputDeviceType;
            OnInputDeviceTypeChanged.Invoke(currentInputDeviceType);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == mainMenuScene.Name)
        {
            SetGameMode(GameMode.MainMenu);
        }
        else
        {
            SetGameMode(GameMode.InGame);
        }
    }

    public Camera GetCamera()
    {
        return GetPlayerMovementController()!.GetCamera();
    }

    public Camera GetOverlayCamera()
    {
        return GetPlayerMovementController()!.GetOverlayCamera();
    }

    public PlayerInput GetPlayerInput()
    {
        return PlayerInput.GetPlayerByIndex(0);
    }

    public PlayerInputController? GetPlayerInputController()
    {
        var playerInput = GetPlayerInput();
        return playerInput != null ? playerInput.GetComponent<PlayerInputController>() : null;
    }

    public PlayerInventoryController? GetPlayerInventoryController()
    {
        var playerInput = GetPlayerInput();
        return playerInput != null ? playerInput.GetComponent<PlayerInventoryController>() : null;
    }

    public PlayerMovementController? GetPlayerMovementController()
    {
        var playerInput = GetPlayerInput();
        return playerInput != null ? playerInput.GetComponent<PlayerMovementController>() : null;
    }

    public PlayerInteractionController? GetPlayerInteractionController()
    {
        var playerInput = GetPlayerInput();
        return playerInput != null ? playerInput.GetComponent<PlayerInteractionController>() : null;
    }

    public void TogglePauseMenu()
    {
        if (pauseMenu == null) return;
        bool shouldOpenPauseMenu = !pauseMenu.gameObject.activeSelf;
        if (shouldOpenPauseMenu)
        {
            pauseMenu.gameObject.SetActive(true);
            pauseMenu.Open();
            SetGameMode(GameMode.Pause);
        }
        else
        {
            // pauseMenu.Close is responsible for deactivating the game object and setting the game mode back to InGame
            pauseMenu.Close();
        }
    }

    public void SetGameMode(GameMode mode)
    {
        CurrentGameMode = mode;
        switch (mode)
        {
            case GameMode.InGame:
                if (dialogPlayer != null)
                {
                    dialogPlayer.Resume();
                }
                Time.timeScale = 1;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                SwitchToInputMap("In Game");
                break;
            case GameMode.MainMenu:
                // dialogPlayer.Pause();
                Time.timeScale = 1;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;
            case GameMode.Pause:
                if (dialogPlayer != null)
                {
                    dialogPlayer.Pause();
                }
                Time.timeScale = 0;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                SwitchToInputMap("UI");
                break;
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void GoToMainMenu()
    {
        if (dialogPlayer != null)
        {
            dialogPlayer.Reset();
        }
        SetGameMode(GameMode.MainMenu);
        LoadSceneIfValid(mainMenuScene);
    }

    public void LoadSceneIfValid(SceneReference scene)
    {
        if (scene.UnsafeReason != SceneReferenceUnsafeReason.None)
        {
            Debug.LogError("Scene is unsafe, stopping. Unsafe reason: ${scene.UnsafeReason}");
            return;
        }
        SceneManager.LoadScene(scene.Name);
    }

    public void QueueDialog(DialogLine[] lines, SignalReceiver? signalReceiver, bool interruptable)
    {
        if (dialogPlayer != null)
        {
            dialogPlayer.QueueLines(lines, signalReceiver, interruptable);
        }
    }

    public void SkipDialogLine()
    {
        if (dialogPlayer != null)
        {
            dialogPlayer.SkipLine();
        }
    }

    public void SkipTimeline()
    {
        // get all playables directors in the scene
        PlayableDirector[] playableDirectors = FindObjectsByType<PlayableDirector>(FindObjectsSortMode.None);
        foreach (PlayableDirector playableDirector in playableDirectors)
        {
            playableDirector.time = playableDirector.duration;
        }
    }

    private void SwitchToInputMap(string mapName)
    {
        GetPlayerInput().currentActionMap = GetPlayerInput().actions.FindActionMap(mapName);
    }

    public void PlaySound(AudioClip clip, float volumeScale = 1.0f)
    {
        audioSource.PlayOneShot(clip, volumeScale);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    private static void Reinitialize()
    {
        if (Instance == null)
        {
            Instance = FindFirstObjectByType<GameManager>();
        }
    }

    public void FadeToBlack()
    {
        fadingOverlay.gameObject.SetActive(true);
        fadingOverlay.SetTrigger("Fade to black");
    }

    public void ResetOverlay()
    {
        fadingOverlay.gameObject.SetActive(false);
    }

    public FadeableText GetRotatePrompt()
    {
        return rotatePrompt;
    }

    public Pickup? GetPickedUpItem()
    {
        return pickedUpItem;
    }

    public InstructionsManager GetInstructionsManager()
    {
        return instructionsManager;
    }

    public void BrokenItem(Pickup pickup)
    {
        OnItemBroken?.Invoke(pickup.isEssentialItem);
    }

    public void SetPickedUpItem(Pickup? pickup)
    {
        pickedUpItem = pickup;
        if (pickedUpItem == null) return;

        int numAlreadyPickedUpItems = pickedUpItems.Count;
        pickedUpItems.Add(pickedUpItem.name);
        int numNowPickedUpItems = pickedUpItems.Count;
        // if this item hasn't been picked up yet and it's not essential, increment the counter
        if (numNowPickedUpItems > numAlreadyPickedUpItems && !pickedUpItem.isEssentialItem)
        {
            numNonEssentialItemsPickedUp++;
            OnNonEssentialItemPickup?.Invoke(numNonEssentialItemsPickedUp);
        }
    }

    public static PlayerInteractionController? GetInteractionController()
    {
        return Instance.GetPlayerInteractionController();
    }
}
