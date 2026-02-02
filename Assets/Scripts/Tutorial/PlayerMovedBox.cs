using UnityEngine;

public class PlayerMovedBox : MonoBehaviour
{
    [SerializeField] private Tutorial2 tutorial2;

    void OnTriggerExit(Collider other)
    {
        tutorial2.PlayerMoved();
    }
}
