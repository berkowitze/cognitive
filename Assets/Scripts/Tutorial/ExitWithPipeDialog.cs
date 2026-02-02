using Eflatun.SceneReference;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Dialog))]
public class ExitWithPipeDialog : MonoBehaviour
{
    [SerializeField] private SceneReference nextScene;
    [SerializeField] private PlayableDirector nextSceneCutscene;

    void Start()
    {
        GetComponent<Dialog>().Disable();
        GameManager.Instance.GetPlayerInventoryController().OnItemAdded.AddListener(OnItemAdded);
    }

    public void TutorialCompleted()
    {
        if (nextScene.UnsafeReason != SceneReferenceUnsafeReason.None)
        {
            Debug.LogError("Next scene is unsafe: " + nextScene.UnsafeReason);
            return;
        }
        nextSceneCutscene.Play();
    }

    public void LoadNextScene()
    {
        SceneManager.LoadScene(nextScene.Name);
    }

    void OnItemAdded(InventoryItem item)
    {
        if (item == InventoryItem.PIPE)
        {
            GameManager.Instance.GetPlayerInventoryController().OnItemAdded.RemoveListener(OnItemAdded);
            GetComponent<Dialog>().Enable();
        }
    }
}
