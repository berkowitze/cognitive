using UnityEngine;
using UnityEngine.SceneManagement;
using Eflatun.SceneReference;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[RequireComponent(typeof(AudioSource), typeof(PlayableDirector))]
public class MainMenu : MonoBehaviour
{
  [SerializeField] SceneReference firstScene;
  [SerializeField] Button playGameButton;

  private PlayableDirector startGameDirector;
  private AudioSource audioSource;
  [SerializeField] private UltimateMusicGlitcher musicGlitcher;

  [SerializeField] private Animator fadingOverlay;
  [SerializeField] private Animator backgroundAnimator;
  [SerializeField] private float backgroundFlickerIntervalMin = 2f;
  [SerializeField] private float backgroundFlickerIntervalMax = 7f;

  void Awake()
  {
    startGameDirector = GetComponent<PlayableDirector>();
    startGameDirector.Stop();
    startGameDirector.time = 0f;
    audioSource = GetComponent<AudioSource>();
    fadingOverlay.SetTrigger("Fade from black");
    Invoke(nameof(FlickerBackground), Random.Range(backgroundFlickerIntervalMin, backgroundFlickerIntervalMax));
  }

  void Start()
  {
    GameManager.Instance.ResetOverlay();
  }

  private void FlickerBackground()
  {
    backgroundAnimator.SetTrigger("Flicker");
    musicGlitcher.DoGlitch();
    Invoke(nameof(FlickerBackground), Random.Range(backgroundFlickerIntervalMin, backgroundFlickerIntervalMax));
  }

  void Update()
  {
    // if nothing is selected, select the play game button
    if (EventSystem.current.currentSelectedGameObject == null)
    {
      FocusPlayButton();
    }

    if (startGameDirector.time >= 0f)
    {
      audioSource.volume = Mathf.Lerp(1f, 0f, (float)(startGameDirector.time / startGameDirector.duration));
    }
  }

  void OnEnable()
  {
    FocusPlayButton();
  }

  private void FocusPlayButton()
  {
    EventSystem.current.SetSelectedGameObject(playGameButton.gameObject);
  }

  public void PlayGame()
  {
    if (firstScene.UnsafeReason != SceneReferenceUnsafeReason.None)
    {
      Debug.LogError("First scene is unsafe: " + firstScene.UnsafeReason);
      return;
    }
    startGameDirector.Play();
  }

  public void ActuallyStartGame()
  {
    SceneManager.LoadScene(firstScene.Name);
  }

  public void QuitGame()
  {
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
  }
}
