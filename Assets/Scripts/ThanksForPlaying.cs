using UnityEngine;

public class ThanksForPlaying : MonoBehaviour
{
    void Start()
    {
        var inventoryController = GameManager.Instance.GetPlayerInventoryController();
        if (inventoryController != null)
        {
            inventoryController.OnItemAdded.AddListener(OnItemAdded);
        }
    }

    void OnDisable()
    {
        var inventoryController = GameManager.Instance.GetPlayerInventoryController();
        if (inventoryController != null)
        {
            inventoryController.OnItemAdded.RemoveListener(OnItemAdded);
        }
    }

    void OnItemAdded(InventoryItem item)
    {
        if (item == InventoryItem.PIPE)
        {
            foreach (Transform child in transform)
            {
                child.gameObject.SetActive(true);
            }
        }
    }

}
