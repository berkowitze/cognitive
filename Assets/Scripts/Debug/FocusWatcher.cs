using UnityEngine;
using UnityEngine.EventSystems;

public class FocusWatcher : MonoBehaviour
{
    private GameObject lastSelected;

#if UNITY_EDITOR
    void Update()
    {
        var current = EventSystem.current.currentSelectedGameObject;
        if (current != lastSelected)
        {
            Debug.Log($"Focus changed: {(lastSelected ? lastSelected.name : "None")} → {(current ? current.name : "None")}");
            lastSelected = current;
        }
    }
#endif
}