using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(AudioSource))]
public class MenuButton : MonoBehaviour
{
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private float hoverVolumeScale = 1.0f;

    [SerializeField] private AudioClip clickSound;
    [SerializeField] private float clickVolumeScale = 1.0f;

    private AudioSource audioSource;
    private Button button;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        button = GetComponent<Button>();
        SetupButton();
    }

    void OnEnable()
    {
        // Re-setup button when enabled in case of domain reload
        SetupButton();
    }

    private void SetupButton()
    {
        // Store original onClick listeners
        var originalListeners = button.onClick.GetPersistentEventCount();
        var tempEvent = new Button.ButtonClickedEvent();
        for (int i = 0; i < originalListeners; i++)
        {
            var target = button.onClick.GetPersistentTarget(i);
            var methodName = button.onClick.GetPersistentMethodName(i);
            if (System.Delegate.CreateDelegate(typeof(UnityEngine.Events.UnityAction), target, methodName) is UnityEngine.Events.UnityAction action)
            {
                tempEvent.AddListener(action);
            }
        }

        // Clear and rebuild onClick
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(PlayClickSound);

        // Re-add original listeners
        for (int i = 0; i < tempEvent.GetPersistentEventCount(); i++)
        {
            var target = tempEvent.GetPersistentTarget(i);
            var methodName = tempEvent.GetPersistentMethodName(i);
            if (System.Delegate.CreateDelegate(typeof(UnityEngine.Events.UnityAction), target, methodName) is UnityEngine.Events.UnityAction action)
            {
                button.onClick.AddListener(action);
            }
        }
    }

    public void PlayHoverSound()
    {
        audioSource.PlayOneShot(hoverSound, hoverVolumeScale);
    }

    public void PlayClickSound()
    {
        // Play the click sound on the game manager since it doesn't get deactivated when the menu is closed    
        GameManager.Instance.PlaySound(clickSound, clickVolumeScale);
    }
}
