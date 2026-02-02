using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(Animator))]
public class Restroom : MonoBehaviour
{
    [SerializeField] private AudioSource powerOutAudioSource;
    [SerializeField] private AudioSource doorJamAudioSource;
    [SerializeField] private Dialog doorJammedDialog;

    void Start()
    {
        GameManager.Instance.GetPlayerInventoryController().OnItemAdded.AddListener(OnItemAdded);
    }

    void OnDisable()
    {
        if (GameManager.Instance)
        {
            if (GameManager.Instance.GetPlayerInventoryController() != null)
            {
                GameManager.Instance.GetPlayerInventoryController().OnItemAdded.RemoveListener(OnItemAdded);
            }
        }
    }

    void OnItemAdded(InventoryItem item)
    {
        if (item == InventoryItem.PIPE)
        {
            GameManager.Instance.GetPlayerInventoryController().OnItemAdded.RemoveListener(OnItemAdded);
            GetComponent<PlayableDirector>().time = 0f;
            GetComponent<PlayableDirector>().Play();
            // powerOutAudioSource.PlayOneShot(powerOutAudioSource.clip, volumeScale: Random.Range(0.7f, 1f));
            // doorJamAudioSource.PlayOneShot(doorJamAudioSource.clip, volumeScale: Random.Range(0.7f, 1f));
        }
    }

    public void PlayPowerOutDialog()
    {
        doorJammedDialog.QueueDialog();
    }
}
