using Eflatun.SceneReference;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    [SerializeField] private SceneReference levelToLoad;
    private bool hasLoaded = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasLoaded)
        {
            hasLoaded = true;
            SceneManager.LoadSceneAsync(levelToLoad.BuildIndex, LoadSceneMode.Additive);
        }
    }
}
