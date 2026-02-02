using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(Dialog))]
public class Tutorial1 : MonoBehaviour
{
    [SerializeField] private PlayableDirector tutorial2;
    [SerializeField] private Animator cameraController;

    [Header("Non-Essential Item Dialogs")]
    [SerializeField] private Dialog oneNonEssentialItemDialog;
    [SerializeField] private Dialog threeNonEssentialItemDialog;
    [SerializeField] private Dialog sixNonEssentialItemDialog;
    [SerializeField] private Dialog tenNonEssentialItemDialog;

    [Header("Non-Essential Item Broken Dialog")]
    [SerializeField] private Dialog nonEssentialItemBrokenDialog;
    private bool hasAlreadyBrokenNonEssentialItem = false;

    void Start()
    {
        GameManager.Instance.GetPlayerInputController().IgnoreMovementInputs();
    }

    void OnEnable()
    {
        GameManager.Instance.OnNonEssentialItemPickup += OnNonEssentialItemPickup;
        GameManager.Instance.OnItemBroken += OnItemBroken;
    }

    void OnDisable()
    {
        GameManager.Instance.OnNonEssentialItemPickup -= OnNonEssentialItemPickup;
        GameManager.Instance.OnItemBroken -= OnItemBroken;
    }

    public void PlayDialog()
    {
        GetComponent<Dialog>().QueueDialog();
    }

    public void PlayNextCutscene()
    {
        // disable the camera controller
        cameraController.enabled = false;
        tutorial2.Play();
    }

    private void OnNonEssentialItemPickup(int numNonEssentialItemsPickedUp)
    {
        switch (numNonEssentialItemsPickedUp)
        {
            case 1:
                oneNonEssentialItemDialog.QueueDialog();
                break;
            case 3:
                threeNonEssentialItemDialog.QueueDialog();
                break;
            case 6:
                sixNonEssentialItemDialog.QueueDialog();
                break;
            case 10:
                tenNonEssentialItemDialog.QueueDialog();
                break;
            default:
                break;
        }
    }

    private void OnItemBroken(bool isEssentialItem)
    {
        if (!isEssentialItem && !hasAlreadyBrokenNonEssentialItem)
        {
            hasAlreadyBrokenNonEssentialItem = true;
            nonEssentialItemBrokenDialog.QueueDialog();
        }
    }
}
