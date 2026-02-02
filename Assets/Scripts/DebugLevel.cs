using UnityEngine;

public class DebugLevel : MonoBehaviour
{
    void Awake()
    {
        if (GameManager.Instance == null)
        {
            foreach (Transform transform in transform)
            {
                transform.gameObject.SetActive(true);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
