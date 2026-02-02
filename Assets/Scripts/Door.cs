using UnityEngine;
using UnityEngine.Serialization;

public class Door : MonoBehaviour
{
    [SerializeField] private bool isLocked = false;
    [SerializeField] private Animator animator;
    [FormerlySerializedAs("audioSource")]
    [SerializeField] private AudioSource openDoorAudioSource;
    [SerializeField] private AudioSource closeDoorAudioSource;
    [SerializeField] private bool isOpen = false;

    [Header("Bulbs")]
    [SerializeField] private GameObject greenBulb;
    [SerializeField] private GameObject redBulb;

    void OnValidate()
    {
        UpdateBulbs();
    }

    void Start()
    {
        animator.SetBool("IsOpen", isOpen);
        UpdateBulbs();
    }

    private void UpdateBulbs()
    {
        greenBulb.SetActive(!isLocked);
        redBulb.SetActive(isLocked);
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && !isOpen && !isLocked)
        {
            isOpen = true;
            float nTime = 0f;
            if (animator.GetCurrentAnimatorStateInfo(0).IsName("Close Door"))
            {
                nTime = 1f - Mathf.Clamp01(animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
            }
            animator.Play("Open Door", 0, nTime);
        }
    }

    public void PlayOpenSound()
    {
        if (!isOpen) return;
        openDoorAudioSource.Play();
    }

    public void Unlock()
    {
        isLocked = false;
        UpdateBulbs();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && isOpen && !isLocked)
        {
            isOpen = false;
            float nTime = 0f;
            if (animator.GetCurrentAnimatorStateInfo(0).IsName("Open Door"))
            {
                nTime = 1f - animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
            }
            animator.Play("Close Door", 0, nTime);
        }
    }

    public void PlayCloseSound()
    {
        if (isOpen) return;
        closeDoorAudioSource.Play();
    }
}
