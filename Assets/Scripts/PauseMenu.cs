using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Animator))]
public class PauseMenu : MonoBehaviour, ICancelHandler
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private float fadeToBlackDuration = 2f;
    private Animator animator;
    private bool isClosing = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (EventSystem.current.currentSelectedGameObject == null)
        {
            FocusResumeButton();
        }
    }

    void OnEnable()
    {
        FocusResumeButton();
    }

    private void FocusResumeButton()
    {
        EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
    }

    public void ResumeGame()
    {
        GameManager.Instance.TogglePauseMenu();
    }

    public void GoToMainMenu()
    {
        StartCoroutine(GoToMainMenuAfterFade());
    }

    public void Open()
    {
        animator.SetTrigger("Open");
    }

    public void Close()
    {
        if (isClosing) return;
        isClosing = true;
        animator.SetTrigger("Close");
    }

    public void Deactivate()
    {
        GameManager.Instance.SetGameMode(GameMode.InGame);
        gameObject.SetActive(false);
        isClosing = false;
    }

    private IEnumerator GoToMainMenuAfterFade()
    {
        GameManager.Instance.FadeToBlack();
        yield return new WaitForSecondsRealtime(fadeToBlackDuration);
        gameObject.SetActive(false);
        GameManager.Instance.GoToMainMenu();
    }

    public void QuitGame()
    {
        GameManager.Instance.QuitGame();
    }

    public void OnCancel(BaseEventData eventData)
    {
        ResumeGame();
    }

}
