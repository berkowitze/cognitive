using UnityEngine;

public enum JammableDoorState
{
    ProximityClosed,
    ProximityOpen,
    JammedClosed,
    AlwaysOpen,
}

[RequireComponent(typeof(Animator))]
public class JammableDoor : Interactable
{
    private JammableDoorState _state = JammableDoorState.ProximityClosed;
    [SerializeField] private bool initiallyJammed = false;
    [SerializeField] private GameObject unjammingPlayerPosition;
    [SerializeField] private AudioSource unjamSoundSource;

    protected Animator animator;
    [SerializeField] private AudioSource openDoorAudioSource;
    [SerializeField] private AudioSource closeDoorAudioSource;

    public JammableDoorState State
    {
        get { return _state; }
        set
        {
            if (_state == JammableDoorState.AlwaysOpen)
            {
                // if already unjammed, do nothing (no other states are possible)
                return;
            }
            bool jamming = value == JammableDoorState.JammedClosed && (_state == JammableDoorState.ProximityClosed || _state == JammableDoorState.ProximityOpen);
            if (jamming)
            {
                _state = JammableDoorState.JammedClosed;
                Jam();
                return;
            }
            bool unjamming = value == JammableDoorState.AlwaysOpen && _state == JammableDoorState.JammedClosed;
            if (unjamming)
            {
                _state = JammableDoorState.AlwaysOpen;
                StartUnjam();
                return;
            }
            if (value != _state && value == JammableDoorState.ProximityOpen)
            {
                ProximityOpenDoor();
            }
            else if (value != _state && value == JammableDoorState.ProximityClosed)
            {
                ProximityCloseDoor();
            }
            _state = value;
        }
    }

    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<Animator>();
        // audioSource = GetComponent<AudioSource>();
        if (initiallyJammed)
        {
            _state = JammableDoorState.JammedClosed;
            animator.Play("Jammed Idle", 0, 1f);
            animator.Update(0);
        }
    }

    void Start()
    {
        animator.SetBool("IsOpen", false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && State == JammableDoorState.ProximityClosed)
        {
            State = JammableDoorState.ProximityOpen;
            return;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && State == JammableDoorState.ProximityOpen)
        {
            State = JammableDoorState.ProximityClosed;
            return;
        }
    }

    public override void Interact()
    {
        if (State != JammableDoorState.JammedClosed) return;
        GameManager.Instance.GetInstructionsManager().HideInstruction(InstructionType.UNJAM);
        UnjamStarted();
    }

    public override void OnBecamePrimaryInteractable()
    {
        GameManager.Instance.GetInstructionsManager().ShowInstruction(InstructionType.UNJAM, null);
        base.OnBecamePrimaryInteractable();
    }

    public override void OnNoLongerPrimaryInteractable()
    {
        GameManager.Instance.GetInstructionsManager().HideInstruction(InstructionType.UNJAM);
        base.OnNoLongerPrimaryInteractable();
    }

    protected override bool CanInteract()
    {
        PlayerInventoryController inventoryController = GameManager.Instance.GetPlayerInventoryController();
        return State == JammableDoorState.JammedClosed && inventoryController.HasItem(InventoryItem.PIPE);
    }

    protected virtual void UnjamStarted()
    {
        PlayerMovementController player = GameManager.Instance.GetPlayerMovementController();
        player.cameraForceMove.RequestForceMove(
            unjammingPlayerPosition.transform.rotation,
            null,
            duration: 0.7f
        );
        player.RequestForceMove(
            unjammingPlayerPosition.transform.position,
            unjammingPlayerPosition.transform.rotation,
            PlayerInUnjamPosition,
            duration: 0.5f
        );
        player.RequestLockMovement();
    }

    private void PlayerInUnjamPosition()
    {
        State = JammableDoorState.AlwaysOpen;
    }

    protected void JamStarted()
    {
        State = JammableDoorState.JammedClosed;
    }

    private void Jam()
    {
        animator.SetTrigger("Jam");
        // audioSource.Play();
    }

    private void StartUnjam()
    {
        animator.SetTrigger("Unjam");
        Pipe pipe = GameManager.Instance.GetPlayerInventoryController().GetPipe();
        pipe.PlayUnjamAnimation();
        // audioSource.Play();
    }

    public void UnjamComplete() // triggered by the door's unjam animation in an event
    {
        if (GameManager.Instance == null) return;
        PlayerMovementController player = GameManager.Instance.GetPlayerMovementController();
        player.RequestUnlockMovement();

        GameManager.Instance.GetPlayerInventoryController().GetPipe().FinishUnjamAnimation();
    }

    public void PlayUnjamSound()
    {
        unjamSoundSource.Play();
    }

    private void ProximityOpenDoor()
    {
        float nTime = 0f;
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Close Door"))
        {
            nTime = 1f - Mathf.Clamp01(animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
        }
        animator.Play("Open Door", 0, nTime);
    }

    private void ProximityCloseDoor()
    {
        float nTime = 0f;
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Open Door"))
        {
            nTime = 1f - animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
        }
        animator.Play("Close Door", 0, nTime);
    }

    public void PlayOpenDoorSound()
    {
        if (_state != JammableDoorState.ProximityOpen) return;
        openDoorAudioSource.Play();
    }

    public void PlayCloseDoorSound()
    {
        if (_state != JammableDoorState.ProximityClosed) return;
        closeDoorAudioSource.Play();
    }
}
