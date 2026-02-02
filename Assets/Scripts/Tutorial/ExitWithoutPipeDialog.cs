using UnityEngine;

public class ExitWithoutPipeDialog : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.GetPlayerInventoryController().OnItemAdded.AddListener(OnItemAdded);
    }

    void OnItemAdded(InventoryItem item)
    {
        if (item == InventoryItem.PIPE)
        {
            GameManager.Instance.GetPlayerInventoryController().OnItemAdded.RemoveListener(OnItemAdded);
            Destroy(gameObject);
        }
    }
}
