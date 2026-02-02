using System.Linq;
using UnityEngine;

[RequireComponent(typeof(PlayerMovementController))]
public class PlayerSoundController : MonoBehaviour
{
    [Header("Footsteps")]
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private AudioSource footstepAudioSource;
    [SerializeField] private float footstepInterval = 0.5f;
    /// <summary>
    ///  Time when starting to walk before starting to play footsteps
    /// </summary>
    [SerializeField] private float footstepDelay = 0.1f;
    [SerializeField] private float footstepVolumeMean = 0.55f;
    [SerializeField] private float footstepVolumeStdDev = 0.2f;
    [SerializeField] private float crouchedIntervalMultiplier = 0.5f;
    [SerializeField] private float crouchedPitchReduction = 0.2f;
    [SerializeField] private float crouchedVolumeReduction = 0.2f;

    private float originalFootstepPitch;

    [Header("Jump")]
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioSource jumpAudioSource;
    [SerializeField] private float jumpVolumeScale = 0.6f;

    [Header("Landing")]
    [SerializeField] private AudioClip landingClip;
    [SerializeField] private AudioSource landingAudioSource;
    [SerializeField] private float landingVolumeScale = 0.6f;
    [SerializeField] private float maxVolumeLandingVelocity = 5f;

    private float footstepTimer = 0f;
    private AudioClip previousClip = null;

    private PlayerMovementController playerMovementController;

    void Awake()
    {
        playerMovementController = GetComponent<PlayerMovementController>();
        originalFootstepPitch = footstepAudioSource.pitch;
    }

    void OnEnable()
    {
        playerMovementController.OnJumped += OnJumped;
        playerMovementController.OnDoubleJumped += OnDoubleJumped;
        playerMovementController.OnLanded += OnLanded;
    }

    void OnDisable()
    {
        playerMovementController.OnJumped -= OnJumped;
        playerMovementController.OnDoubleJumped -= OnDoubleJumped;
        playerMovementController.OnLanded -= OnLanded;
    }

    void Update()
    {
        PlayFootsteps();
    }

    private void PlayFootsteps()
    {
        float timeWalking = playerMovementController.GetTimeWalking();
        // negative number means the player is not walking
        if (timeWalking < 0)
        {
            footstepTimer = footstepDelay;
            return;
        }

        footstepTimer -= Time.deltaTime;
        if (timeWalking < footstepDelay) return;

        if (footstepTimer > 0) return;

        bool isCrouched = playerMovementController.GetIsCrouched();
        footstepTimer = footstepInterval * (isCrouched ? crouchedIntervalMultiplier : 1f);
        AudioClip[] possibleClips = footstepClips.Where(clip => clip != previousClip).ToArray();
        if (possibleClips.Length == 0)
        {
            Debug.LogError("No possible footstep clips to play");
            return;
        }

        AudioClip clip = possibleClips[Random.Range(0, possibleClips.Length)];
        footstepAudioSource.pitch = originalFootstepPitch + Random.Range(-crouchedPitchReduction, -crouchedPitchReduction + 0.1f) * (isCrouched ? 1f : 0f);
        float volume = RandomUtil.NextGaussian(footstepVolumeMean, footstepVolumeStdDev) * (isCrouched ? crouchedVolumeReduction : 1f);
        // Debug.Log($"Playing {clip.name} at pitch {footstepAudioSource.pitch}, volume {volume}, crouched {isCrouched}, new timer={footstepTimer}");
        footstepAudioSource.PlayOneShot(clip, volumeScale: volume);
        previousClip = clip;
    }

    public void OnJumped()
    {
        jumpAudioSource.PlayOneShot(jumpClip, volumeScale: jumpVolumeScale);
    }

    public void OnDoubleJumped()
    {
        jumpAudioSource.PlayOneShot(jumpClip, volumeScale: jumpVolumeScale);
    }

    public void OnLanded(float landingVelocity)
    {
        landingAudioSource.PlayOneShot(landingClip, volumeScale: landingVolumeScale * Mathf.Clamp01(landingVelocity / maxVolumeLandingVelocity));
    }
}
